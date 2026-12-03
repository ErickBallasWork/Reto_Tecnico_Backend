using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Cuentas.Application.DTOs;
using Contracts;
using Cuentas.Infrastructure.Persistence;
using Cuentas.Infrastructure.Messaging;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace Cuentas.IntegrationTests;

public sealed class FlujoEstadoCuentaTests : IAsyncLifetime
{
    private SqliteConnection _connection = null!;
    private WebApplicationFactory<Program> _factory = null!;
    private HttpClient _client = null!;

    [Fact]
    public async Task FlujoCompleto_SincronizaClienteCreaCuentaDepositaRechazaSobregiroYConsultaReporte()
    {
        var crearCuenta = await _client.PostAsJsonAsync("/api/cuentas", new
        {
            numeroCuenta = "TEST-100",
            tipoCuenta = "Ahorro",
            saldoInicial = 100m,
            clienteId = 1,
            estado = true
        });

        Assert.Equal(HttpStatusCode.Created, crearCuenta.StatusCode);
        var cuenta = await crearCuenta.Content.ReadFromJsonAsync<CuentaResponse>();
        Assert.NotNull(cuenta);

        var fechaMovimiento = DateTimeOffset.UtcNow;
        var deposito = await _client.PostAsJsonAsync("/api/movimientos", new
        {
            cuentaId = cuenta.Id,
            tipoMovimiento = "Deposito",
            valor = 600m,
            fecha = fechaMovimiento
        });

        Assert.Equal(HttpStatusCode.Created, deposito.StatusCode);
        var depositoResponse = await deposito.Content.ReadFromJsonAsync<MovimientoResponse>();
        Assert.NotNull(depositoResponse);
        Assert.Equal(700m, depositoResponse.Saldo);

        var retiroNoDisponible = await _client.PostAsJsonAsync("/api/movimientos", new
        {
            cuentaId = cuenta.Id,
            tipoMovimiento = "Retiro",
            valor = -1000m,
            fecha = fechaMovimiento.AddMinutes(1)
        });

        Assert.Equal(HttpStatusCode.BadRequest, retiroNoDisponible.StatusCode);
        using var error = JsonDocument.Parse(await retiroNoDisponible.Content.ReadAsStringAsync());
        Assert.Equal(
            "Saldo no disponible",
            error.RootElement.GetProperty("detail").GetString());

        var fecha = Uri.EscapeDataString($"{fechaMovimiento:dd/MM/yyyy},{fechaMovimiento:dd/MM/yyyy}");
        var reporteResponse = await _client.GetAsync($"/api/reportes?fecha={fecha}&clienteId=1");

        Assert.Equal(HttpStatusCode.OK, reporteResponse.StatusCode);
        var reporte = await reporteResponse.Content.ReadFromJsonAsync<EstadoCuentaMovimientoResponse[]>();
        var movimientoReportado = Assert.Single(reporte!);
        Assert.Equal(fechaMovimiento.ToString("dd/MM/yyyy"), movimientoReportado.Fecha);
        Assert.Equal("Cliente de prueba", movimientoReportado.Cliente);
        Assert.Equal("TEST-100", movimientoReportado.NumeroCuenta);
        Assert.Equal("Ahorro", movimientoReportado.Tipo);
        Assert.Equal(100m, movimientoReportado.SaldoInicial);
        Assert.True(movimientoReportado.Estado);
        Assert.Equal("+600.00", movimientoReportado.Movimiento);
        Assert.Equal(700m, movimientoReportado.SaldoDisponible);
    }

    public async Task InitializeAsync()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        await _connection.OpenAsync();
        _factory = new CuentasApiFactory(_connection);
        _client = _factory.CreateClient();

        await using var scope = _factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<CuentasDbContext>();
        await dbContext.Database.EnsureCreatedAsync();
        var eventProcessor = scope.ServiceProvider.GetRequiredService<ClienteEventProcessor>();
        await eventProcessor.ProcesarAsync(
            new ClienteCreadoEvent(
                Guid.NewGuid(),
                DateTimeOffset.UtcNow,
                1,
                "Cliente de prueba",
                true),
            CancellationToken.None);
    }

    public async Task DisposeAsync()
    {
        _client.Dispose();
        await _factory.DisposeAsync();
        await _connection.DisposeAsync();
    }

    private sealed class CuentasApiFactory(SqliteConnection connection) : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IHostedService>();
                services.RemoveAll<CuentasDbContext>();
                services.RemoveAll<DbContextOptions<CuentasDbContext>>();
                services.RemoveAll<IDbContextOptionsConfiguration<CuentasDbContext>>();
                services.AddDbContext<CuentasDbContext>(options => options.UseSqlite(connection));
            });
        }
    }
}
