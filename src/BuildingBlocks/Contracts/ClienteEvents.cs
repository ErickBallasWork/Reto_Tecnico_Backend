namespace Contracts;

public sealed record ClienteCreadoEvent(Guid EventId, int ClienteId, string Nombre);

public sealed record ClienteActualizadoEvent(Guid EventId, int ClienteId, string Nombre);

public sealed record ClienteEliminadoEvent(Guid EventId, int ClienteId);
