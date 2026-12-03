using Cuentas.Application.Queries;
using Cuentas.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Cuentas.Infrastructure.Repositories;

public sealed class EstadoCuentaReadRepository(CuentasDbContext dbContext) : IEstadoCuentaReadRepository
{
    public Task<bool> ClienteExisteAsync(int clienteId, CancellationToken cancellationToken) =>
        dbContext.ClientesReplica
            .AsNoTracking()
            .AnyAsync(cliente => cliente.ClienteId == clienteId, cancellationToken);

    public async Task<IReadOnlyList<EstadoCuentaMovimientoData>> ObtenerMovimientosAsync(
        DateTime desdeUtc,
        DateTime hastaUtcExclusivo,
        int? clienteId,
        CancellationToken cancellationToken)
    {
        var consulta =
            from movimiento in dbContext.Movimientos.AsNoTracking()
            join cuenta in dbContext.Cuentas.AsNoTracking()
                on movimiento.CuentaId equals cuenta.Id
            join cliente in dbContext.ClientesReplica.AsNoTracking()
                on cuenta.ClienteId equals cliente.ClienteId
            where movimiento.Fecha >= desdeUtc && movimiento.Fecha < hastaUtcExclusivo
            select new
            {
                movimiento.Fecha,
                Cliente = cliente.Nombre,
                cuenta.NumeroCuenta,
                Tipo = cuenta.TipoCuenta,
                cuenta.SaldoInicial,
                cuenta.Estado,
                movimiento.Valor,
                SaldoDisponible = movimiento.Saldo,
                movimiento.Id,
                cuenta.ClienteId
            };

        if (clienteId.HasValue)
        {
            consulta = consulta.Where(movimiento => movimiento.ClienteId == clienteId.Value);
        }

        var filas = await consulta
            .OrderBy(movimiento => movimiento.Fecha)
            .ThenBy(movimiento => movimiento.Id)
            .Select(movimiento => new EstadoCuentaMovimientoData(
                movimiento.Fecha,
                movimiento.Cliente,
                movimiento.NumeroCuenta,
                movimiento.Tipo,
                movimiento.SaldoInicial,
                movimiento.Estado,
                movimiento.Valor,
                movimiento.SaldoDisponible))
            .ToListAsync(cancellationToken);

        return filas;
    }
}
