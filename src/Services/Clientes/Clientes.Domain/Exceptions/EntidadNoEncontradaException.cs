namespace Clientes.Domain.Exceptions;

public sealed class EntidadNoEncontradaException(string message) : Exception(message);
