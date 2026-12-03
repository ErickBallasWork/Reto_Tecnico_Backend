using System.Text.Json;
using Contracts;
using Cuentas.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Cuentas.Infrastructure.Messaging;

public sealed class ClienteEventConsumer(
    IOptions<RabbitMqOptions> options,
    IServiceScopeFactory scopeFactory,
    ILogger<ClienteEventConsumer> logger) : BackgroundService
{
    private const string QueueName = ClienteIntegrationEventNames.CuentasQueue;
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly ConnectionFactory _connectionFactory = new()
    {
        HostName = options.Value.Host,
        Port = options.Value.Port,
        UserName = options.Value.UserName,
        Password = options.Value.Password,
        VirtualHost = options.Value.VirtualHost,
        AutomaticRecoveryEnabled = false
    };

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
                var disconnected = NewSignalSource();
                connection.ConnectionShutdownAsync += async (_, _) =>
                {
                    disconnected.TrySetResult();
                    await Task.CompletedTask;
                };

                channel = await connection.CreateChannelAsync(cancellationToken: stoppingToken);
                channel.ChannelShutdownAsync += async (_, _) =>
                {
                    disconnected.TrySetResult();
                    await Task.CompletedTask;
                };

                await channel.ExchangeDeclareAsync(
                    exchange: ClienteIntegrationEventNames.Exchange,
                    type: ExchangeType.Topic,
                    durable: true,
                    autoDelete: false,
                    arguments: null,
                    cancellationToken: stoppingToken);
                await channel.QueueDeclareAsync(
                    queue: QueueName,
                    durable: true,
                    exclusive: false,
                    autoDelete: false,
                    arguments: null,
                    cancellationToken: stoppingToken);
                await channel.QueueBindAsync(
                    queue: QueueName,
                    exchange: ClienteIntegrationEventNames.Exchange,
                    routingKey: "cliente.*",
                    cancellationToken: stoppingToken);
                await channel.BasicQosAsync(
                    prefetchSize: 0,
                    prefetchCount: 1,
                    global: false,
                    cancellationToken: stoppingToken);

                var consumer = new AsyncEventingBasicConsumer(channel);
                consumer.ReceivedAsync += async (_, eventArgs) =>
                    await ProcesarEntregaAsync(channel, eventArgs, stoppingToken);
                await channel.BasicConsumeAsync(
                    queue: QueueName,
                    autoAck: false,
                    consumer: consumer,
                    cancellationToken: stoppingToken);

                retryDelay = TimeSpan.FromSeconds(1);
                logger.LogInformation("RabbitMQ consumer conectado a {Exchange}, cola {Queue}.",
                    ClienteIntegrationEventNames.Exchange,
                    QueueName);
                await disconnected.Task.WaitAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogWarning(exception, "RabbitMQ consumer no está disponible; se reintentará en {RetryDelay}.", retryDelay);
            }
            finally
            {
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

    private async Task ProcesarEntregaAsync(
        IChannel channel,
        BasicDeliverEventArgs eventArgs,
        CancellationToken cancellationToken)
    {
        var payload = eventArgs.Body.ToArray();
        try
        {
            var integrationEvent = Deserializar(eventArgs.RoutingKey, payload);
            Validar(integrationEvent);
            await ProcesarEventoAsync(integrationEvent, cancellationToken);
            await channel.BasicAckAsync(eventArgs.DeliveryTag, multiple: false, cancellationToken);
        }
        catch (JsonException exception)
        {
            logger.LogError(exception, "Mensaje JSON inválido en {RoutingKey}; se descartará.", eventArgs.RoutingKey);
            await channel.BasicNackAsync(eventArgs.DeliveryTag, multiple: false, requeue: false, cancellationToken);
        }
        catch (InvalidDataException exception)
        {
            logger.LogError(exception, "Mensaje inválido en {RoutingKey}; se descartará.", eventArgs.RoutingKey);
            await channel.BasicNackAsync(eventArgs.DeliveryTag, multiple: false, requeue: false, cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "No se pudo procesar la entrega {DeliveryTag}; se reencolará.", eventArgs.DeliveryTag);
            await channel.BasicNackAsync(eventArgs.DeliveryTag, multiple: false, requeue: true, cancellationToken);
        }
    }

    private async Task ProcesarEventoAsync(
        IClienteIntegrationEvent integrationEvent,
        CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<CuentasDbContext>();
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        var nuevoEvento = await dbContext.Database.ExecuteSqlInterpolatedAsync(
            $"INSERT INTO eventos_procesados (event_id, occurred_on) VALUES ({integrationEvent.EventId}, {integrationEvent.OccurredOn}) ON CONFLICT (event_id) DO NOTHING",
            cancellationToken);
        if (nuevoEvento == 0)
        {
            await transaction.CommitAsync(cancellationToken);
            logger.LogInformation("Evento repetido {EventId}; ya fue procesado.", integrationEvent.EventId);
            return;
        }

        var estado = integrationEvent is ClienteEliminadoEvent ? false : integrationEvent.Estado;
        await dbContext.Database.ExecuteSqlInterpolatedAsync(
            $"INSERT INTO clientes_replica (cliente_id, nombre, estado) VALUES ({integrationEvent.ClienteId}, {integrationEvent.Nombre}, {estado}) ON CONFLICT (cliente_id) DO UPDATE SET nombre = EXCLUDED.nombre, estado = EXCLUDED.estado",
            cancellationToken);

        await transaction.CommitAsync(cancellationToken);
        logger.LogInformation(
            "Evento {EventId} sincronizó el cliente {ClienteId}.",
            integrationEvent.EventId,
            integrationEvent.ClienteId);
    }

    private static IClienteIntegrationEvent Deserializar(string routingKey, byte[] payload)
    {
        IClienteIntegrationEvent? integrationEvent = routingKey switch
        {
            ClienteEventRoutingKeys.Creado =>
                JsonSerializer.Deserialize<ClienteCreadoEvent>(payload, JsonOptions),
            ClienteEventRoutingKeys.Actualizado =>
                JsonSerializer.Deserialize<ClienteActualizadoEvent>(payload, JsonOptions),
            ClienteEventRoutingKeys.Eliminado =>
                JsonSerializer.Deserialize<ClienteEliminadoEvent>(payload, JsonOptions),
            _ => throw new InvalidDataException($"Routing key no soportada: {routingKey}.")
        };

        return integrationEvent
            ?? throw new InvalidDataException("El mensaje no contiene un evento válido.");
    }

    private static void Validar(IClienteIntegrationEvent integrationEvent)
    {
        if (integrationEvent.EventId == Guid.Empty ||
            integrationEvent.OccurredOn == default ||
            integrationEvent.ClienteId <= 0 ||
            string.IsNullOrWhiteSpace(integrationEvent.Nombre) ||
            integrationEvent.Nombre.Length > 120 ||
            (integrationEvent is ClienteEliminadoEvent && integrationEvent.Estado))
        {
            throw new InvalidDataException("El evento contiene datos fuera de sus invariantes.");
        }
    }

    private static TaskCompletionSource NewSignalSource() =>
        new(TaskCreationOptions.RunContinuationsAsynchronously);
}
