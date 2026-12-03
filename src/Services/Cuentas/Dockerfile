FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["Directory.Build.props", "./"]
COPY ["src/Services/Cuentas/Cuentas.Domain/Cuentas.Domain.csproj", "src/Services/Cuentas/Cuentas.Domain/"]
COPY ["src/Services/Cuentas/Cuentas.Application/Cuentas.Application.csproj", "src/Services/Cuentas/Cuentas.Application/"]
COPY ["src/Services/Cuentas/Cuentas.Infrastructure/Cuentas.Infrastructure.csproj", "src/Services/Cuentas/Cuentas.Infrastructure/"]
COPY ["src/Services/Cuentas/Cuentas.Api/Cuentas.Api.csproj", "src/Services/Cuentas/Cuentas.Api/"]
COPY ["src/BuildingBlocks/Contracts/Contracts.csproj", "src/BuildingBlocks/Contracts/"]
RUN dotnet restore "src/Services/Cuentas/Cuentas.Api/Cuentas.Api.csproj"

COPY . .
RUN dotnet publish "src/Services/Cuentas/Cuentas.Api/Cuentas.Api.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_HTTP_PORTS=8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Cuentas.Api.dll"]
