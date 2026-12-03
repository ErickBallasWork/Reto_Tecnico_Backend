namespace Clientes.Application.DTOs;

/// <summary>Datos completos para actualizar un cliente.</summary>
public sealed record ActualizarClienteRequest(
    string Nombre,
    string? Genero,
    int? Edad,
    string Identificacion,
    string Direccion,
    string Telefono,
    string Contrasena,
    bool Estado);
