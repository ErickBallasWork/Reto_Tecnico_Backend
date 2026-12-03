using Cuentas.Domain.Exceptions;

namespace Cuentas.Domain.Entities;

public sealed class Cuenta
{
    private Cuenta()
    {
    }

    public Cuenta(
        string numeroCuenta,
        string tipoCuenta,
        decimal saldoInicial,
        int clienteId,
        bool estado = true)
    {
        NumeroCuenta = ValidarTexto(numeroCuenta, nameof(numeroCuenta));
        TipoCuenta = ValidarTexto(tipoCuenta, nameof(tipoCuenta));
        if (saldoInicial < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(saldoInicial), "El saldo inicial no puede ser negativo.");
        }

        if (clienteId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(clienteId), "El cliente debe ser válido.");
        }

        SaldoInicial = saldoInicial;
        SaldoActual = saldoInicial;
        ClienteId = clienteId;
        Estado = estado;
    }

    public int Id { get; private set; }

    public string NumeroCuenta { get; private set; } = string.Empty;

    public string TipoCuenta { get; private set; } = string.Empty;

    public decimal SaldoInicial { get; private set; }

    public decimal SaldoActual { get; private set; }

    public bool Estado { get; private set; }

    public int ClienteId { get; private set; }

    public void ActualizarDatos(string numeroCuenta, string tipoCuenta, int clienteId)
    {
        if (clienteId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(clienteId), "El cliente debe ser válido.");
        }

        NumeroCuenta = ValidarTexto(numeroCuenta, nameof(numeroCuenta));
        TipoCuenta = ValidarTexto(tipoCuenta, nameof(tipoCuenta));
        ClienteId = clienteId;
    }

    public void CambiarEstado(bool estado)
    {
        Estado = estado;
    }

    public Movimiento RegistrarMovimiento(decimal valor, string tipoMovimiento, DateTime fecha)
    {
        if (valor == 0)
        {
            throw new ArgumentException("El valor debe ser diferente de cero.", nameof(valor));
        }

        if (!Estado)
        {
            throw new InvalidOperationException("La cuenta está inactiva.");
        }

        var saldoResultante = SaldoActual + valor;
        if (saldoResultante < 0)
        {
            throw new SaldoNoDisponibleException("Saldo no disponible");
        }

        var movimiento = new Movimiento(fecha, tipoMovimiento, valor, saldoResultante, Id);
        SaldoActual = saldoResultante;
        return movimiento;
    }

    public void RevertirMovimiento(decimal valor)
    {
        var saldoResultante = SaldoActual - valor;
        if (saldoResultante < 0)
        {
            throw new SaldoNoDisponibleException("Saldo no disponible");
        }

        SaldoActual = saldoResultante;
    }

    private static string ValidarTexto(string valor, string parametro)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(valor, parametro);
        var texto = valor.Trim();
        if (texto.Length > 30)
        {
            throw new ArgumentOutOfRangeException(parametro, "No puede superar 30 caracteres.");
        }

        return texto;
    }
}
