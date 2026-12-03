using Clientes.Domain.Entities;

namespace Clientes.Domain.Repositories;

public interface IClienteRepository
{
    Task<IReadOnlyList<Cliente>> ObtenerTodosAsync(CancellationToken cancellationToken);

    Task<Cliente?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken);

    Task<Cliente> AgregarAsync(Cliente cliente, CancellationToken cancellationToken);

    Task<Cliente> ActualizarAsync(Cliente cliente, CancellationToken cancellationToken);

    Task EliminarAsync(Cliente cliente, CancellationToken cancellationToken);
}
