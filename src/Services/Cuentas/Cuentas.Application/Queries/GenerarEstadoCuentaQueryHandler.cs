using System.Globalization;
using Cuentas.Application.DTOs;
using Cuentas.Domain.Exceptions;

namespace Cuentas.Application.Queries;

public sealed class GenerarEstadoCuentaQueryHandler(IEstadoCuentaReadRepository repository)
{
    private static readonly string[] FormatosFecha = ["dd/MM/yyyy", "yyyy-MM-dd"];

    public async Task<IReadOnlyList<EstadoCuentaMovimientoResponse>> HandleAsync(
        GenerarEstadoCuentaQuery query,
        CancellationToken cancellationToken)
    {
        var (desde, hasta) = InterpretarRango(query.Fecha);
        if (query.ClienteId is <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(query.ClienteId), "clienteId debe ser mayor que cero.");
        }

        if (query.ClienteId is int clienteId &&
            !await repository.ClienteExisteAsync(clienteId, cancellationToken))
        {
            throw new EntidadNoEncontradaException($"No se encontró el cliente con id {clienteId}.");
        }

        var desdeUtc = desde.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var hastaUtcExclusivo = hasta == DateOnly.MaxValue
            ? DateTime.MaxValue
            : hasta.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var movimientos = await repository.ObtenerMovimientosAsync(
            desdeUtc,
            hastaUtcExclusivo,
            query.ClienteId,
            cancellationToken);

        return movimientos
            .Select(movimiento => new EstadoCuentaMovimientoResponse(
                movimiento.Fecha.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
                movimiento.Cliente,
                movimiento.NumeroCuenta,
                movimiento.Tipo,
                movimiento.SaldoInicial,
                movimiento.Estado,
                movimiento.Valor.ToString("+0.00;-0.00;0.00", CultureInfo.InvariantCulture),
                movimiento.SaldoDisponible))
            .ToArray();
    }

    private static (DateOnly Desde, DateOnly Hasta) InterpretarRango(string? fecha)
    {
        var partes = fecha?.Split(',', StringSplitOptions.TrimEntries);
        if (partes is not { Length: 2 } ||
            !DateOnly.TryParseExact(partes[0], FormatosFecha, CultureInfo.InvariantCulture, DateTimeStyles.None, out var desde) ||
            !DateOnly.TryParseExact(partes[1], FormatosFecha, CultureInfo.InvariantCulture, DateTimeStyles.None, out var hasta))
        {
            throw new ArgumentException(
                "El parámetro fecha debe tener el formato fechaInicio,fechaFin usando dd/MM/yyyy o yyyy-MM-dd.",
                nameof(fecha));
        }

        if (hasta < desde)
        {
            throw new ArgumentException("La fecha final debe ser igual o posterior a la fecha inicial.", nameof(fecha));
        }

        return (desde, hasta);
    }
}
