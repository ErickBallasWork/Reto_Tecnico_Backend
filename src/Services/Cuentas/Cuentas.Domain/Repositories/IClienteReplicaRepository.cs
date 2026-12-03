using Cuentas.Domain.Entities;

namespace Cuentas.Domain.Repositories;

public interface IClienteReplicaRepository
{
    Task<ClienteReplica?> ObtenerPorIdAsync(int clienteId, CancellationToken cancellationToken);
}
