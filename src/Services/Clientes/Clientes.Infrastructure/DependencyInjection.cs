using Clientes.Domain.Repositories;
using Clientes.Infrastructure.Persistence;
using Clientes.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Clientes.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddClientesInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Clientes");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("No se configuró ConnectionStrings:Clientes.");
        }

        services.AddDbContext<ClientesDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IClienteRepository, ClienteRepository>();
        return services;
    }
}
