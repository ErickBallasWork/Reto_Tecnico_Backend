using Clientes.Application.Services;
using Clientes.Application.Validators;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Clientes.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddClientesApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<CrearClienteValidator>();
        services.AddScoped<IClienteService, ClienteService>();
        return services;
    }
}
