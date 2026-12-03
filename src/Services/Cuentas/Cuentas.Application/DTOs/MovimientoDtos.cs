namespace Cuentas.Application.DTOs;

/// <summary>Datos para registrar un movimiento en una cuenta.</summary>
public sealed record CrearMovimientoRequest
{
    public required int CuentaId { get; init; }

    public required string TipoMovimiento { get; init; }

    public required decimal Valor { get; init; }

    public required DateTimeOffset Fecha { get; init; }
}

/// <summary>Datos para reemplazar un movimiento existente.</summary>
public sealed record ActualizarMovimientoRequest
{
    public required string TipoMovimiento { get; init; }

    public required decimal Valor { get; init; }

    public required DateTimeOffset Fecha { get; init; }
}

/// <summary>Datos opcionales para actualizar parcialmente un movimiento.</summary>
public sealed record ActualizarParcialMovimientoRequest
{
    public string? TipoMovimiento { get; init; }

    public decimal? Valor { get; init; }

    public DateTimeOffset? Fecha { get; init; }
}

/// <summary>Movimiento financiero registrado en una cuenta.</summary>
public sealed record MovimientoResponse(
    long Id,
    DateTimeOffset Fecha,
    string TipoMovimiento,
    decimal Valor,
    decimal Saldo,
    int CuentaId);
