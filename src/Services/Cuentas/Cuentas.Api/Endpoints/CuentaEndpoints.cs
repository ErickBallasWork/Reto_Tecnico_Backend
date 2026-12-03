using Cuentas.Application.DTOs;
using Cuentas.Application.Services;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Cuentas.Api.Endpoints;

public static class CuentaEndpoints
{
    public static WebApplication MapCuentaEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/cuentas").WithTags("Cuentas");

        group.MapGet("", async Task<Ok<IReadOnlyList<CuentaResponse>>> (
                ICuentaService service,
                CancellationToken cancellationToken) =>
            TypedResults.Ok(await service.ObtenerTodasAsync(cancellationToken)))
            .WithName("ObtenerCuentas")
            .WithSummary("Obtiene todas las cuentas")
            .ProducesProblem(StatusCodes.Status500InternalServerError);

        group.MapGet("/{id:int}", async Task<Ok<CuentaResponse>> (
                int id,
                ICuentaService service,
                CancellationToken cancellationToken) =>
            TypedResults.Ok(await service.ObtenerPorIdAsync(id, cancellationToken)))
            .WithName("ObtenerCuentaPorId")
            .WithSummary("Obtiene una cuenta por su identificador")
            .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPost("", async Task<Created<CuentaResponse>> (
                CrearCuentaRequest request,
                ICuentaService service,
                CancellationToken cancellationToken) =>
        {
            var cuenta = await service.CrearAsync(request, cancellationToken);
            return TypedResults.Created($"/api/cuentas/{cuenta.Id}", cuenta);
        })
            .WithName("CrearCuenta")
            .WithSummary("Crea una cuenta bancaria")
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapPut("/{id:int}", async Task<Ok<CuentaResponse>> (
                int id,
                ActualizarCuentaRequest request,
                ICuentaService service,
                CancellationToken cancellationToken) =>
            TypedResults.Ok(await service.ActualizarAsync(id, request, cancellationToken)))
            .WithName("ActualizarCuenta")
            .WithSummary("Reemplaza los datos editables de una cuenta")
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapPatch("/{id:int}", async Task<Ok<CuentaResponse>> (
                int id,
                ActualizarParcialCuentaRequest request,
                ICuentaService service,
                CancellationToken cancellationToken) =>
            TypedResults.Ok(await service.ActualizarParcialAsync(id, request, cancellationToken)))
            .WithName("ActualizarParcialCuenta")
            .WithSummary("Actualiza parcialmente una cuenta")
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapDelete("/{id:int}", async Task<NoContent> (
                int id,
                ICuentaService service,
                CancellationToken cancellationToken) =>
        {
            await service.EliminarAsync(id, cancellationToken);
            return TypedResults.NoContent();
        })
            .WithName("EliminarCuenta")
            .WithSummary("Elimina una cuenta")
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        return app;
    }
}
