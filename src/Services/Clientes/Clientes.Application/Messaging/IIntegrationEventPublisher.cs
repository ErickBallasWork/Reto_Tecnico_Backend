using Contracts;

namespace Clientes.Application.Messaging;

public interface IIntegrationEventPublisher
{
    Task PublicarAsync<TEvent>(TEvent integrationEvent, string routingKey, CancellationToken cancellationToken)
        where TEvent : IClienteIntegrationEvent;
}
