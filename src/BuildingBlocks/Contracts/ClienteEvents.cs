namespace Contracts;

public interface IClienteIntegrationEvent
{
    Guid EventId { get; }

    DateTimeOffset OccurredOn { get; }

    int ClienteId { get; }

    string Nombre { get; }

    bool Estado { get; }
}

public static class ClienteEventRoutingKeys
{
    public const string Creado = "cliente.creado";
    public const string Actualizado = "cliente.actualizado";
    public const string Eliminado = "cliente.eliminado";
}

public static class ClienteIntegrationEventNames
{
    public const string Exchange = "clientes.events";
    public const string CuentasQueue = "cuentas.clientes.events";
}

public sealed record ClienteCreadoEvent(
    Guid EventId,
    DateTimeOffset OccurredOn,
    int ClienteId,
    string Nombre,
    bool Estado) : IClienteIntegrationEvent;

public sealed record ClienteActualizadoEvent(
    Guid EventId,
    DateTimeOffset OccurredOn,
    int ClienteId,
    string Nombre,
    bool Estado) : IClienteIntegrationEvent;

public sealed record ClienteEliminadoEvent(
    Guid EventId,
    DateTimeOffset OccurredOn,
    int ClienteId,
    string Nombre,
    bool Estado) : IClienteIntegrationEvent;
