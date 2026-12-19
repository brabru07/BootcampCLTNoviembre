# BootcampCLTNoviembre – API de Productos

API REST de ejemplo (CRUD de productos) construida con **ASP.NET Core (.NET 10)** siguiendo
**Clean Architecture**, con **observabilidad (Serilog + Seq)**, **contrato OpenAPI**, **versionado**
y persistencia en **PostgreSQL (EF Core)**.

---

## Arquitectura (Clean Architecture)

Solución: `BootcampCLTNoviembre.slnx`. Todo el código vive en `src/`.

```
src/
├── BootcampCLTNoviembre.Domain          # Entidades y reglas de negocio (sin dependencias)
├── BootcampCLTNoviembre.Application      # Casos de uso, DTOs, abstracciones (depende de Domain)
├── BootcampCLTNoviembre.Infrastructure   # EF Core, PostgreSQL, repositorios (depende de Application)
└── BootcampCLTNoviembre.Api              # Controladores, configuración, middleware (depende de Application + Infrastructure)
```

Regla de dependencias: `Api → Application → Domain`, `Infrastructure → Application → Domain`.
`Domain` no depende de ninguna otra capa.

### Estructura relevante

| Carpeta | Contenido |
|---|---|
| `Application/Products` | `ProductService` (lógica de casos de uso), DTOs y mapeos |
| `Application/Abstractions` | Interfaces `IProductService`, `IProductRepository` |
| `Application/Exceptions` | `NotFoundException` |
| `Infrastructure/Persistence` | `AppDbContext`, `EfProductRepository`, configuración de EF Core |
| `Api/Controllers` | `ProductsController` (REST versionado) |
| `Api/Middleware` | `GlobalExceptionHandler` (errores → ProblemDetails) |

---

## Tecnologías

- .NET 10 / ASP.NET Core
- Entity Framework Core 10 + Npgsql (PostgreSQL)
- Serilog (Console + Seq)
- Asp.Versioning (versionado por URL: `api/v1/...`)
- OpenAPI + Scalar (documentación interactiva)
- Health Checks

---

## Requisitos

- .NET SDK 10
- PostgreSQL (local o contenedor)
- (Opcional) Seq para centralizar logs en `http://localhost:5341`

---

## Cómo ejecutar localmente

### 1. Base de datos PostgreSQL

> Esta parte (crear la base, usuario y cadena de conexión) la realiza el estudiante.

Cadena de conexión por defecto en `src/BootcampCLTNoviembre.Api/appsettings.Development.json`:

```
Host=localhost;Port=5432;Database=bootcamp_clt;Username=postgres;Password=postgres
```

Se puede sobrescribir sin tocar el código con la variable de entorno (o User Secrets):

```
ConnectionStrings__Default = "Host=tu-host;Port=5432;Database=bootcamp_clt;Username=...;Password=..."
```

### 2. Migraciones (EF Core)

```bash
dotnet tool install --global dotnet-ef

dotnet ef migrations add InitialCreate \
  --project src/BootcampCLTNoviembre.Infrastructure \
  --startup-project src/BootcampCLTNoviembre.Api

dotnet ef database update \
  --project src/BootcampCLTNoviembre.Infrastructure \
  --startup-project src/BootcampCLTNoviembre.Api
```

### 3. Ejecutar la API

```bash
dotnet run --project src/BootcampCLTNoviembre.Api
```

- API: `http://localhost:5246`
- Documentación (Scalar): `http://localhost:5246/scalar`
- OpenAPI JSON: `http://localhost:5246/openapi/v1.json`
- Health check: `http://localhost:5246/health`

---

## Configuración (variables de entorno)

| Variable | Descripción |
|---|---|
| `ASPNETCORE_ENVIRONMENT` | Entorno (`Development`, `Production`) |
| `ConnectionStrings__Default` | Cadena de conexión a PostgreSQL |
| `Serilog__WriteTo__1__Args__serverUrl` | URL del servidor Seq (log centralizado) |
| `ASPNETCORE_URLS` | URLs de escucha (p. ej. `http://+:8080`) |

Ningún valor sensible está codificado en el código: todo se lee desde configuración/entorno.

---

## Observabilidad (Serilog + Seq)

- **Logging estructurado** con Serilog, configurado en `appsettings.json` (sección `Serilog`).
- **Sinks**: `Console` y `Seq`.
- **Niveles**: se usan `Information`, `Warning` y `Error` según el caso
  (p. ej. `Warning` en recursos no encontrados, `Error` en fallos no controlados).
- **Request logging** con `UseSerilogRequestLogging()` (método, ruta, status y duración por petición).

En ejecución local, Seq suele escuchar en `http://localhost:5341`.

---

## API REST

Base: `/api/v1/products`

| Método | Ruta | Descripción | Códigos |
|---|---|---|---|
| GET | `/api/v1/products` | Lista todos los productos | 200 |
| GET | `/api/v1/products/{id}` | Producto por id | 200, 404 |
| POST | `/api/v1/products` | Crea un producto | 201, 400 |
| PUT | `/api/v1/products/{id}` | Reemplaza un producto | 200, 400, 404 |
| PATCH | `/api/v1/products/{id}` | Actualiza parcialmente | 200, 400, 404 |
| DELETE | `/api/v1/products/{id}` | Elimina un producto | 204, 404 |

Los errores se devuelven como **ProblemDetails** (`application/problem+json`). Los errores 500 no
exponen detalles internos.

---

## CI/CD

Pipeline en `.github/workflows/ci.yml` (GitHub Actions):

- **CI**: `restore` + `build` (+ `publish` del artefacto).
- **CD**: job de despliegue **simulado** (placeholder) que documenta los pasos de Docker/Helm.

---

## Pendiente (a cargo del estudiante)

Estas piezas **no** vienen incluidas y se completan como parte de la evaluación:

- **Docker**: `Dockerfile` multistage, `docker-compose` (API + PostgreSQL + Seq) y `.dockerignore`.
- **Kubernetes + Helm (Minikube)**: `Deployment`, `Service`, `ConfigMap`, `Secret` y chart de Helm
  (`values.yaml` + `templates`).
- **Seq en Kubernetes** y conexión real a la base de datos (cadenas de conexión / secretos).
