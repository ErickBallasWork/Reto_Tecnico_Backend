using Cuentas.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Cuentas.Infrastructure.Persistence;

public sealed class CuentasDbContext(DbContextOptions<CuentasDbContext> options) : DbContext(options)
{
    public DbSet<Cuenta> Cuentas => Set<Cuenta>();

    public DbSet<Movimiento> Movimientos => Set<Movimiento>();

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

        modelBuilder.Entity<Cuenta>(entity =>
        {
            entity.ToTable("cuentas");
            entity.HasKey(cuenta => cuenta.Id);
            var cuentaId = entity.Property(cuenta => cuenta.Id)
                .HasColumnName("cuenta_id")
                .ValueGeneratedOnAdd();
            if (Database.ProviderName == "Npgsql.EntityFrameworkCore.PostgreSQL")
            {
                cuentaId.UseIdentityByDefaultColumn();
            }

            entity.Property(cuenta => cuenta.NumeroCuenta).HasColumnName("numero_cuenta").HasMaxLength(30).IsRequired();
            entity.HasIndex(cuenta => cuenta.NumeroCuenta).IsUnique().HasDatabaseName("uq_cuentas_numero_cuenta");
            entity.Property(cuenta => cuenta.TipoCuenta).HasColumnName("tipo").HasMaxLength(30).IsRequired();
            entity.Property(cuenta => cuenta.SaldoInicial).HasColumnName("saldo_inicial").HasPrecision(18, 2).IsRequired();
            entity.Property(cuenta => cuenta.SaldoActual).HasColumnName("saldo_actual").HasPrecision(18, 2).IsRequired();
            entity.Property(cuenta => cuenta.Estado).HasColumnName("estado").IsRequired();
            entity.Property(cuenta => cuenta.ClienteId).HasColumnName("cliente_id").IsRequired();
            entity.HasOne<ClienteReplica>()
                .WithMany()
                .HasForeignKey(cuenta => cuenta.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Movimiento>(entity =>
        {
            entity.ToTable("movimientos");
            entity.HasKey(movimiento => movimiento.Id);
            var movimientoId = entity.Property(movimiento => movimiento.Id)
                .HasColumnName("movimiento_id")
                .ValueGeneratedOnAdd();
            if (Database.ProviderName == "Npgsql.EntityFrameworkCore.PostgreSQL")
            {
                movimientoId.UseIdentityByDefaultColumn();
            }

            var fecha = entity.Property(movimiento => movimiento.Fecha)
                .HasColumnName("fecha")
                .IsRequired();
            if (Database.ProviderName == "Npgsql.EntityFrameworkCore.PostgreSQL")
            {
                fecha.HasColumnType("timestamp with time zone");
            }
            entity.Property(movimiento => movimiento.TipoMovimiento)
                .HasColumnName("tipo_movimiento")
                .HasMaxLength(30)
                .IsRequired();
            entity.Property(movimiento => movimiento.Valor).HasColumnName("valor").HasPrecision(18, 2).IsRequired();
            entity.Property(movimiento => movimiento.Saldo).HasColumnName("saldo").HasPrecision(18, 2).IsRequired();
            entity.Property(movimiento => movimiento.CuentaId).HasColumnName("cuenta_id").IsRequired();
            entity.HasOne<Cuenta>()
                .WithMany()
                .HasForeignKey(movimiento => movimiento.CuentaId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(movimiento => new { movimiento.CuentaId, movimiento.Fecha });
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
