using Clientes.Application.DTOs;

namespace Clientes.Application.Services;

public interface IClienteService
{
    Task<IReadOnlyList<ClienteResponse>> ObtenerClientesAsync(CancellationToken cancellationToken);

    Task<ClienteResponse?> ObtenerClientePorIdAsync(int id, CancellationToken cancellationToken);

    Task<ClienteResponse> CrearClienteAsync(CrearClienteRequest request, CancellationToken cancellationToken);

    Task<ClienteResponse> ActualizarClienteAsync(int id, ActualizarClienteRequest request, CancellationToken cancellationToken);

    Task<ClienteResponse> ActualizarParcialClienteAsync(int id, ActualizarParcialClienteRequest request, CancellationToken cancellationToken);

    Task EliminarClienteAsync(int id, CancellationToken cancellationToken);
}
