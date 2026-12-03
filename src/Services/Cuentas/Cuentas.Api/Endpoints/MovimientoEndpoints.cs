using Cuentas.Application.DTOs;
using Cuentas.Application.Services;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Cuentas.Api.Endpoints;

public static class MovimientoEndpoints
{
    public static WebApplication MapMovimientoEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/movimientos").WithTags("Movimientos");

        group.MapGet("", async Task<Ok<IReadOnlyList<MovimientoResponse>>> (
                IMovimientoService service,
                CancellationToken cancellationToken) =>
            TypedResults.Ok(await service.ObtenerTodosAsync(cancellationToken)))
            .WithName("ObtenerMovimientos")
            .WithSummary("Obtiene todos los movimientos")
            .ProducesProblem(StatusCodes.Status500InternalServerError);

        group.MapGet("/{id:long}", async Task<Ok<MovimientoResponse>> (
                long id,
                IMovimientoService service,
                CancellationToken cancellationToken) =>
            TypedResults.Ok(await service.ObtenerPorIdAsync(id, cancellationToken)))
            .WithName("ObtenerMovimientoPorId")
            .WithSummary("Obtiene un movimiento por su identificador")
            .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPost("", async Task<Created<MovimientoResponse>> (
                CrearMovimientoRequest request,
                IMovimientoService service,
                CancellationToken cancellationToken) =>
        {
            var movimiento = await service.CrearAsync(request, cancellationToken);
            return TypedResults.Created($"/api/movimientos/{movimiento.Id}", movimiento);
        })
            .WithName("CrearMovimiento")
            .WithSummary("Registra un depósito o retiro")
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPut("/{id:long}", async Task<Ok<MovimientoResponse>> (
                long id,
                ActualizarMovimientoRequest request,
                IMovimientoService service,
                CancellationToken cancellationToken) =>
            TypedResults.Ok(await service.ActualizarAsync(id, request, cancellationToken)))
            .WithName("ActualizarMovimiento")
            .WithSummary("Reemplaza un movimiento del final del historial")
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapPatch("/{id:long}", async Task<Ok<MovimientoResponse>> (
                long id,
                ActualizarParcialMovimientoRequest request,
                IMovimientoService service,
                CancellationToken cancellationToken) =>
            TypedResults.Ok(await service.ActualizarParcialAsync(id, request, cancellationToken)))
            .WithName("ActualizarParcialMovimiento")
            .WithSummary("Actualiza parcialmente un movimiento del final del historial")
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapDelete("/{id:long}", async Task<NoContent> (
                long id,
                IMovimientoService service,
                CancellationToken cancellationToken) =>
        {
            await service.EliminarAsync(id, cancellationToken);
            return TypedResults.NoContent();
        })
            .WithName("EliminarMovimiento")
            .WithSummary("Elimina un movimiento del final del historial")
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        return app;
    }
}
