namespace Cuentas.Domain.Entities;

public sealed class Movimiento
{
    private Movimiento()
    {
    }

    public Movimiento(DateTime fecha, string tipoMovimiento, decimal valor, decimal saldo, int cuentaId)
    {
        ValidarDatos(fecha, tipoMovimiento, valor, saldo);
        Fecha = NormalizarFecha(fecha);
        TipoMovimiento = tipoMovimiento.Trim();
        Valor = valor;
        Saldo = saldo;
        CuentaId = cuentaId;
    }

    public long Id { get; private set; }

    public DateTime Fecha { get; private set; }

    public string TipoMovimiento { get; private set; } = string.Empty;

    public decimal Valor { get; private set; }

    public decimal Saldo { get; private set; }

    public int CuentaId { get; private set; }

    public void Actualizar(DateTime fecha, string tipoMovimiento, decimal valor, decimal saldo)
    {
        ValidarDatos(fecha, tipoMovimiento, valor, saldo);
        Fecha = NormalizarFecha(fecha);
        TipoMovimiento = tipoMovimiento.Trim();
        Valor = valor;
        Saldo = saldo;
    }

    private static void ValidarDatos(DateTime fecha, string tipoMovimiento, decimal valor, decimal saldo)
    {
        if (fecha == default)
        {
            throw new ArgumentException("La fecha del movimiento es obligatoria.", nameof(fecha));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(tipoMovimiento);
        if (tipoMovimiento.Trim().Length > 30)
        {
            throw new ArgumentOutOfRangeException(nameof(tipoMovimiento), "No puede superar 30 caracteres.");
        }

        if (valor == 0)
        {
            throw new ArgumentException("El valor debe ser diferente de cero.", nameof(valor));
        }

        if (saldo < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(saldo), "El saldo no puede ser negativo.");
        }
    }

    private static DateTime NormalizarFecha(DateTime fecha) =>
        fecha.Kind switch
        {
            DateTimeKind.Utc => fecha,
            DateTimeKind.Local => fecha.ToUniversalTime(),
            _ => DateTime.SpecifyKind(fecha, DateTimeKind.Utc)
        };
}
