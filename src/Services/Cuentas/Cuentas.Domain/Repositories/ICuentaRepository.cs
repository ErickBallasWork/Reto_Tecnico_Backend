using Cuentas.Domain.Entities;

namespace Cuentas.Domain.Repositories;

public interface ICuentaRepository
{
    Task<IReadOnlyList<Cuenta>> ObtenerTodasAsync(CancellationToken cancellationToken);

    Task<Cuenta?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken);

    Task<Cuenta> AgregarAsync(Cuenta cuenta, CancellationToken cancellationToken);

    Task<Cuenta> ActualizarAsync(Cuenta cuenta, CancellationToken cancellationToken);

    Task EliminarAsync(Cuenta cuenta, CancellationToken cancellationToken);
}
