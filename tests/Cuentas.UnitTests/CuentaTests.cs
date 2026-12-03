using Cuentas.Domain.Entities;
using Cuentas.Domain.Exceptions;
using Xunit;

namespace Cuentas.UnitTests;

public sealed class CuentaTests
{
    [Fact]
    public void RegistrarMovimiento_RejectsZeroValue()
    {
        var cuenta = CrearCuenta();

        var exception = Assert.Throws<ArgumentException>(
            () => cuenta.RegistrarMovimiento(0, "Depósito", DateTime.UtcNow));

        Assert.Equal("valor", exception.ParamName);
    }

    [Fact]
    public void RegistrarMovimiento_RejectsInactiveAccount()
    {
        var cuenta = CrearCuenta(estado: false);

        Assert.Throws<InvalidOperationException>(
            () => cuenta.RegistrarMovimiento(10, "Depósito", DateTime.UtcNow));
    }

    [Fact]
    public void RegistrarMovimiento_RejectsWithdrawalThatWouldOverdraw()
    {
        var cuenta = CrearCuenta();

        var exception = Assert.Throws<SaldoNoDisponibleException>(
            () => cuenta.RegistrarMovimiento(-101, "Retiro", DateTime.UtcNow));

        Assert.Equal("Saldo no disponible", exception.Message);
        Assert.Equal(100, cuenta.SaldoActual);
    }

    [Fact]
    public void RegistrarMovimiento_UpdatesBalanceAndReturnsResultingSaldo()
    {
        var cuenta = CrearCuenta();

        var movimiento = cuenta.RegistrarMovimiento(-25, "Retiro", DateTime.UtcNow);

        Assert.Equal(75, cuenta.SaldoActual);
        Assert.Equal(75, movimiento.Saldo);
        Assert.Equal(-25, movimiento.Valor);
    }

    [Fact]
    public void RegistrarMovimiento_DepositAddsToBalance()
    {
        var cuenta = CrearCuenta();

        var movimiento = cuenta.RegistrarMovimiento(600, "Depósito", DateTime.UtcNow);

        Assert.Equal(700, cuenta.SaldoActual);
        Assert.Equal(700, movimiento.Saldo);
        Assert.Equal(600, movimiento.Valor);
    }

    [Fact]
    public void RegistrarMovimiento_WithdrawalRetainsSignedValue()
    {
        var cuenta = CrearCuenta();

        var movimiento = cuenta.RegistrarMovimiento(-40, "Retiro", DateTime.UtcNow);

        Assert.Equal(60, cuenta.SaldoActual);
        Assert.Equal(-40, movimiento.Valor);
    }

    private static Cuenta CrearCuenta(bool estado = true) =>
        new("478758", "Ahorro", 100, 1, estado);
}
