using Cuentas.Application.Queries;
using Cuentas.Domain.Exceptions;
using Xunit;

namespace Cuentas.UnitTests;

public sealed class GenerarEstadoCuentaQueryHandlerTests
{
    [Theory]
    [InlineData("01/02/2022,28/02/2022")]
    [InlineData("2022-02-01,2022-02-28")]
    public async Task HandleAsync_AcceptsSupportedDateFormatsAndMapsReport(string fecha)
    {
        var repository = new FakeEstadoCuentaReadRepository();
        var handler = new GenerarEstadoCuentaQueryHandler(repository);

        var result = await handler.HandleAsync(new GenerarEstadoCuentaQuery(fecha, null), CancellationToken.None);

        Assert.Equal(new DateTime(2022, 2, 1, 0, 0, 0, DateTimeKind.Utc), repository.DesdeUtc);
        Assert.Equal(new DateTime(2022, 3, 1, 0, 0, 0, DateTimeKind.Utc), repository.HastaUtcExclusivo);
        Assert.Single(result);
        Assert.Equal("15/02/2022", result[0].Fecha);
        Assert.Equal("+125.50", result[0].Movimiento);
        Assert.Equal("Jose Lema", result[0].Cliente);
    }

    [Fact]
    public async Task HandleAsync_RejectsInvalidDateRange()
    {
        var handler = new GenerarEstadoCuentaQueryHandler(new FakeEstadoCuentaReadRepository());

        var exception = await Assert.ThrowsAsync<ArgumentException>(() =>
            handler.HandleAsync(new GenerarEstadoCuentaQuery("31/02/2022,01/03/2022", null), CancellationToken.None));

        Assert.Contains("dd/MM/yyyy o yyyy-MM-dd", exception.Message);
    }

    [Fact]
    public async Task HandleAsync_ReturnsNotFoundWhenClientDoesNotExist()
    {
        var repository = new FakeEstadoCuentaReadRepository { ClienteExiste = false };
        var handler = new GenerarEstadoCuentaQueryHandler(repository);

        await Assert.ThrowsAsync<EntidadNoEncontradaException>(() =>
            handler.HandleAsync(new GenerarEstadoCuentaQuery("2022-02-01,2022-02-28", 99), CancellationToken.None));

        Assert.Equal(99, repository.ClienteConsultado);
    }

    private sealed class FakeEstadoCuentaReadRepository : IEstadoCuentaReadRepository
    {
        public bool ClienteExiste { get; init; } = true;

        public int? ClienteConsultado { get; private set; }

        public DateTime DesdeUtc { get; private set; }

        public DateTime HastaUtcExclusivo { get; private set; }

        public Task<bool> ClienteExisteAsync(int clienteId, CancellationToken cancellationToken)
        {
            ClienteConsultado = clienteId;
            return Task.FromResult(ClienteExiste);
        }

        public Task<IReadOnlyList<EstadoCuentaMovimientoData>> ObtenerMovimientosAsync(
            DateTime desdeUtc,
            DateTime hastaUtcExclusivo,
            int? clienteId,
            CancellationToken cancellationToken)
        {
            DesdeUtc = desdeUtc;
            HastaUtcExclusivo = hastaUtcExclusivo;
            IReadOnlyList<EstadoCuentaMovimientoData> data =
            [
                new(
                    new DateTime(2022, 2, 15, 12, 0, 0, DateTimeKind.Utc),
                    "Jose Lema",
                    "478758",
                    "Ahorro",
                    2000,
                    true,
                    125.50m,
                    2125.50m)
            ];
            return Task.FromResult(data);
        }
    }
}
