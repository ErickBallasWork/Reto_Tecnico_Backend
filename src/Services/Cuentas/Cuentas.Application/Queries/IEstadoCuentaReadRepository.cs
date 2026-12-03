namespace Cuentas.Application.Queries;

public interface IEstadoCuentaReadRepository
{
    Task<bool> ClienteExisteAsync(int clienteId, CancellationToken cancellationToken);

    Task<IReadOnlyList<EstadoCuentaMovimientoData>> ObtenerMovimientosAsync(
        DateTime desdeUtc,
        DateTime hastaUtcExclusivo,
        int? clienteId,
        CancellationToken cancellationToken);
}

public sealed record EstadoCuentaMovimientoData(
    DateTime Fecha,
    string Cliente,
    string NumeroCuenta,
    string Tipo,
    decimal SaldoInicial,
    bool Estado,
    decimal Valor,
    decimal SaldoDisponible);
