using Cuentas.Application.DTOs;

namespace Cuentas.Application.Services;

public interface ICuentaService
{
    Task<IReadOnlyList<CuentaResponse>> ObtenerTodasAsync(CancellationToken cancellationToken);

    Task<CuentaResponse> ObtenerPorIdAsync(int id, CancellationToken cancellationToken);

    Task<CuentaResponse> CrearAsync(CrearCuentaRequest request, CancellationToken cancellationToken);

    Task<CuentaResponse> ActualizarAsync(int id, ActualizarCuentaRequest request, CancellationToken cancellationToken);

    Task<CuentaResponse> ActualizarParcialAsync(
        int id,
        ActualizarParcialCuentaRequest request,
        CancellationToken cancellationToken);

    Task EliminarAsync(int id, CancellationToken cancellationToken);
}
