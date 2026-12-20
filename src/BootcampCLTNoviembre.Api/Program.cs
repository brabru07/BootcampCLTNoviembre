using Asp.Versioning;
using BootcampCLTNoviembre.Api.Middleware;
using BootcampCLTNoviembre.Application;
using BootcampCLTNoviembre.Infrastructure;
using BootcampCLTNoviembre.Infrastructure.Persistence;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Scalar.AspNetCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Observabilidad: Serilog configurado por appsettings y variables de entorno (Console + Seq).
builder.Host.UseSerilog((context, services, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration)
    .ReadFrom.Services(services)
    .Enrich.FromLogContext());

// API
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// Versionado de API (segmento de URL: /api/v1/...) + documento OpenAPI por versión
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.ReportApiVersions = true;
    options.ApiVersionReader = new UrlSegmentApiVersionReader();
})
.AddMvc()
.AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
})
.AddOpenApi();

// Capas de la aplicación (Clean Architecture)
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// Inicialización / migraciones automáticas (controlado por Database:AutoMigrate)
await app.Services.InitializeDatabaseAsync(app.Configuration);

// Manejo centralizado de errores -> ProblemDetails (sin filtrar detalles internos)
app.UseExceptionHandler();

// Logs estructurados de cada request HTTP
app.UseSerilogRequestLogging();

app.MapOpenApi().WithDocumentPerVersion();
app.MapScalarApiReference();

// Health Checks (compatibilidad + sondas separadas para Kubernetes)
app.MapHealthChecks("/health");
app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = _ => false
});
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready")
});

app.UseAuthorization();
app.MapControllers();

app.Run();
