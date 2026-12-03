namespace Clientes.Application.DTOs;

/// <summary>Representa un cliente expuesto por la API.</summary>
public sealed record ClienteResponse(
    int Id,
    int ClienteId,
    string Nombre,
    string? Genero,
    int? Edad,
    string Identificacion,
    string Direccion,
    string Telefono,
    bool Estado);
