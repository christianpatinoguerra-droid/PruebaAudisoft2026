# AcademicManager

Aplicación académica construida con .NET 10, ASP.NET Core Web API y Blazor Interactive Server. La persistencia utiliza SQL Server y Entity Framework Core Code First.

## Arquitectura

- `Controllers`: endpoints REST y códigos HTTP.
- `Contracts`: DTO de entrada/salida y contratos de paginación.
- `Models`: entidades del dominio.
- `Data`: `AppDbContext`, configuración Fluent API, factory de diseño y datos iniciales.
- `Repositories`: repositorio genérico y Unit of Work.
- `Services`: casos de uso académicos, emisión/rotación/revocación de tokens y autorización HTTP de Blazor.
- `Middleware`: manejo global de excepciones y correlación de solicitudes.
- `Infrastructure`: configuración de respuestas de validación.
- `Components`: interfaz Blazor.
- `Migrations`: migraciones EF Core generadas localmente.

## Requisitos

- .NET SDK 10.
- SQL Server LocalDB (incluido normalmente con Visual Studio) o una instancia de SQL Server.
- Herramientas EF Core: `dotnet tool install --global dotnet-ef --version 10.*`.

## Configurar la conexión

La cadena inicial está en `ConnectionStrings:DefaultConnection` dentro de `appsettings.json` y apunta a SQL Server LocalDB:

`Server=(localdb)\\MSSQLLocalDB;Database=AcademicManagerDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True`

Para una instancia propia, modifica la cadena o configura la variable de entorno `ConnectionStrings__DefaultConnection`. No se incluye ningún archivo de base de datos; SQL Server crea la base mediante las migraciones.

Configura el secreto JWT fuera del repositorio:

```bash
dotnet user-secrets init
dotnet user-secrets set "Jwt:Secret" "REEMPLAZAR_POR_UN_SECRETO_ALEATORIO_DE_AL_MENOS_64_CARACTERES"
```

En producción utiliza un gestor de secretos o variables de entorno, nunca un secreto versionado.

## Crear la base de datos con migraciones

Desde la carpeta que contiene `AcademicManager.csproj`:

```bash
dotnet restore
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```

La aplicación ejecuta `Database.MigrateAsync()` al iniciar y carga datos iniciales si las tablas están vacías. El primer comando genera el código de migración; el segundo crea/actualiza la base de datos.

En Visual Studio también puedes usar **Tools > NuGet Package Manager > Package Manager Console**:

```powershell
Add-Migration InitialCreate
Update-Database
```

## Autenticación inicial

- Usuario: `admin@academicmanager.local`
- Contraseña inicial: `Admin123!Change`

Cambia la contraseña después del primer acceso. Los endpoints académicos requieren JWT Bearer.

## Ejecutar y probar

```bash
dotnet run
```

Swagger está disponible en `/swagger` en entorno Development. Los endpoints principales son `/api/auth`, `/api/students`, `/api/teachers` y `/api/grades`.

## Características técnicas

- Repository genérico y Unit of Work.
- Servicios de aplicación e inyección de dependencias.
- DTO separados de las entidades persistentes.
- EF Core Code First, SQL Server y migraciones.
- Fluent API, llaves foráneas e índices.
- JWT Bearer, hash de contraseñas y refresh tokens almacenados como hash.
- Middleware global de excepciones con Problem Details.
- Middleware de correlación mediante `X-Correlation-ID`.
- Validación automática de DTO y respuestas de error consistentes.
- Consultas LINQ asíncronas, `AsNoTracking`, filtros y paginación en servidor.
- Swagger/OpenAPI y colección Postman.


## Mejoras de experiencia y administración

- Panel ejecutivo con indicadores calculados desde SQL Server: promedio global, tasa de aprobación (nota >= 3.0), distribución de resultados, ranking de estudiantes y últimas calificaciones.
- Gestión de cuentas desde **Usuarios y roles** (solo administradores): creación de usuarios, asignación de roles y eliminación de cuentas.
- Roles incluidos: `Administrator` (administración completa), `Teacher` (consulta académica y gestión de notas) y `Viewer` (solo lectura).
- Cambio de contraseña desde **Seguridad**. Se exige una nueva contraseña de al menos 12 caracteres y se revocan los refresh tokens activos al cambiar la contraseña o modificar el rol.
- La API aplica autorización por rol; no depende únicamente de ocultar botones en la interfaz.

### Base de datos para esta versión

La entidad `User` ya contiene el campo `Role`, por lo que estas mejoras no requieren agregar columnas. Si es una instalación nueva, genera la migración inicial siguiendo los pasos anteriores (`dotnet ef migrations add InitialCreate` y `dotnet ef database update`). Si ya tienes una base existente, conserva tus datos y ejecuta `dotnet ef database update` después de generar/aplicar las migraciones que falten.

### Permisos resumidos

| Acción | Administrator | Teacher | Viewer |
|---|---:|---:|---:|
| Consultar estudiantes, profesores y notas | Sí | Sí | Sí |
| Crear/editar/eliminar estudiantes y profesores | Sí | No | No |
| Crear/editar/eliminar notas | Sí | Sí | No |
| Gestionar usuarios y roles | Sí | No | No |
| Cambiar su propia contraseña | Sí | Sí | Sí |

El usuario inicial sigue siendo `admin@academicmanager.local` con contraseña temporal `Admin123!Change`; cámbiala al primer ingreso.
