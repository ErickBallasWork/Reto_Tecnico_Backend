using Cuentas.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHealthChecks();
builder.Services.AddCuentasInfrastructure(builder.Configuration);

var app = builder.Build();

app.MapHealthChecks("/health");

app.Run();
