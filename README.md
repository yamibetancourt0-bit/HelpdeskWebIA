# HelpdeskWebIA

Aplicación ASP.NET Core MVC .NET 10 con Identity/cookies para la web y JWT Bearer para la API.

## Configuración local

Configura secretos fuera del repositorio:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=(localdb)\\mssqllocaldb;Database=HelpDeskWeb;Trusted_Connection=True;TrustServerCertificate=True"
dotnet user-secrets set "Jwt:Key" "cambia-esta-clave-de-desarrollo-de-32-caracteres-minimo"
dotnet user-secrets set "Jwt:Issuer" "HelpDeskWeb"
dotnet user-secrets set "Jwt:Audience" "HelpDeskWeb.Client"
```

Para Azure, proporciona las mismas claves mediante variables de entorno o Azure Key Vault.

```powershell
dotnet restore
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```

La aplicación ejecuta `Database.MigrateAsync` y el seed de roles/catálogos al arrancar. Los roles válidos son `Admin` y `User`.
