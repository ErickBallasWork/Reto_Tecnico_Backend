using System.Text.Json;
using Cuentas.Domain.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Cuentas.Api.Middleware;

public sealed class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger,
    IOptions<Microsoft.AspNetCore.Http.Json.JsonOptions> jsonOptions) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, title, detail) = exception switch
        {
            SaldoNoDisponibleException => (
                StatusCodes.Status400BadRequest,
                "Saldo no disponible",
                "Saldo no disponible"),
            ValidationException validationException => (
                StatusCodes.Status400BadRequest,
                "Solicitud inválida",
                string.Join("; ", validationException.Errors.Select(error => error.ErrorMessage))),
            EntidadNoEncontradaException => (
                StatusCodes.Status404NotFound,
                "Entidad no encontrada",
                exception.Message),
            ConflictoEntidadException => (
                StatusCodes.Status409Conflict,
                "Conflicto",
                exception.Message),
            ClienteInactivoException or ArgumentException or InvalidOperationException => (
                StatusCodes.Status400BadRequest,
                "Solicitud inválida",
                exception.Message),
            _ => (0, string.Empty, string.Empty)
        };

        if (statusCode == 0)
        {
            return false;
        }

        logger.LogWarning(exception, "Solicitud rechazada con HTTP {StatusCode}.", statusCode);
        httpContext.Response.StatusCode = statusCode;
        httpContext.Response.ContentType = "application/problem+json";
        await JsonSerializer.SerializeAsync(httpContext.Response.Body, new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = httpContext.Request.Path
        }, jsonOptions.Value.SerializerOptions, cancellationToken);
        return true;
    }
}
