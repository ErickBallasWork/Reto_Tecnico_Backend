using Cuentas.Domain.Entities;

namespace Cuentas.Domain.Repositories;

public interface IMovimientoRepository
{
    Task<IReadOnlyList<Movimiento>> ObtenerTodosAsync(CancellationToken cancellationToken);

    Task<Movimiento?> ObtenerPorIdAsync(long id, CancellationToken cancellationToken);

    Task<Movimiento> RegistrarAsync(
        int cuentaId,
        decimal valor,
        string tipoMovimiento,
        DateTime fecha,
        CancellationToken cancellationToken);

    Task<Movimiento> ActualizarUltimoAsync(
        long id,
        decimal? valor,
        string? tipoMovimiento,
        DateTimeOffset? fecha,
        CancellationToken cancellationToken);

    Task EliminarUltimoAsync(long id, CancellationToken cancellationToken);
}
