namespace Clientes.Application.DTOs;

/// <summary>Datos necesarios para crear un cliente.</summary>
public sealed record CrearClienteRequest(
    string Nombre,
    string? Genero,
    int? Edad,
    string Identificacion,
    string Direccion,
    string Telefono,
    string Contrasena,
    bool Estado = true);
