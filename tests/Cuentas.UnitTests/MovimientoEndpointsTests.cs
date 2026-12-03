using System.Net;
using System.Net.Http.Json;
using Cuentas.Application.DTOs;
using Cuentas.Application.Services;
using Cuentas.Domain.Exceptions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace Cuentas.UnitTests;

public sealed class MovimientoEndpointsTests
{
    [Fact]
    public async Task PostDeposit_ReturnsCreatedAndForwardsAmount()
    {
        var service = new FakeMovimientoService();
        using var factory = new CuentasApiFactory(service);
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/movimientos", CrearRequest(600));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(600, service.UltimoRequest?.Valor);
        Assert.Equal("/api/movimientos/1", response.Headers.Location?.OriginalString);
    }

    [Fact]
    public async Task PostWithdrawalWithInsufficientBalance_ReturnsExactProblemDetail()
    {
        using var factory = new CuentasApiFactory(new FakeMovimientoService());
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/movimientos", CrearRequest(-1000));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemResponse>();
        Assert.Equal("Saldo no disponible", problem?.Detail);
    }

    private static CrearMovimientoRequest CrearRequest(decimal valor) =>
        new()
        {
            CuentaId = 1,
            TipoMovimiento = valor > 0 ? "Deposito" : "Retiro",
            Valor = valor,
            Fecha = DateTimeOffset.UtcNow
        };

    private sealed class CuentasApiFactory(IMovimientoService service) : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureAppConfiguration((_, configuration) =>
                configuration.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:Cuentas"] = "Host=localhost;Database=cuentas_tests;Username=test;Password=test"
                }));

            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IHostedService>();
                services.RemoveAll<IMovimientoService>();
                services.AddSingleton<IMovimientoService>(service);
            });
        }
    }

    private sealed class FakeMovimientoService : IMovimientoService
    {
        public CrearMovimientoRequest? UltimoRequest { get; private set; }

        public Task<IReadOnlyList<MovimientoResponse>> ObtenerTodosAsync(CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<MovimientoResponse>>([]);

        public Task<MovimientoResponse> ObtenerPorIdAsync(long id, CancellationToken cancellationToken) =>
            Task.FromResult(Mapear(CrearRequest(10)));

        public Task<MovimientoResponse> CrearAsync(
            CrearMovimientoRequest request,
            CancellationToken cancellationToken)
        {
            UltimoRequest = request;
            if (request.Valor < 0)
            {
                throw new SaldoNoDisponibleException("Saldo no disponible");
            }

            return Task.FromResult(Mapear(request));
        }

        public Task<MovimientoResponse> ActualizarAsync(
            long id,
            ActualizarMovimientoRequest request,
            CancellationToken cancellationToken) =>
            Task.FromResult(new MovimientoResponse(id, request.Fecha, request.TipoMovimiento, request.Valor, 110, 1));

        public Task<MovimientoResponse> ActualizarParcialAsync(
            long id,
            ActualizarParcialMovimientoRequest request,
            CancellationToken cancellationToken) =>
            Task.FromResult(new MovimientoResponse(id, request.Fecha ?? DateTimeOffset.UtcNow,
                request.TipoMovimiento ?? "Deposito", request.Valor ?? 10, 110, 1));

        public Task EliminarAsync(long id, CancellationToken cancellationToken) => Task.CompletedTask;

        private static MovimientoResponse Mapear(CrearMovimientoRequest request) =>
            new(1, request.Fecha, request.TipoMovimiento, request.Valor, 700, request.CuentaId);

        private static CrearMovimientoRequest CrearRequest(decimal valor) =>
            new()
            {
                CuentaId = 1,
                TipoMovimiento = "Deposito",
                Valor = valor,
                Fecha = DateTimeOffset.UtcNow
            };
    }

    private sealed record ProblemResponse(string? Detail);
}
