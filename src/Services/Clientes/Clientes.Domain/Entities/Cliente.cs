namespace Clientes.Domain.Entities;

public sealed class Cliente : Persona
{
    private Cliente()
    {
    }

    public Cliente(
        string nombre,
        string? genero,
        int? edad,
        string identificacion,
        string direccion,
        string telefono,
        string contrasena,
        bool estado = true)
        : base(nombre, genero, edad, identificacion, direccion, telefono)
    {
        CambiarContrasena(contrasena);
        Estado = estado;
    }

    public int ClienteId { get; private set; }

    public string Contrasena { get; private set; } = string.Empty;

    public bool Estado { get; private set; }

    public void CambiarContrasena(string contrasena)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(contrasena);
        var valor = contrasena.Trim();
        if (valor.Length > 255)
        {
            throw new ArgumentOutOfRangeException(nameof(contrasena), "No puede superar 255 caracteres.");
        }

        Contrasena = valor;
    }

    public void CambiarEstado(bool estado)
    {
        Estado = estado;
    }
}
