namespace Clientes.Domain.Exceptions;

public sealed class ConflictoEntidadException(string message, Exception? innerException = null)
    : Exception(message, innerException);
