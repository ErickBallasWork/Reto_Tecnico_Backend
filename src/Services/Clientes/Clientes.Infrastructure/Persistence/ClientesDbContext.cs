using Clientes.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Clientes.Infrastructure.Persistence;

public sealed class ClientesDbContext(DbContextOptions<ClientesDbContext> options) : DbContext(options)
{
    public DbSet<Persona> Personas => Set<Persona>();

    public DbSet<Cliente> Clientes => Set<Cliente>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Persona>(entity =>
        {
            entity.ToTable("personas");
            entity.HasKey(persona => persona.Id);
            entity.Property(persona => persona.Id)
                .HasColumnName("persona_id")
                .UseIdentityByDefaultColumn();
            entity.Property(persona => persona.Nombre).HasColumnName("nombre").HasMaxLength(120).IsRequired();
            entity.Property(persona => persona.Genero).HasColumnName("genero").HasMaxLength(30);
            entity.Property(persona => persona.Edad).HasColumnName("edad");
            entity.Property(persona => persona.Identificacion).HasColumnName("identificacion").HasMaxLength(30).IsRequired();
            entity.HasIndex(persona => persona.Identificacion)
                .IsUnique()
                .HasDatabaseName("uq_personas_identificacion");
            entity.Property(persona => persona.Direccion).HasColumnName("direccion").HasMaxLength(200).IsRequired();
            entity.Property(persona => persona.Telefono).HasColumnName("telefono").HasMaxLength(30).IsRequired();
        });

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.ToTable("clientes");
            entity.Property(cliente => cliente.ClienteId)
                .HasColumnName("cliente_id")
                .UseIdentityByDefaultColumn();
            entity.HasIndex(cliente => cliente.ClienteId)
                .IsUnique()
                .HasDatabaseName("uq_clientes_cliente_id");
            entity.Property(cliente => cliente.Contrasena).HasColumnName("contrasena").HasMaxLength(255).IsRequired();
            entity.Property(cliente => cliente.Estado).HasColumnName("estado").IsRequired();
        });
    }
}
