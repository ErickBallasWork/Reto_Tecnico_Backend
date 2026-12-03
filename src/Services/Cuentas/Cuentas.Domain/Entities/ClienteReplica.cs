namespace Cuentas.Domain.Entities;

public sealed class ClienteReplica
{
    private ClienteReplica()
    {
    }

    public ClienteReplica(int clienteId, string nombre, bool estado)
    {
        if (clienteId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(clienteId), "El id debe ser mayor que cero.");
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(nombre);
        ClienteId = clienteId;
        Nombre = nombre.Trim();
        Estado = estado;
    }

    public int ClienteId { get; private set; }

    public string Nombre { get; private set; } = string.Empty;

    public bool Estado { get; private set; }

    public void Sincronizar(string nombre, bool estado)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nombre);
        Nombre = nombre.Trim();
        Estado = estado;
    }
}
