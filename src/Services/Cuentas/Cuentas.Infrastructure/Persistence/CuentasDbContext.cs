using Cuentas.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Cuentas.Infrastructure.Persistence;

public sealed class CuentasDbContext(DbContextOptions<CuentasDbContext> options) : DbContext(options)
{
    public DbSet<ClienteReplica> ClientesReplica => Set<ClienteReplica>();

    internal DbSet<EventoProcesado> EventosProcesados => Set<EventoProcesado>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ClienteReplica>(entity =>
        {
            entity.ToTable("clientes_replica");
            entity.HasKey(cliente => cliente.ClienteId);
            entity.Property(cliente => cliente.ClienteId).HasColumnName("cliente_id").ValueGeneratedNever();
            entity.Property(cliente => cliente.Nombre).HasColumnName("nombre").HasMaxLength(120).IsRequired();
            entity.Property(cliente => cliente.Estado).HasColumnName("estado").IsRequired();
        });

        modelBuilder.Entity<EventoProcesado>(entity =>
        {
            entity.ToTable("eventos_procesados");
            entity.HasKey(evento => evento.EventId);
            entity.Property(evento => evento.EventId).HasColumnName("event_id");
            entity.Property(evento => evento.OccurredOn).HasColumnName("occurred_on").IsRequired();
            entity.Property(evento => evento.ProcessedOn)
                .HasColumnName("processed_on")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
        });
    }
}
