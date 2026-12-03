using Cuentas.Domain.Entities;
using Cuentas.Domain.Repositories;
using Cuentas.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Cuentas.Infrastructure.Repositories;

public sealed class ClienteReplicaRepository(CuentasDbContext dbContext) : IClienteReplicaRepository
{
    public Task<ClienteReplica?> ObtenerPorIdAsync(int clienteId, CancellationToken cancellationToken) =>
        dbContext.ClientesReplica
            .AsNoTracking()
            .SingleOrDefaultAsync(cliente => cliente.ClienteId == clienteId, cancellationToken);
}
