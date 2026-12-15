# AcademicManager

Aplicación para gestionar estudiantes, profesores y notas. Está hecha con .NET 10, ASP.NET Core (API REST) y Blazor Server, con la interfaz en MudBlazor. La base de datos es SQL Server con Entity Framework Core.

## Requisitos

- .NET SDK 10
- SQL Server LocalDB (viene con Visual Studio) o cualquier instancia de SQL Server

## Cómo ejecutarlo

```bash
dotnet run
```

Al arrancar se aplican las migraciones y se cargan datos de ejemplo si las tablas están vacías. En Development ya hay un secreto JWT de prueba en `appsettings.Development.json`.

Usuario inicial: `admin@academicmanager.local` / `Admin123!Change` (configurable en la sección `Seed` de `appsettings.json`).

La API tiene Swagger en `/swagger` cuando corre en Development.

## Configuración

- **Base de datos:** `ConnectionStrings:DefaultConnection`. Para usar otra instancia sin tocar el repo:

  ```bash
  dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=.\\SQLEXPRESS;Database=AcademicManagerDb;Trusted_Connection=True;TrustServerCertificate=True"
  ```

- **JWT:** fuera de Development hay que definir `Jwt:Secret` (mínimo 64 caracteres) con User Secrets o la variable de entorno `Jwt__Secret`.

## Estructura

| Carpeta | Contenido |
|---|---|
| `Controllers` | Endpoints de la API (`/api/auth`, `/api/users`, `/api/students`, `/api/teachers`, `/api/grades`) |
| `Services` | Lógica de negocio, emisión y rotación de tokens |
| `Repositories` | Repositorio genérico y unidad de trabajo |
| `Data` / `Migrations` | `DbContext`, datos iniciales y migraciones |
| `Contracts` | DTO y roles |
| `Components` | Interfaz Blazor (páginas, layout y componentes compartidos) |

## Roles

| Acción | Administrator | Teacher | Viewer |
|---|:-:|:-:|:-:|
| Consultar estudiantes, profesores y notas | ✔ | ✔ | ✔ |
| Crear, editar y eliminar estudiantes y profesores | ✔ | | |
| Crear, editar y eliminar notas | ✔ | ✔ | |
| Gestionar usuarios y roles | ✔ | | |

Los permisos se validan en la API, no solo en la interfaz.
