using System.Text.Json;
using Clientes.Application.Messaging;
using Contracts;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace Clientes.Infrastructure.Messaging;

public sealed class RabbitMqEventPublisher : BackgroundService, IIntegrationEventPublisher
{
    public const string ExchangeName = ClienteIntegrationEventNames.Exchange;

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly ConnectionFactory _connectionFactory;
    private readonly ILogger<RabbitMqEventPublisher> _logger;
    private readonly SemaphoreSlim _publishLock = new(1, 1);
    private readonly object _stateLock = new();
    private TaskCompletionSource<IChannel> _channelReady = NewChannelReadySource();
    private TaskCompletionSource? _connectionShutdown;
    private IConnection? _connection;
    private IChannel? _channel;

    public RabbitMqEventPublisher(
        IOptions<RabbitMqOptions> options,
        ILogger<RabbitMqEventPublisher> logger)
    {
        var settings = options.Value;
        _connectionFactory = new ConnectionFactory
        {
            HostName = settings.Host,
            Port = settings.Port,
            UserName = settings.UserName,
            Password = settings.Password,
            VirtualHost = settings.VirtualHost,
            AutomaticRecoveryEnabled = false
        };
        _logger = logger;
    }

    public async Task PublicarAsync<TEvent>(
        TEvent integrationEvent,
        string routingKey,
        CancellationToken cancellationToken)
        where TEvent : IClienteIntegrationEvent
    {
        var body = JsonSerializer.SerializeToUtf8Bytes(integrationEvent, JsonOptions);

        while (!cancellationToken.IsCancellationRequested)
        {
            var channel = await ObtenerCanalListoAsync(cancellationToken);
            await _publishLock.WaitAsync(cancellationToken);
            try
            {
                if (!channel.IsOpen)
                {
                    SolicitarReconectar();
                    throw new InvalidOperationException("El canal RabbitMQ se encuentra cerrado.");
                }

                var properties = new BasicProperties
                {
                    ContentType = "application/json",
                    MessageId = integrationEvent.EventId.ToString(),
                    Persistent = true
                };
                await channel.BasicPublishAsync(
                    exchange: ExchangeName,
                    routingKey: routingKey,
                    mandatory: false,
                    basicProperties: properties,
                    body: body,
                    cancellationToken: cancellationToken);
                return;
            }
            catch (Exception exception) when (
                exception is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
            {
                _logger.LogWarning(exception, "No se pudo publicar {RoutingKey}; se reintentará al recuperar RabbitMQ.", routingKey);
                SolicitarReconectar();
            }
            finally
            {
                _publishLock.Release();
            }

            await Task.Delay(TimeSpan.FromSeconds(1), cancellationToken);
        }
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var retryDelay = TimeSpan.FromSeconds(1);
        while (!stoppingToken.IsCancellationRequested)
        {
            IConnection? connection = null;
            IChannel? channel = null;
            try
            {
                connection = await _connectionFactory.CreateConnectionAsync(stoppingToken);
                channel = await connection.CreateChannelAsync(cancellationToken: stoppingToken);
                await channel.ExchangeDeclareAsync(
                    exchange: ExchangeName,
                    type: ExchangeType.Topic,
                    durable: true,
                    autoDelete: false,
                    arguments: null,
                    cancellationToken: stoppingToken);
                await channel.QueueDeclareAsync(
                    queue: ClienteIntegrationEventNames.CuentasQueue,
                    durable: true,
                    exclusive: false,
                    autoDelete: false,
                    arguments: null,
                    cancellationToken: stoppingToken);
                await channel.QueueBindAsync(
                    queue: ClienteIntegrationEventNames.CuentasQueue,
                    exchange: ExchangeName,
                    routingKey: "cliente.*",
                    cancellationToken: stoppingToken);

                var shutdown = NewSignalSource();
                connection.ConnectionShutdownAsync += async (_, _) =>
                {
                    shutdown.TrySetResult();
                    await Task.CompletedTask;
                };
                channel.ChannelShutdownAsync += async (_, _) =>
                {
                    shutdown.TrySetResult();
                    await Task.CompletedTask;
                };

                EstablecerCanalListo(connection, channel, shutdown);
                retryDelay = TimeSpan.FromSeconds(1);
                _logger.LogInformation("RabbitMQ publisher conectado al exchange {Exchange}.", ExchangeName);
                await shutdown.Task.WaitAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                _logger.LogWarning(exception, "RabbitMQ publisher no está disponible; se reintentará en {RetryDelay}.", retryDelay);
            }
            finally
            {
                MarcarCanalNoDisponible(channel);
                if (channel is not null)
                {
                    await channel.DisposeAsync();
                }

                if (connection is not null)
                {
                    await connection.DisposeAsync();
                }
            }

            try
            {
                await Task.Delay(retryDelay, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }

            retryDelay = TimeSpan.FromSeconds(Math.Min(retryDelay.TotalSeconds * 2, 30));
        }
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        SolicitarReconectar();
        await base.StopAsync(cancellationToken);
    }

    private async Task<IChannel> ObtenerCanalListoAsync(CancellationToken cancellationToken)
    {
        Task<IChannel> readyTask;
        lock (_stateLock)
        {
            readyTask = _channelReady.Task;
        }

        return await readyTask.WaitAsync(cancellationToken);
    }

    private void EstablecerCanalListo(
        IConnection connection,
        IChannel channel,
        TaskCompletionSource shutdown)
    {
        lock (_stateLock)
        {
            _connection = connection;
            _channel = channel;
            _connectionShutdown = shutdown;
            _channelReady.TrySetResult(channel);
        }
    }

    private void MarcarCanalNoDisponible(IChannel? channel)
    {
        lock (_stateLock)
        {
            if (channel is null || ReferenceEquals(_channel, channel))
            {
                _connection = null;
                _channel = null;
                _connectionShutdown = null;
                _channelReady = NewChannelReadySource();
            }
        }
    }

    private void SolicitarReconectar()
    {
        lock (_stateLock)
        {
            _connectionShutdown?.TrySetResult();
        }
    }

    private static TaskCompletionSource<IChannel> NewChannelReadySource() =>
        new(TaskCreationOptions.RunContinuationsAsynchronously);

    private static TaskCompletionSource NewSignalSource() =>
        new(TaskCreationOptions.RunContinuationsAsynchronously);
}
