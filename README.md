# BootcampCLTNoviembre – API de Productos

API REST de productos (CRUD completo) construida con **ASP.NET Core (.NET 10)** siguiendo
**Clean Architecture**, con persistencia en **PostgreSQL (EF Core 10 + Npgsql)**,
**observabilidad (Serilog + Seq)**, **contrato OpenAPI + Scalar**, **versionado**,
**Docker multistage / Compose**, **Kubernetes + Helm (Minikube)** y **CI/CD con GitHub Actions**.

---

## Arquitectura (Clean Architecture)

Solución: `BootcampCLTNoviembre.slnx`. Todo el código fuente vive en `src/`.

```
src/
├── BootcampCLTNoviembre.Domain          # Entidades de dominio (sin dependencias externas)
├── BootcampCLTNoviembre.Application     # Casos de uso, DTOs, abstracciones (depende de Domain)
├── BootcampCLTNoviembre.Infrastructure  # EF Core, PostgreSQL, repositorio, migraciones (depende de Application)
└── BootcampCLTNoviembre.Api             # Controladores, middleware, OpenAPI, DI (depende de Application + Infrastructure)
```

Regla de dependencias: `Api → Application → Domain`, `Infrastructure → Application → Domain`.
`Domain` no depende de ninguna otra capa.

### Estructura del repositorio

| Ruta | Contenido |
|---|---|
| `src/BootcampCLTNoviembre.Domain` | Entidad `Product` |
| `src/BootcampCLTNoviembre.Application` | `ProductService`, DTOs, mapeos, `IProductService`, `IProductRepository`, `NotFoundException` |
| `src/BootcampCLTNoviembre.Infrastructure` | `AppDbContext`, `ProductConfiguration`, `EfProductRepository`, `DatabaseInitializer`, `DependencyInjection` |
| `src/BootcampCLTNoviembre.Api` | `ProductsController` (REST versionado `/api/v1/products`), `GlobalExceptionHandler`, OpenAPI + Scalar, Health Checks |
| `Dockerfile` & `.dockerignore` | Build multistage (.NET 10 SDK → ASP.NET Core 10 Alpine no-root) |
| `docker-compose.yml` & `.env.example` | Orquestación local completa: API + PostgreSQL 17 + Seq |
| `helm/` | Chart de Helm reutilizable (`Chart.yaml`, `values.yaml`, `templates/`) para Kubernetes / Minikube |
| `.github/workflows/ci.yml` | Pipeline CI/CD (restore, build, publish, Docker build, Helm lint/template y deploy simulado) |

---

## Tecnologías

- **.NET 10 / ASP.NET Core**
- **Entity Framework Core 10 + Npgsql** (PostgreSQL 17)
- **Serilog** (Console + Seq con propiedades estructuradas)
- **Asp.Versioning** (versionado por URL: `/api/v1/...`)
- **OpenAPI + Scalar** (documentación interactiva)
- **Health Checks** (`/health`, `/health/live`, `/health/ready`)
- **Docker & Docker Compose**
- **Kubernetes + Helm (Minikube)**

---

## Opción 1: Ejecutar con Docker Compose (recomendado para probar rápido)

Requisitos: **Docker Desktop** (o Docker Engine + Compose v2).

1. (Opcional) Copia `.env.example` a `.env` si deseas personalizar contraseñas o puertos:

```bash
cp .env.example .env
```

2. Construye y levanta el stack completo (**API + PostgreSQL + Seq**):

```bash
docker compose up --build
```

3. Verifica los servicios:
- **API**: `http://localhost:8080/api/v1/products`
- **Documentación interactiva (Scalar)**: `http://localhost:8080/scalar`
- **Contrato OpenAPI JSON**: `http://localhost:8080/openapi/v1.json`
- **Health Checks**:
  - Liveness: `http://localhost:8080/health/live`
  - Readiness (verifica PostgreSQL): `http://localhost:8080/health/ready`
- **Seq (logs centralizados)**: `http://localhost:5341`

4. Detener el entorno (con `-v` si deseas borrar también los volúmenes):

```bash
docker compose down
```

---

## Opción 2: Ejecutar localmente con .NET SDK + PostgreSQL

Requisitos: **.NET SDK 10**, **PostgreSQL** local (o en contenedor) y opcionalmente **Seq** en `http://localhost:5341`.

### 1. Configurar cadena de conexión

En desarrollo local, `src/BootcampCLTNoviembre.Api/appsettings.Development.json` usa:

```
Host=localhost;Port=5432;Database=bootcamp_clt;Username=postgres;Password=postgres
```

Se puede sobrescribir sin modificar código mediante variable de entorno o User Secrets:

```bash
ConnectionStrings__Default="Host=localhost;Port=5432;Database=bootcamp_clt;Username=postgres;Password=tu-password"
```

### 2. Generar y aplicar migraciones (EF Core)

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

