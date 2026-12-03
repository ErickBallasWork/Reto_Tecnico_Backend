using Contracts;
using Cuentas.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Cuentas.Infrastructure.Messaging;

public sealed class ClienteEventProcessor(
    CuentasDbContext dbContext,
    ILogger<ClienteEventProcessor> logger)
{
    public async Task ProcesarAsync(
        IClienteIntegrationEvent integrationEvent,
        CancellationToken cancellationToken)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        var nuevoEvento = await dbContext.Database.ExecuteSqlInterpolatedAsync(
            $"INSERT INTO eventos_procesados (event_id, occurred_on) VALUES ({integrationEvent.EventId}, {integrationEvent.OccurredOn}) ON CONFLICT (event_id) DO NOTHING",
            cancellationToken);
        if (nuevoEvento == 0)
        {
            await transaction.CommitAsync(cancellationToken);
            logger.LogInformation("Evento repetido {EventId}; ya fue procesado.", integrationEvent.EventId);
            return;
        }

        var estado = integrationEvent is ClienteEliminadoEvent ? false : integrationEvent.Estado;
        await dbContext.Database.ExecuteSqlInterpolatedAsync(
            $"INSERT INTO clientes_replica (cliente_id, nombre, estado) VALUES ({integrationEvent.ClienteId}, {integrationEvent.Nombre}, {estado}) ON CONFLICT (cliente_id) DO UPDATE SET nombre = EXCLUDED.nombre, estado = EXCLUDED.estado",
            cancellationToken);

        await transaction.CommitAsync(cancellationToken);
        logger.LogInformation(
            "Evento {EventId} sincronizó el cliente {ClienteId}.",
            integrationEvent.EventId,
            integrationEvent.ClienteId);
    }
}
