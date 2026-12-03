using Clientes.Domain.Entities;
using Xunit;

namespace Clientes.UnitTests;

public sealed class ClienteDomainTests
{
    [Fact]
    public void ConstructorRejectsNegativeAge()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Cliente("Ana Perez", null, -1, "ID-1", "Calle 1", "0990000000", "clave"));
    }

    [Fact]
    public void UpdateTrimsPersonDataAndCanChangeState()
    {
        var cliente = new Cliente("Ana Perez", null, 30, "ID-1", "Calle 1", "0990000000", "clave");

        cliente.ActualizarDatos("  Ana Perez  ", null, 31, "ID-1", "  Calle 2  ", "0990000000");
        cliente.CambiarEstado(false);

        Assert.Equal("Ana Perez", cliente.Nombre);
        Assert.Equal("Calle 2", cliente.Direccion);
        Assert.Equal(31, cliente.Edad);
        Assert.False(cliente.Estado);
    }
}
