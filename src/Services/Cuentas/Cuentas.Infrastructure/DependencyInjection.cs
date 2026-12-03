using Cuentas.Infrastructure.Messaging;
using Cuentas.Infrastructure.Persistence;
using Cuentas.Infrastructure.Repositories;
using Cuentas.Application.Queries;
using Cuentas.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Cuentas.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddCuentasInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Cuentas");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("No se configuró ConnectionStrings:Cuentas.");
        }

        services.AddDbContext<CuentasDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<ICuentaRepository, CuentaRepository>();
        services.AddScoped<IClienteReplicaRepository, ClienteReplicaRepository>();
        services.AddScoped<IMovimientoRepository, MovimientoRepository>();
        services.AddScoped<IEstadoCuentaReadRepository, EstadoCuentaReadRepository>();
        services.AddScoped<ClienteEventProcessor>();
        services.Configure<RabbitMqOptions>(configuration.GetSection(RabbitMqOptions.SectionName));
        services.AddHostedService<ClienteEventConsumer>();
        return services;
    }
}
