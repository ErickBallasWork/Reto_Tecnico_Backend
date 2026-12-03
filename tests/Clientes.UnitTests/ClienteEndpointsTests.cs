using System.Net;
using System.Net.Http.Json;
using Clientes.Application.DTOs;
using Clientes.Application.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace Clientes.UnitTests;

public sealed class ClienteEndpointsTests
{
    [Fact]
    public async Task MinimalApiEndpoints_DelegateCrudOperationsToService()
    {
        var service = new FakeClienteService();
        using var factory = new ClienteApiFactory(service);
        using var client = factory.CreateClient();

        var listResponse = await client.GetAsync("/api/clientes/");
        Assert.Equal(HttpStatusCode.OK, listResponse.StatusCode);
        Assert.Equal("listar", service.UltimaOperacion);

        var getResponse = await client.GetAsync("/api/clientes/1");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        Assert.Equal("obtener", service.UltimaOperacion);

        var createResponse = await client.PostAsJsonAsync(
            "/api/clientes/",
            new CrearClienteRequest("Ana Perez", null, 30, "ID-1", "Calle 1", "0990000000", "clave"));
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        Assert.Equal("/api/clientes/1", createResponse.Headers.Location?.OriginalString);
        Assert.Equal("crear", service.UltimaOperacion);

        var updateResponse = await client.PutAsJsonAsync(
            "/api/clientes/1",
            new ActualizarClienteRequest("Ana Perez", null, 31, "ID-1", "Calle 2", "0990000000", "clave", true));
        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);
        Assert.Equal("actualizar", service.UltimaOperacion);

        var patchResponse = await client.PatchAsJsonAsync(
            "/api/clientes/1",
            new ActualizarParcialClienteRequest(null, null, null, null, null, null, null, false));
        Assert.Equal(HttpStatusCode.OK, patchResponse.StatusCode);
        Assert.Equal("actualizar-parcial", service.UltimaOperacion);

        var deleteResponse = await client.DeleteAsync("/api/clientes/1");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
        Assert.Equal("eliminar", service.UltimaOperacion);
    }

    [Fact]
    public async Task GetClient_ReturnsNotFoundWhenServiceHasNoResult()
    {
        var service = new FakeClienteService { DevolverCliente = false };
        using var factory = new ClienteApiFactory(service);
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/clientes/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private sealed class ClienteApiFactory(IClienteService service) : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureAppConfiguration((_, configuration) =>
                configuration.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:Clientes"] = "Host=localhost;Database=clientes_tests;Username=test;Password=test"
                }));

            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IHostedService>();
                services.RemoveAll<IClienteService>();
                services.AddSingleton<IClienteService>(service);
            });
        }
    }

    private sealed class FakeClienteService : IClienteService
    {
        private static readonly ClienteResponse Cliente = new(
            1, 1, "Ana Perez", null, 30, "ID-1", "Calle 1", "0990000000", true);

        public string? UltimaOperacion { get; private set; }

        public bool DevolverCliente { get; init; } = true;

        public Task<IReadOnlyList<ClienteResponse>> ObtenerClientesAsync(CancellationToken cancellationToken)
        {
            UltimaOperacion = "listar";
            return Task.FromResult<IReadOnlyList<ClienteResponse>>([Cliente]);
        }

        public Task<ClienteResponse?> ObtenerClientePorIdAsync(int id, CancellationToken cancellationToken)
        {
            UltimaOperacion = "obtener";
            return Task.FromResult<ClienteResponse?>(DevolverCliente ? Cliente : null);
        }

        public Task<ClienteResponse> CrearClienteAsync(
            CrearClienteRequest request,
            CancellationToken cancellationToken)
        {
            UltimaOperacion = "crear";
            return Task.FromResult(Cliente);
        }

        public Task<ClienteResponse> ActualizarClienteAsync(
            int id,
            ActualizarClienteRequest request,
            CancellationToken cancellationToken)
        {
            UltimaOperacion = "actualizar";
            return Task.FromResult(Cliente);
        }

        public Task<ClienteResponse> ActualizarParcialClienteAsync(
            int id,
            ActualizarParcialClienteRequest request,
            CancellationToken cancellationToken)
        {
            UltimaOperacion = "actualizar-parcial";
            return Task.FromResult(Cliente);
        }

        public Task EliminarClienteAsync(int id, CancellationToken cancellationToken)
        {
            UltimaOperacion = "eliminar";
            return Task.CompletedTask;
        }
    }
}
