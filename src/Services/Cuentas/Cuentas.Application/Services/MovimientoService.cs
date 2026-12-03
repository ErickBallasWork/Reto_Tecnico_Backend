using Cuentas.Application.DTOs;
using Cuentas.Domain.Entities;
using Cuentas.Domain.Repositories;
using FluentValidation;

namespace Cuentas.Application.Services;

public sealed class MovimientoService(
    IMovimientoRepository movimientoRepository,
    IValidator<CrearMovimientoRequest> crearValidator,
    IValidator<ActualizarMovimientoRequest> actualizarValidator,
    IValidator<ActualizarParcialMovimientoRequest> actualizarParcialValidator) : IMovimientoService
{
    public async Task<IReadOnlyList<MovimientoResponse>> ObtenerTodosAsync(CancellationToken cancellationToken) =>
        (await movimientoRepository.ObtenerTodosAsync(cancellationToken)).Select(Mapear).ToArray();

    public async Task<MovimientoResponse> ObtenerPorIdAsync(long id, CancellationToken cancellationToken)
    {
        var movimiento = await movimientoRepository.ObtenerPorIdAsync(id, cancellationToken)
            ?? throw new Cuentas.Domain.Exceptions.EntidadNoEncontradaException(
                $"No se encontró el movimiento con id {id}.");
        return Mapear(movimiento);
    }

    public async Task<MovimientoResponse> CrearAsync(
        CrearMovimientoRequest request,
        CancellationToken cancellationToken)
    {
        await crearValidator.ValidateAndThrowAsync(request, cancellationToken);
        var movimiento = await movimientoRepository.RegistrarAsync(
            request.CuentaId,
            request.Valor,
            request.TipoMovimiento,
            request.Fecha.UtcDateTime,
            cancellationToken);
        return Mapear(movimiento);
    }

    public async Task<MovimientoResponse> ActualizarAsync(
        long id,
        ActualizarMovimientoRequest request,
        CancellationToken cancellationToken)
    {
        await actualizarValidator.ValidateAndThrowAsync(request, cancellationToken);
        var movimiento = await movimientoRepository.ActualizarUltimoAsync(
            id,
            request.Valor,
            request.TipoMovimiento,
            request.Fecha,
            cancellationToken);
        return Mapear(movimiento);
    }

    public async Task<MovimientoResponse> ActualizarParcialAsync(
        long id,
        ActualizarParcialMovimientoRequest request,
        CancellationToken cancellationToken)
    {
        await actualizarParcialValidator.ValidateAndThrowAsync(request, cancellationToken);
        var movimiento = await movimientoRepository.ActualizarUltimoAsync(
            id,
            request.Valor,
            request.TipoMovimiento,
            request.Fecha,
            cancellationToken);
        return Mapear(movimiento);
    }

    public Task EliminarAsync(long id, CancellationToken cancellationToken) =>
        movimientoRepository.EliminarUltimoAsync(id, cancellationToken);

    private static MovimientoResponse Mapear(Movimiento movimiento) =>
        new(
            movimiento.Id,
            new DateTimeOffset(DateTime.SpecifyKind(movimiento.Fecha, DateTimeKind.Utc)),
            movimiento.TipoMovimiento,
            movimiento.Valor,
            movimiento.Saldo,
            movimiento.CuentaId);
}