- API: `http://localhost:5246/api/v1/products`
- Scalar: `http://localhost:5246/scalar`
- OpenAPI: `http://localhost:5246/openapi/v1.json`
- Health: `http://localhost:5246/health/ready`

---

## Opción 3: Desplegar en Kubernetes con Minikube + Helm

Requisitos: **Minikube**, **kubectl**, **Helm 3** y **Docker**.

### 1. Iniciar Minikube

```bash
minikube start
```

### 2. Construir la imagen Docker dentro de Minikube

Opción universal (funciona con VirtualBox/containerd, Hyper-V o Docker driver sin necesitar Docker Desktop):

```bash
minikube image build -t bootcamp-clt-api:1.0.0 .
```

*(Alternativa si usas el driver `docker` en Minikube: `& minikube -p minikube docker-env --shell powershell | Invoke-Expression` seguido de `docker build -t bootcamp-clt-api:1.0.0 .`).*

### 3. Validar e instalar el Chart de Helm

```bash
helm lint ./helm

helm upgrade --install bootcamp ./helm \
  --namespace bootcamp-clt \
  --create-namespace
```

> Para sobrescribir la contraseña de PostgreSQL sin editar `values.yaml`:
> `helm upgrade --install bootcamp ./helm -n bootcamp-clt --create-namespace --set postgres.password=MiClaveSegura`

### 4. Verificar el despliegue

```bash
kubectl get pods,svc,pvc,configmap,secret -n bootcamp-clt
```

Todos los pods (`api` x2, `postgres`, `seq`) deben quedar en estado `Running` y `1/1 Ready`.

### 5. Acceder a la API y a Seq

Mediante **Minikube**:

```bash
minikube service bootcamp-clt-api -n bootcamp-clt --url
minikube service bootcamp-clt-api-seq -n bootcamp-clt --url
```

O mediante **port-forward**:

```bash
kubectl port-forward svc/bootcamp-clt-api 8080:8080 -n bootcamp-clt
kubectl port-forward svc/bootcamp-clt-api-seq 5341:80 -n bootcamp-clt
```

- **API + Scalar**: `http://localhost:8080/scalar` y `http://localhost:8080/api/v1/products`
- **Seq (UI de logs centralizados)**: `http://localhost:5341`

### 6. Desinstalar el release

```bash
helm uninstall bootcamp -n bootcamp-clt
kubectl delete namespace bootcamp-clt
```

---

## Configuración (variables de entorno)

| Variable | Descripción |
|---|---|
| `ASPNETCORE_ENVIRONMENT` | Entorno (`Development`, `Production`) |
| `ASPNETCORE_URLS` | URLs de escucha (p. ej. `http://+:8080`) |
| `ConnectionStrings__Default` | Cadena de conexión a PostgreSQL (inyectada vía `.env` o Kubernetes `Secret`) |
| `Database__AutoMigrate` | Si es `true`, aplica migraciones o asegura esquema al iniciar con reintentos |
| `Serilog__WriteTo__1__Args__serverUrl` | URL del servidor Seq (en Docker `http://seq:5341`, en K8s DNS del Service) |

Ningún secreto está hardcodeado en el código fuente: todo se lee desde configuración/entorno.

---

## Observabilidad (Serilog + Seq)

- **Logging estructurado** con Serilog y propiedades semánticas (`ProductId`, `ProductName`, `ProductCount`, `Application`).
- **Sinks**: `Console` (capturado por Docker/Kubernetes) y `Seq` (centralizado).
- **Niveles**: `Information` (operaciones normales, migraciones), `Warning` (404/recursos inexistentes, reintentos de conexión), `Error` (excepciones no controladas 500).
- **Request logging**: `UseSerilogRequestLogging()` registra método, ruta, código HTTP y duración.

---

## API REST

Base: `/api/v1/products`

| Método | Ruta | Descripción | Códigos |
|---|---|---|---|
| GET | `/api/v1/products` | Lista todos los productos | 200, 500 |
| GET | `/api/v1/products/{id}` | Producto por id | 200, 404, 500 |
| POST | `/api/v1/products` | Crea un producto | 201, 400, 500 |
| PUT | `/api/v1/products/{id}` | Reemplaza un producto | 200, 400, 404, 500 |
| PATCH | `/api/v1/products/{id}` | Actualiza parcialmente | 200, 400, 404, 500 |
| DELETE | `/api/v1/products/{id}` | Elimina un producto | 204, 404, 500 |

Los errores se devuelven en formato **ProblemDetails** (`application/problem+json`). Los errores `500` nunca exponen detalles internos ni stack traces.

---

## CI/CD

Pipeline en `.github/workflows/ci.yml` (GitHub Actions):

- **CI (`build`)**: `dotnet restore` → `dotnet build` → `dotnet publish` → `docker build` → `helm lint` → `helm template`.
- **CD (`deploy`)**: valida el render de Helm con el tag del commit y ejecuta el paso de despliegue simulado en `main`.
