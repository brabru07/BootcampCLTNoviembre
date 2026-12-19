using Asp.Versioning;
using BootcampCLTNoviembre.Api.Middleware;
using BootcampCLTNoviembre.Application;
using Scalar.AspNetCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Observabilidad: Serilog configurado por appsettings (Console + Seq).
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

// Capas de la aplicación
builder.Services.AddApplication();

builder.Services.AddHealthChecks();

var app = builder.Build();

// Manejo centralizado de errores -> ProblemDetails (sin filtrar detalles internos)
app.UseExceptionHandler();

// Logs estructurados de cada request HTTP
app.UseSerilogRequestLogging();

app.MapOpenApi().WithDocumentPerVersion();
app.MapScalarApiReference();
app.MapHealthChecks("/health");

app.UseAuthorization();
app.MapControllers();

app.Run();
