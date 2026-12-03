namespace Clientes.Application.DTOs;

/// <summary>Campos opcionales para actualizar parcialmente un cliente.</summary>
public sealed record ActualizarParcialClienteRequest(
    string? Nombre,
    string? Genero,
    int? Edad,
    string? Identificacion,
    string? Direccion,
    string? Telefono,
    string? Contrasena,
    bool? Estado);
