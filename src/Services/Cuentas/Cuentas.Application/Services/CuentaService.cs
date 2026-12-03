using Cuentas.Application.DTOs;
using Cuentas.Domain.Entities;
using Cuentas.Domain.Exceptions;
using Cuentas.Domain.Repositories;
using FluentValidation;

namespace Cuentas.Application.Services;

public sealed class CuentaService(
    ICuentaRepository cuentaRepository,
    IClienteReplicaRepository clienteReplicaRepository,
    IValidator<CrearCuentaRequest> crearValidator,
    IValidator<ActualizarCuentaRequest> actualizarValidator,
    IValidator<ActualizarParcialCuentaRequest> actualizarParcialValidator) : ICuentaService
{
    public async Task<IReadOnlyList<CuentaResponse>> ObtenerTodasAsync(CancellationToken cancellationToken) =>
        (await cuentaRepository.ObtenerTodasAsync(cancellationToken)).Select(Mapear).ToArray();

    public async Task<CuentaResponse> ObtenerPorIdAsync(int id, CancellationToken cancellationToken)
    {
        var cuenta = await ObtenerCuentaAsync(id, cancellationToken);
        return Mapear(cuenta);
    }

    public async Task<CuentaResponse> CrearAsync(
        CrearCuentaRequest request,
        CancellationToken cancellationToken)
    {
        await crearValidator.ValidateAndThrowAsync(request, cancellationToken);
        await ValidarClienteActivoAsync(request.ClienteId, cancellationToken);

        var cuenta = new Cuenta(
            request.NumeroCuenta,
            request.TipoCuenta,
            request.SaldoInicial,
            request.ClienteId,
            request.Estado);
        return Mapear(await cuentaRepository.AgregarAsync(cuenta, cancellationToken));
    }

    public async Task<CuentaResponse> ActualizarAsync(
        int id,
        ActualizarCuentaRequest request,
        CancellationToken cancellationToken)
    {
        await actualizarValidator.ValidateAndThrowAsync(request, cancellationToken);
        var cuenta = await ObtenerCuentaAsync(id, cancellationToken);
        await ValidarClienteActivoAsync(request.ClienteId, cancellationToken);
        cuenta.ActualizarDatos(request.NumeroCuenta, request.TipoCuenta, request.ClienteId);
        cuenta.CambiarEstado(request.Estado);
        return Mapear(await cuentaRepository.ActualizarAsync(cuenta, cancellationToken));
    }

    public async Task<CuentaResponse> ActualizarParcialAsync(
        int id,
        ActualizarParcialCuentaRequest request,
        CancellationToken cancellationToken)
    {
        await actualizarParcialValidator.ValidateAndThrowAsync(request, cancellationToken);
        var cuenta = await ObtenerCuentaAsync(id, cancellationToken);
        var clienteId = request.ClienteId ?? cuenta.ClienteId;
        if (request.ClienteId.HasValue)
        {
            await ValidarClienteActivoAsync(clienteId, cancellationToken);
        }

        cuenta.ActualizarDatos(
            request.NumeroCuenta ?? cuenta.NumeroCuenta,
            request.TipoCuenta ?? cuenta.TipoCuenta,
            clienteId);
        if (request.Estado.HasValue)
        {
            cuenta.CambiarEstado(request.Estado.Value);
        }

        return Mapear(await cuentaRepository.ActualizarAsync(cuenta, cancellationToken));
    }

    public async Task EliminarAsync(int id, CancellationToken cancellationToken)
    {
        var cuenta = await ObtenerCuentaAsync(id, cancellationToken);
        await cuentaRepository.EliminarAsync(cuenta, cancellationToken);
    }

    private async Task<Cuenta> ObtenerCuentaAsync(int id, CancellationToken cancellationToken) =>
        await cuentaRepository.ObtenerPorIdAsync(id, cancellationToken)
        ?? throw new EntidadNoEncontradaException($"No se encontró la cuenta con id {id}.");

    private async Task ValidarClienteActivoAsync(int clienteId, CancellationToken cancellationToken)
    {
        var cliente = await clienteReplicaRepository.ObtenerPorIdAsync(clienteId, cancellationToken)
            ?? throw new EntidadNoEncontradaException($"No se encontró el cliente con id {clienteId}.");
        if (!cliente.Estado)
        {
            throw new ClienteInactivoException($"El cliente con id {clienteId} está inactivo.");
        }
    }

    private static CuentaResponse Mapear(Cuenta cuenta) =>
        new(
            cuenta.Id,
            cuenta.NumeroCuenta,
            cuenta.TipoCuenta,
            cuenta.SaldoInicial,
            cuenta.SaldoActual,
            cuenta.Estado,
            cuenta.ClienteId);
}
