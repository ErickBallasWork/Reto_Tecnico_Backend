using Cuentas.Domain.Entities;
using Cuentas.Domain.Exceptions;
using Cuentas.Domain.Repositories;
using Cuentas.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Cuentas.Infrastructure.Repositories;

public sealed class CuentaRepository(CuentasDbContext dbContext) : ICuentaRepository
{
    public async Task<IReadOnlyList<Cuenta>> ObtenerTodasAsync(CancellationToken cancellationToken) =>
        await dbContext.Cuentas
            .AsNoTracking()
            .OrderBy(cuenta => cuenta.Id)
            .ToListAsync(cancellationToken);

    public Task<Cuenta?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken) =>
        dbContext.Cuentas.AsNoTracking().SingleOrDefaultAsync(cuenta => cuenta.Id == id, cancellationToken);

    public async Task<Cuenta> AgregarAsync(Cuenta cuenta, CancellationToken cancellationToken)
    {
        await dbContext.Cuentas.AddAsync(cuenta, cancellationToken);
        await GuardarCambiosAsync(cancellationToken);
        return cuenta;
    }

    public async Task<Cuenta> ActualizarAsync(Cuenta cuenta, CancellationToken cancellationToken)
    {
        dbContext.Cuentas.Update(cuenta);
        await GuardarCambiosAsync(cancellationToken);
        return cuenta;
    }

    public async Task EliminarAsync(Cuenta cuenta, CancellationToken cancellationToken)
    {
        dbContext.Cuentas.Remove(cuenta);
        await GuardarCambiosAsync(cancellationToken);
    }

    private async Task GuardarCambiosAsync(CancellationToken cancellationToken)
    {
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is PostgresException
            {
                SqlState: PostgresErrorCodes.UniqueViolation
            })
        {
            throw new ConflictoEntidadException("Ya existe una cuenta con ese número de cuenta.", exception);
        }
    }
}
