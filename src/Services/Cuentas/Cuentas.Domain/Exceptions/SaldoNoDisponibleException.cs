namespace Cuentas.Domain.Exceptions;

public sealed class SaldoNoDisponibleException(string message) : Exception(message);
