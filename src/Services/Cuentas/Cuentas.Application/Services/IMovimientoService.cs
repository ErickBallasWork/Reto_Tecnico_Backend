using Cuentas.Application.DTOs;

namespace Cuentas.Application.Services;

public interface IMovimientoService
{
    Task<IReadOnlyList<MovimientoResponse>> ObtenerTodosAsync(CancellationToken cancellationToken);

    Task<MovimientoResponse> ObtenerPorIdAsync(long id, CancellationToken cancellationToken);

    Task<MovimientoResponse> CrearAsync(CrearMovimientoRequest request, CancellationToken cancellationToken);

    Task<MovimientoResponse> ActualizarAsync(
        long id,
        ActualizarMovimientoRequest request,
        CancellationToken cancellationToken);

    Task<MovimientoResponse> ActualizarParcialAsync(
        long id,
        ActualizarParcialMovimientoRequest request,
        CancellationToken cancellationToken);

    Task EliminarAsync(long id, CancellationToken cancellationToken);
}
