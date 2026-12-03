using Cuentas.Domain.Entities;
using Cuentas.Domain.Exceptions;
using Cuentas.Domain.Repositories;
using Cuentas.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Cuentas.Infrastructure.Repositories;

public sealed class MovimientoRepository(CuentasDbContext dbContext) : IMovimientoRepository
{
    public async Task<IReadOnlyList<Movimiento>> ObtenerTodosAsync(CancellationToken cancellationToken) =>
        await dbContext.Movimientos
            .AsNoTracking()
            .OrderBy(movimiento => movimiento.Id)
            .ToListAsync(cancellationToken);

    public Task<Movimiento?> ObtenerPorIdAsync(long id, CancellationToken cancellationToken) =>
        dbContext.Movimientos
            .AsNoTracking()
            .SingleOrDefaultAsync(movimiento => movimiento.Id == id, cancellationToken);

    public async Task<Movimiento> RegistrarAsync(
        int cuentaId,
        decimal valor,
        string tipoMovimiento,
        DateTime fecha,
        CancellationToken cancellationToken)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
        var cuenta = await ObtenerCuentaConBloqueoAsync(cuentaId, cancellationToken)
            ?? throw new EntidadNoEncontradaException($"No se encontró la cuenta con id {cuentaId}.");

        var fechaUtc = fecha.Kind switch
        {
            DateTimeKind.Utc => fecha,
            DateTimeKind.Local => fecha.ToUniversalTime(),
            _ => DateTime.SpecifyKind(fecha, DateTimeKind.Utc)
        };
        var ultimoMovimiento = await dbContext.Movimientos
            .Where(movimiento => movimiento.CuentaId == cuentaId)
            .OrderByDescending(movimiento => movimiento.Fecha)
            .ThenByDescending(movimiento => movimiento.Id)
            .FirstOrDefaultAsync(cancellationToken);
        if (ultimoMovimiento is not null && fechaUtc < ultimoMovimiento.Fecha)
        {
            throw new ConflictoEntidadException("Los movimientos deben registrarse en orden cronológico.");
        }

        var movimiento = cuenta.RegistrarMovimiento(valor, tipoMovimiento, fechaUtc);
        await dbContext.Movimientos.AddAsync(movimiento, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return movimiento;
    }

    public async Task<Movimiento> ActualizarUltimoAsync(
        long id,
        decimal? valor,
        string? tipoMovimiento,
        DateTimeOffset? fecha,
        CancellationToken cancellationToken)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
        var referencia = await dbContext.Movimientos
            .AsNoTracking()
            .SingleOrDefaultAsync(movimiento => movimiento.Id == id, cancellationToken)
            ?? throw new EntidadNoEncontradaException($"No se encontró el movimiento con id {id}.");

        var cuenta = await ObtenerCuentaConBloqueoAsync(referencia.CuentaId, cancellationToken)
            ?? throw new EntidadNoEncontradaException($"No se encontró la cuenta con id {referencia.CuentaId}.");
        var movimiento = await dbContext.Movimientos
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw new EntidadNoEncontradaException($"No se encontró el movimiento con id {id}.");

        if (await ExisteMovimientoPosteriorAsync(movimiento, movimiento.Fecha, cancellationToken))
        {
            throw new ConflictoEntidadException("Solo se puede actualizar el último movimiento de la cuenta.");
        }

        var fechaActualizada = fecha?.UtcDateTime ?? movimiento.Fecha;
        var valorActualizado = valor ?? movimiento.Valor;
        var tipoActualizado = tipoMovimiento ?? movimiento.TipoMovimiento;
        if (await ExisteMovimientoPosteriorAsync(movimiento, fechaActualizada, cancellationToken))
        {
            throw new ConflictoEntidadException("La fecha actualizada debe mantener el movimiento al final del historial.");
        }

        cuenta.RevertirMovimiento(movimiento.Valor);
        var reemplazo = cuenta.RegistrarMovimiento(valorActualizado, tipoActualizado, fechaActualizada);
        movimiento.Actualizar(fechaActualizada, tipoActualizado, valorActualizado, reemplazo.Saldo);

        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return movimiento;
    }

    public async Task EliminarUltimoAsync(long id, CancellationToken cancellationToken)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
        var referencia = await dbContext.Movimientos
            .AsNoTracking()
            .SingleOrDefaultAsync(movimiento => movimiento.Id == id, cancellationToken)
            ?? throw new EntidadNoEncontradaException($"No se encontró el movimiento con id {id}.");

        var cuenta = await ObtenerCuentaConBloqueoAsync(referencia.CuentaId, cancellationToken)
            ?? throw new EntidadNoEncontradaException($"No se encontró la cuenta con id {referencia.CuentaId}.");
        var movimiento = await dbContext.Movimientos
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw new EntidadNoEncontradaException($"No se encontró el movimiento con id {id}.");

        if (await ExisteMovimientoPosteriorAsync(movimiento, movimiento.Fecha, cancellationToken))
        {
            throw new ConflictoEntidadException("Solo se puede eliminar el último movimiento de la cuenta.");
        }

        cuenta.RevertirMovimiento(movimiento.Valor);
        dbContext.Movimientos.Remove(movimiento);
        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    private Task<Cuenta?> ObtenerCuentaConBloqueoAsync(int cuentaId, CancellationToken cancellationToken) =>
        dbContext.Database.ProviderName == "Npgsql.EntityFrameworkCore.PostgreSQL"
            ? dbContext.Cuentas
                .FromSqlInterpolated($"SELECT * FROM cuentas WHERE cuenta_id = {cuentaId} FOR UPDATE")
                .SingleOrDefaultAsync(cancellationToken)
            : dbContext.Cuentas.SingleOrDefaultAsync(cuenta => cuenta.Id == cuentaId, cancellationToken);

    private Task<bool> ExisteMovimientoPosteriorAsync(
        Movimiento movimiento,
        DateTime fecha,
        CancellationToken cancellationToken) =>
        dbContext.Movimientos.AnyAsync(
            otro => otro.CuentaId == movimiento.CuentaId &&
                    otro.Id != movimiento.Id &&
                    (otro.Fecha > fecha || (otro.Fecha == fecha && otro.Id > movimiento.Id)),
            cancellationToken);
}
