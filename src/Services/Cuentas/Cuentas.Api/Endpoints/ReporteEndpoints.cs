using Cuentas.Application.DTOs;
using Cuentas.Application.Queries;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Cuentas.Api.Endpoints;

public static class ReporteEndpoints
{
    public static WebApplication MapReporteEndpoints(this WebApplication app)
    {
        app.MapGet("/api/reportes", async Task<Ok<IReadOnlyList<EstadoCuentaMovimientoResponse>>> (
                string? fecha,
                int? clienteId,
                GenerarEstadoCuentaQueryHandler handler,
                CancellationToken cancellationToken) =>
            TypedResults.Ok(await handler.HandleAsync(
                new GenerarEstadoCuentaQuery(fecha, clienteId),
                cancellationToken)))
            .WithName("GenerarEstadoCuenta")
            .WithTags("Reportes")
            .WithSummary("Genera el estado de cuenta por rango de fechas y cliente opcional")
            .WithDescription(
                "El parámetro fecha usa fechaInicio,fechaFin; cada fecha acepta dd/MM/yyyy o yyyy-MM-dd.")
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);

        return app;
    }
}
