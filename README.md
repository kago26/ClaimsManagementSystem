# Claims Management System

A web application for managing claims, built with ASP.NET Core MVC (.NET 9), Entity Framework Core and SQL Server.

## Tech stack

- ASP.NET Core MVC (`net9.0`)
- Entity Framework Core 9 with the SQL Server provider
- Cookie authentication
- SQL Server LocalDB for local development

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- SQL Server LocalDB (Windows), or another SQL Server instance
- Visual Studio 2022 (17.14 was used for the solution) or any editor with the .NET CLI
- EF Core command-line tool: `dotnet tool install --global dotnet-ef`

## Getting started

1. Clone this repository and open its folder.

2. Restore packages.

   ```bash
   dotnet restore
   ```

3. Check the connection string in `appsettings.json` (see [Configuration](#configuration)).

4. Create the database.

   ```bash
   dotnet ef database update
   ```

   If the project has no `Migrations` folder yet, first run `dotnet ef migrations add InitialCreate`.

5. Run the application.

   ```bash
   dotnet run
   ```

   Open the URL shown in the terminal. In Visual Studio, open `ClaimsManagementSystem.sln` and press **F5**.

## Configuration

The default connection string uses LocalDB with Windows authentication:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ClaimsManagementSystem;Trusted_Connection=true;MultipleActiveResultSets=true"
}
```

To use a different server, change this value or override it with user secrets, so that passwords stay out of source control:

```bash
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<your-connection-string>"
```

User secrets are loaded when the environment is `Development`.

## Authentication

| Setting | Value |
|---|---|
| Scheme | Cookie |
| Login page | `/Account/Login` |
| Access denied page | `/Account/AccessDenied` |
| Cookie ticket lifetime | 1 day |

## Project notes

- Routes follow the pattern `{controller=Home}/{action=Index}/{id?}`.
- Claim logic is registered through `IClaimService` / `ClaimService` with a scoped lifetime.
- The database context is `ApplicationDbContext`, in the `ClaimsManagementSystem.Data` namespace.
- The app creates `wwwroot/uploads` at startup if it does not exist.
- Outside `Development`, unhandled errors go to `/Home/Error` and HSTS is enabled.
