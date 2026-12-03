using Cuentas.Api.Endpoints;
using Cuentas.Api.Middleware;
using Cuentas.Application;
using Cuentas.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHealthChecks();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddCuentasApplication();
builder.Services.AddCuentasInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseExceptionHandler();
app.MapHealthChecks("/health");
app.MapCuentaEndpoints();
app.MapMovimientoEndpoints();
app.MapReporteEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.Run();

public partial class Program { }
