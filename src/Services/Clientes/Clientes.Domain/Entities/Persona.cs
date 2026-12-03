namespace Clientes.Domain.Entities;

public abstract class Persona
{
    protected Persona()
    {
    }

    protected Persona(
        string nombre,
        string? genero,
        int? edad,
        string identificacion,
        string direccion,
        string telefono)
    {
        ActualizarDatos(nombre, genero, edad, identificacion, direccion, telefono);
    }

    public int Id { get; private set; }

    public string Nombre { get; private set; } = string.Empty;

    public string? Genero { get; private set; }

    public int? Edad { get; private set; }

    public string Identificacion { get; private set; } = string.Empty;

    public string Direccion { get; private set; } = string.Empty;

    public string Telefono { get; private set; } = string.Empty;

    public void ActualizarDatos(
        string nombre,
        string? genero,
        int? edad,
        string identificacion,
        string direccion,
        string telefono)
    {
        Nombre = ValidarTexto(nombre, nameof(nombre), 120);
        Genero = ValidarTextoOpcional(genero, nameof(genero), 30);
        Edad = ValidarEdad(edad);
        Identificacion = ValidarTexto(identificacion, nameof(identificacion), 30);
        Direccion = ValidarTexto(direccion, nameof(direccion), 200);
        Telefono = ValidarTexto(telefono, nameof(telefono), 30);
    }

    private static string ValidarTexto(string valor, string parametro, int longitudMaxima)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(valor, parametro);
        var texto = valor.Trim();
        if (texto.Length > longitudMaxima)
        {
            throw new ArgumentOutOfRangeException(parametro, $"No puede superar {longitudMaxima} caracteres.");
        }

        return texto;
    }

    private static string? ValidarTextoOpcional(string? valor, string parametro, int longitudMaxima)
    {
        if (valor is null)
        {
            return null;
        }

        return ValidarTexto(valor, parametro, longitudMaxima);
    }

    private static int? ValidarEdad(int? edad)
    {
        if (edad is < 0 or > short.MaxValue)
        {
            throw new ArgumentOutOfRangeException(nameof(edad), "La edad debe estar entre 0 y 32767.");
        }

        return edad;
    }
}
