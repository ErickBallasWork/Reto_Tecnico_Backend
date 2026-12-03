namespace Cuentas.Application.DTOs;

/// <summary>Movimiento incluido en el estado de cuenta de un cliente.</summary>
public sealed record EstadoCuentaMovimientoResponse(
    string Fecha,
    string Cliente,
    string NumeroCuenta,
    string Tipo,
    decimal SaldoInicial,
    bool Estado,
    string Movimiento,
    decimal SaldoDisponible);
