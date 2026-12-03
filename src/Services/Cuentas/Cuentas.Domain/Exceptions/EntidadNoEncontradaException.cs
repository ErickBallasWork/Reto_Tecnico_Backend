namespace Cuentas.Domain.Exceptions;

public sealed class EntidadNoEncontradaException(string message) : Exception(message);
