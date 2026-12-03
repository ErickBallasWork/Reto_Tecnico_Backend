using Clientes.Application.DTOs;
using Clientes.Application.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Clientes.Api.Endpoints;

public static class ClienteEndpoints
{
    public static IEndpointRouteBuilder MapClientesEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/clientes")
            .WithTags("Clientes");

        group.MapGet(
                "/",
                async Task<Ok<IReadOnlyList<ClienteResponse>>> (
                    IClienteService service,
                    CancellationToken cancellationToken) =>
                    TypedResults.Ok(await service.ObtenerClientesAsync(cancellationToken)))
            .WithName("ObtenerClientes")
            .WithSummary("Obtiene todos los clientes")
            .ProducesProblem(StatusCodes.Status500InternalServerError);

        group.MapGet(
                "/{id:int}",
                async Task<Results<Ok<ClienteResponse>, NotFound<ProblemDetails>>> (
                    int id,
                    IClienteService service,
                    HttpContext httpContext,
                    CancellationToken cancellationToken) =>
                {
                    var cliente = await service.ObtenerClientePorIdAsync(id, cancellationToken);
                    return cliente is null
                        ? TypedResults.NotFound(CrearNoEncontrado(id, httpContext.Request.Path))
                        : TypedResults.Ok(cliente);
                })
            .WithName("ObtenerClientePorId")
            .WithSummary("Obtiene un cliente por su id")
            .ProducesProblem(StatusCodes.Status400BadRequest);

        group.MapPost(
                "/",
                async Task<Created<ClienteResponse>> (
                    CrearClienteRequest request,
                    IClienteService service,
                    CancellationToken cancellationToken) =>
                {
                    var cliente = await service.CrearClienteAsync(request, cancellationToken);
                    return TypedResults.Created($"/api/clientes/{cliente.Id}", cliente);
                })
            .WithName("CrearCliente")
            .WithSummary("Crea un cliente")
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapPut(
                "/{id:int}",
                async Task<Ok<ClienteResponse>> (
                    int id,
                    ActualizarClienteRequest request,
                    IClienteService service,
                    CancellationToken cancellationToken) =>
                    TypedResults.Ok(await service.ActualizarClienteAsync(id, request, cancellationToken)))
            .WithName("ActualizarCliente")
            .WithSummary("Actualiza todos los datos de un cliente")
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapPatch(
                "/{id:int}",
                async Task<Ok<ClienteResponse>> (
                    int id,
                    ActualizarParcialClienteRequest request,
                    IClienteService service,
                    CancellationToken cancellationToken) =>
                    TypedResults.Ok(await service.ActualizarParcialClienteAsync(id, request, cancellationToken)))
            .WithName("ActualizarParcialCliente")
            .WithSummary("Actualiza parcialmente un cliente")
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapDelete(
                "/{id:int}",
                async Task<NoContent> (
                    int id,
                    IClienteService service,
                    CancellationToken cancellationToken) =>
                {
                    await service.EliminarClienteAsync(id, cancellationToken);
                    return TypedResults.NoContent();
                })
            .WithName("EliminarCliente")
            .WithSummary("Elimina un cliente")
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);

        return endpoints;
    }

    private static ProblemDetails CrearNoEncontrado(int id, string? instance) =>
        new()
        {
            Status = StatusCodes.Status404NotFound,
            Title = "Cliente no encontrado",
            Detail = $"No se encontró el cliente con id {id}.",
            Instance = instance
        };
}
