namespace Cuentas.Domain.Exceptions;

public sealed class ClienteInactivoException(string message) : Exception(message);
