using Clientes.Domain.Entities;
using Clientes.Domain.Exceptions;
using Clientes.Domain.Repositories;
using Clientes.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Clientes.Infrastructure.Repositories;

public sealed class ClienteRepository(ClientesDbContext dbContext) : IClienteRepository
{
    public async Task<IReadOnlyList<Cliente>> ObtenerTodosAsync(CancellationToken cancellationToken) =>
        await dbContext.Clientes
            .AsNoTracking()
            .OrderBy(cliente => cliente.ClienteId)
            .ToListAsync(cancellationToken);

    public Task<Cliente?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken) =>
        dbContext.Clientes.SingleOrDefaultAsync(cliente => cliente.Id == id, cancellationToken);

    public async Task<Cliente> AgregarAsync(Cliente cliente, CancellationToken cancellationToken)
    {
        await dbContext.Clientes.AddAsync(cliente, cancellationToken);
        await GuardarCambiosAsync(cancellationToken);
        return cliente;
    }

    public async Task<Cliente> ActualizarAsync(Cliente cliente, CancellationToken cancellationToken)
    {
        await GuardarCambiosAsync(cancellationToken);
        return cliente;
    }

    public async Task EliminarAsync(Cliente cliente, CancellationToken cancellationToken)
    {
        dbContext.Clientes.Remove(cliente);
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
            throw new ConflictoEntidadException(
                "Ya existe un cliente con la misma identificación.",
                exception);
        }
    }
}
