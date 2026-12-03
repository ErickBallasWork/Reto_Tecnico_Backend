using Cuentas.Application.Queries;
using Cuentas.Application.Services;
using Cuentas.Application.Validators;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Cuentas.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddCuentasApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<CrearCuentaValidator>();
        services.AddScoped<ICuentaService, CuentaService>();
        services.AddScoped<IMovimientoService, MovimientoService>();
        services.AddScoped<GenerarEstadoCuentaQueryHandler>();
        return services;
    }
}
