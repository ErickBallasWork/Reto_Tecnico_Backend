using Clientes.Application.DTOs;
using Clientes.Application.Messaging;
using Clientes.Application.Validators;
using Clientes.Domain.Entities;
using Clientes.Domain.Exceptions;
using Clientes.Domain.Repositories;
using Contracts;
using FluentValidation;

namespace Clientes.Application.Services;

public sealed class ClienteService(
    IClienteRepository repository,
    IIntegrationEventPublisher eventPublisher,
    IValidator<CrearClienteRequest> crearValidator,
    IValidator<ActualizarClienteRequest> actualizarValidator,
    IValidator<ActualizarParcialClienteRequest> actualizarParcialValidator) : IClienteService
{
    public async Task<IReadOnlyList<ClienteResponse>> ObtenerClientesAsync(CancellationToken cancellationToken)
    {
        var clientes = await repository.ObtenerTodosAsync(cancellationToken);
        return clientes.Select(Mapear).ToArray();
    }

    public async Task<ClienteResponse?> ObtenerClientePorIdAsync(int id, CancellationToken cancellationToken)
    {
        ValidarId(id);
        var cliente = await repository.ObtenerPorIdAsync(id, cancellationToken);
        return cliente is null ? null : Mapear(cliente);
    }

    public async Task<ClienteResponse> CrearClienteAsync(
        CrearClienteRequest request,
        CancellationToken cancellationToken)
    {
        await crearValidator.ValidateAndThrowAsync(request, cancellationToken);
        var cliente = new Cliente(
            request.Nombre,
            request.Genero,
            request.Edad,
            request.Identificacion,
            request.Direccion,
            request.Telefono,
            request.Contrasena,
            request.Estado);

        var clienteCreado = await repository.AgregarAsync(cliente, cancellationToken);
        await eventPublisher.PublicarAsync(
            new ClienteCreadoEvent(
                Guid.NewGuid(),
                DateTimeOffset.UtcNow,
                clienteCreado.ClienteId,
                clienteCreado.Nombre,
                clienteCreado.Estado),
            ClienteEventRoutingKeys.Creado,
            cancellationToken);

        return Mapear(clienteCreado);
    }

    public async Task<ClienteResponse> ActualizarClienteAsync(
        int id,
        ActualizarClienteRequest request,
        CancellationToken cancellationToken)
    {
        ValidarId(id);
        await actualizarValidator.ValidateAndThrowAsync(request, cancellationToken);
        var cliente = await ObtenerRequeridoAsync(id, cancellationToken);

        cliente.ActualizarDatos(
            request.Nombre,
            request.Genero,
            request.Edad,
            request.Identificacion,
            request.Direccion,
            request.Telefono);
        cliente.CambiarContrasena(request.Contrasena);
        cliente.CambiarEstado(request.Estado);

        var clienteActualizado = await repository.ActualizarAsync(cliente, cancellationToken);
        await PublicarActualizacionAsync(clienteActualizado, cancellationToken);
        return Mapear(clienteActualizado);
    }

    public async Task<ClienteResponse> ActualizarParcialClienteAsync(
        int id,
        ActualizarParcialClienteRequest request,
        CancellationToken cancellationToken)
    {
        ValidarId(id);
        await actualizarParcialValidator.ValidateAndThrowAsync(request, cancellationToken);
        var cliente = await ObtenerRequeridoAsync(id, cancellationToken);

        if (request.Nombre is not null ||
            request.Genero is not null ||
            request.Edad.HasValue ||
            request.Identificacion is not null ||
            request.Direccion is not null ||
            request.Telefono is not null)
        {
            cliente.ActualizarDatos(
                request.Nombre ?? cliente.Nombre,
                request.Genero ?? cliente.Genero,
                request.Edad ?? cliente.Edad,
                request.Identificacion ?? cliente.Identificacion,
                request.Direccion ?? cliente.Direccion,
                request.Telefono ?? cliente.Telefono);
        }

        if (request.Contrasena is not null)
        {
            cliente.CambiarContrasena(request.Contrasena);
        }

        if (request.Estado.HasValue)
        {
            cliente.CambiarEstado(request.Estado.Value);
        }

        var clienteActualizado = await repository.ActualizarAsync(cliente, cancellationToken);
        await PublicarActualizacionAsync(clienteActualizado, cancellationToken);
        return Mapear(clienteActualizado);
    }

    public async Task EliminarClienteAsync(int id, CancellationToken cancellationToken)
    {
        ValidarId(id);
        var cliente = await ObtenerRequeridoAsync(id, cancellationToken);
        await repository.EliminarAsync(cliente, cancellationToken);
        await eventPublisher.PublicarAsync(
            new ClienteEliminadoEvent(
                Guid.NewGuid(),
                DateTimeOffset.UtcNow,
                cliente.ClienteId,
                cliente.Nombre,
                false),
            ClienteEventRoutingKeys.Eliminado,
            cancellationToken);
    }

    private Task PublicarActualizacionAsync(Cliente cliente, CancellationToken cancellationToken) =>
        eventPublisher.PublicarAsync(
            new ClienteActualizadoEvent(
                Guid.NewGuid(),
                DateTimeOffset.UtcNow,
                cliente.ClienteId,
                cliente.Nombre,
                cliente.Estado),
            ClienteEventRoutingKeys.Actualizado,
            cancellationToken);

    private async Task<Cliente> ObtenerRequeridoAsync(int id, CancellationToken cancellationToken)
    {
        return await repository.ObtenerPorIdAsync(id, cancellationToken)
            ?? throw new EntidadNoEncontradaException($"No se encontró el cliente con id {id}.");
    }

    private static void ValidarId(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id), "El id debe ser mayor que cero.");
        }
    }

    private static ClienteResponse Mapear(Cliente cliente) =>
        new(
            cliente.Id,
            cliente.ClienteId,
            cliente.Nombre,
            cliente.Genero,
            cliente.Edad,
            cliente.Identificacion,
            cliente.Direccion,
            cliente.Telefono,
            cliente.Estado);
}
