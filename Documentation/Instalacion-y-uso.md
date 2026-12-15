# Instalación y ejecución

1. Instalar .NET SDK 10 y SQL Server LocalDB o SQL Server.
2. Abrir `AcademicManager.sln` en Visual Studio.
3. Verificar `ConnectionStrings:DefaultConnection` en `appsettings.json`.
4. Configurar `Jwt:Secret` mediante User Secrets.
5. Abrir Package Manager Console en la carpeta del proyecto y ejecutar:

```powershell
Add-Migration InitialCreate
Update-Database
```

6. Ejecutar con F5. La aplicación aplica migraciones pendientes al iniciar y crea el usuario y datos de demostración si todavía no existen.
7. Abrir `/swagger` para probar la API.

## User Secrets

```powershell

dotnet user-secrets set "Jwt:Issuer" "AcademicManager"
dotnet user-secrets set "Jwt:Audience" "AcademicManager"
dotnet user-secrets init
dotnet user-secrets set "Jwt:Secret" "AcademicManager_Super_Secret_Key_2026_Enterprise_Security_0123456789_ABCDEFGHIJKLMNOPQRSTUVWXYZ"
```

## SQL Server

La cadena predeterminada utiliza LocalDB. Para SQL Server Express, por ejemplo, se puede configurar `Server=.\\SQLEXPRESS;Database=AcademicManagerDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true`.

No se entrega una base de datos preconstruida. La estructura se crea mediante EF Core Migrations a partir de las entidades y configuraciones del contexto.


Instalar : 

Microsoft.OpenApi
