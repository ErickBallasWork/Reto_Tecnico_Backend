namespace Cuentas.Infrastructure.Persistence;

internal sealed class EventoProcesado
{
    public Guid EventId { get; set; }

    public DateTimeOffset OccurredOn { get; set; }

    public DateTimeOffset ProcessedOn { get; set; }
}
