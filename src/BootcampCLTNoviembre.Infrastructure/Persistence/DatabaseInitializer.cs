using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace BootcampCLTNoviembre.Infrastructure.Persistence;

public static class DatabaseInitializer
{
    private const int MaxRetries = 10;

    public static async Task InitializeDatabaseAsync(
        this IServiceProvider services,
        IConfiguration configuration,
        CancellationToken cancellationToken = default)
    {
        var autoMigrate = bool.TryParse(configuration["Database:AutoMigrate"], out var enabled) && enabled;
        if (!autoMigrate)
        {
            return;
        }

        using var scope = services.CreateScope();
        var logger = scope.ServiceProvider
            .GetRequiredService<ILoggerFactory>()
            .CreateLogger("DatabaseInitializer");
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        for (var attempt = 1; attempt <= MaxRetries; attempt++)
        {
            try
            {
                var migrations = dbContext.Database.GetMigrations();
                if (migrations.Any())
                {
                    await dbContext.Database.MigrateAsync(cancellationToken);
                    logger.LogInformation("Migraciones de PostgreSQL aplicadas correctamente");
                }
                else
                {
                    await dbContext.Database.EnsureCreatedAsync(cancellationToken);
                    logger.LogWarning(
                        "No se encontraron migraciones de EF Core; se aseguró el esquema con EnsureCreatedAsync. " +
                        "Genere una migración con 'dotnet ef migrations add InitialCreate' para entornos productivos.");
                }

                return;
            }
            catch (Exception ex) when (attempt < MaxRetries && !cancellationToken.IsCancellationRequested)
            {
                var delaySeconds = Math.Min(attempt * 2, 10);
                logger.LogWarning(
                    ex,
                    "Error al inicializar PostgreSQL (intento {Attempt}/{MaxRetries}). Reintentando en {DelaySeconds}s",
                    attempt,
                    MaxRetries,
                    delaySeconds);

                await Task.Delay(TimeSpan.FromSeconds(delaySeconds), cancellationToken);
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "No se pudo inicializar la base de datos PostgreSQL tras {MaxRetries} intentos",
                    MaxRetries);
                throw;
            }
        }
    }
}
