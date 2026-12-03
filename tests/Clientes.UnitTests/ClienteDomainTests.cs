using Clientes.Domain.Entities;
using Xunit;

namespace Clientes.UnitTests;

public sealed class ClienteDomainTests
{
    [Fact]
    public void Constructor_CreatesValidClientAndPreservesPersonaInheritance()
    {
        var cliente = CrearCliente();
        var persona = Assert.IsAssignableFrom<Persona>(cliente);

        Assert.Equal("Ana Perez", persona.Nombre);
        Assert.Equal("ID-1", persona.Identificacion);
        Assert.Equal("Calle 1", persona.Direccion);
        Assert.Equal("0990000000", persona.Telefono);
        Assert.Equal("Femenino", persona.Genero);
        Assert.Equal(30, persona.Edad);
        Assert.Equal("clave", cliente.Contrasena);
        Assert.True(cliente.Estado);
    }

    [Fact]
    public void ActualizarDatos_UpdatesAndTrimsPersonaFields()
    {
        var cliente = CrearCliente();

        cliente.ActualizarDatos("  Ana Lucia  ", "  Mujer  ", 31, "ID-2", "  Calle 2  ", "0991111111");

        Assert.Equal("Ana Lucia", cliente.Nombre);
        Assert.Equal("Mujer", cliente.Genero);
        Assert.Equal(31, cliente.Edad);
        Assert.Equal("ID-2", cliente.Identificacion);
        Assert.Equal("Calle 2", cliente.Direccion);
        Assert.Equal("0991111111", cliente.Telefono);
    }

    [Fact]
    public void ActualizarDatos_DoesNotPartiallyMutateClientWhenInvariantFails()
    {
        var cliente = CrearCliente();

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            cliente.ActualizarDatos("Nuevo nombre", null, -1, "ID-2", "Calle 2", "0991111111"));

        Assert.Equal("Ana Perez", cliente.Nombre);
        Assert.Equal("ID-1", cliente.Identificacion);
        Assert.Equal(30, cliente.Edad);
    }

    [Fact]
    public void CambiarEstado_UpdatesClientState()
    {
        var cliente = CrearCliente();

        cliente.CambiarEstado(false);

        Assert.False(cliente.Estado);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Constructor_RejectsBlankRequiredText(string texto)
    {
        Assert.Throws<ArgumentException>(() =>
            new Cliente(texto, null, 30, "ID-1", "Calle 1", "0990000000", "clave"));
        Assert.Throws<ArgumentException>(() =>
            new Cliente("Ana Perez", null, 30, texto, "Calle 1", "0990000000", "clave"));
        Assert.Throws<ArgumentException>(() =>
            new Cliente("Ana Perez", null, 30, "ID-1", texto, "0990000000", "clave"));
        Assert.Throws<ArgumentException>(() =>
            new Cliente("Ana Perez", null, 30, "ID-1", "Calle 1", texto, "clave"));
        Assert.Throws<ArgumentException>(() =>
            new Cliente("Ana Perez", null, 30, "ID-1", "Calle 1", "0990000000", texto));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(32768)]
    public void Constructor_RejectsAgeOutsideSupportedRange(int edad)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Cliente("Ana Perez", null, edad, "ID-1", "Calle 1", "0990000000", "clave"));
    }

    [Fact]
    public void Constructor_RejectsTextLongerThanDatabaseLimits()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Cliente(new string('N', 121), null, 30, "ID-1", "Calle 1", "0990000000", "clave"));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Cliente("Ana Perez", new string('G', 31), 30, "ID-1", "Calle 1", "0990000000", "clave"));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Cliente("Ana Perez", null, 30, new string('I', 31), "Calle 1", "0990000000", "clave"));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Cliente("Ana Perez", null, 30, "ID-1", new string('D', 201), "0990000000", "clave"));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Cliente("Ana Perez", null, 30, "ID-1", "Calle 1", new string('T', 31), "clave"));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Cliente("Ana Perez", null, 30, "ID-1", "Calle 1", "0990000000", new string('x', 256)));
    }

    [Fact]
    public void Constructor_RejectsWhitespaceOptionalGender()
    {
        Assert.Throws<ArgumentException>(() =>
            new Cliente("Ana Perez", "  ", 30, "ID-1", "Calle 1", "0990000000", "clave"));
    }

    [Fact]
    public void CambiarContrasena_RejectsWhitespace()
    {
        var cliente = CrearCliente();

        Assert.Throws<ArgumentException>(() => cliente.CambiarContrasena("  "));
        Assert.Equal("clave", cliente.Contrasena);
    }

    private static Cliente CrearCliente() =>
        new("Ana Perez", "Femenino", 30, "ID-1", "Calle 1", "0990000000", "clave");
}
