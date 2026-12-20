# ==============================================================================
# Stage 1: Build (SDK de .NET 10)
# ==============================================================================
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copiar metadatos de solución y archivos de proyecto primero para aprovechar la caché de Docker
COPY BootcampCLTNoviembre.slnx Directory.Build.props ./
COPY src/BootcampCLTNoviembre.Domain/BootcampCLTNoviembre.Domain.csproj src/BootcampCLTNoviembre.Domain/
COPY src/BootcampCLTNoviembre.Application/BootcampCLTNoviembre.Application.csproj src/BootcampCLTNoviembre.Application/
COPY src/BootcampCLTNoviembre.Infrastructure/BootcampCLTNoviembre.Infrastructure.csproj src/BootcampCLTNoviembre.Infrastructure/
COPY src/BootcampCLTNoviembre.Api/BootcampCLTNoviembre.Api.csproj src/BootcampCLTNoviembre.Api/

RUN dotnet restore src/BootcampCLTNoviembre.Api/BootcampCLTNoviembre.Api.csproj

# Copiar el código fuente y publicar en modo Release
COPY src/ src/
RUN dotnet publish src/BootcampCLTNoviembre.Api/BootcampCLTNoviembre.Api.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish \
    /p:UseAppHost=false

# ==============================================================================
# Stage 2: Runtime liviano (ASP.NET Core 10 Alpine, usuario no-root)
# ==============================================================================
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS final
WORKDIR /app

# Soporte de globalización/zonas horarias requerido por PostgreSQL (Npgsql)
RUN apk add --no-cache icu-libs tzdata

ENV DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false \
    ASPNETCORE_URLS=http://+:8080

COPY --from=build /app/publish .

EXPOSE 8080

# Ejecutar con el usuario no-root integrado en las imágenes oficiales de .NET
USER $APP_UID

ENTRYPOINT ["dotnet", "BootcampCLTNoviembre.Api.dll"]
