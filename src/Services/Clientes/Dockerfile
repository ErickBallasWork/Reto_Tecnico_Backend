FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["Directory.Build.props", "./"]
COPY ["src/Services/Clientes/Clientes.Domain/Clientes.Domain.csproj", "src/Services/Clientes/Clientes.Domain/"]
COPY ["src/Services/Clientes/Clientes.Application/Clientes.Application.csproj", "src/Services/Clientes/Clientes.Application/"]
COPY ["src/Services/Clientes/Clientes.Infrastructure/Clientes.Infrastructure.csproj", "src/Services/Clientes/Clientes.Infrastructure/"]
COPY ["src/Services/Clientes/Clientes.Api/Clientes.Api.csproj", "src/Services/Clientes/Clientes.Api/"]
COPY ["src/BuildingBlocks/Contracts/Contracts.csproj", "src/BuildingBlocks/Contracts/"]
RUN dotnet restore "src/Services/Clientes/Clientes.Api/Clientes.Api.csproj"

COPY . .
RUN dotnet publish "src/Services/Clientes/Clientes.Api/Clientes.Api.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_HTTP_PORTS=8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Clientes.Api.dll"]
