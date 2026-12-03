namespace Cuentas.Application.DTOs;

/// <summary>Datos necesarios para crear una cuenta bancaria.</summary>
public sealed record CrearCuentaRequest
{
    public required string NumeroCuenta { get; init; }

    public required string TipoCuenta { get; init; }

    public required decimal SaldoInicial { get; init; }

    public required int ClienteId { get; init; }

    public bool Estado { get; init; } = true;
}

/// <summary>Datos para reemplazar los datos editables de una cuenta bancaria.</summary>
public sealed record ActualizarCuentaRequest
{
    public required string NumeroCuenta { get; init; }

    public required string TipoCuenta { get; init; }

    public required int ClienteId { get; init; }

    public required bool Estado { get; init; }
}

/// <summary>Datos opcionales para actualizar parcialmente una cuenta bancaria.</summary>
public sealed record ActualizarParcialCuentaRequest
{
    public string? NumeroCuenta { get; init; }

    public string? TipoCuenta { get; init; }

    public int? ClienteId { get; init; }

    public bool? Estado { get; init; }
}

/// <summary>Cuenta bancaria expuesta por la API.</summary>
public sealed record CuentaResponse(
    int Id,
    string NumeroCuenta,
    string TipoCuenta,
    decimal SaldoInicial,
    decimal SaldoActual,
    bool Estado,
    int ClienteId);
