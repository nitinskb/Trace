Trace API
=========

Purpose
- Backend API for the Trace application (Entity Framework Core + SQL Server, Serilog logging, OpenAPI endpoints).
- Intended to support a Blazor front-end (CORS configured for typical dev ports).

Prerequisites
- .NET 10 SDK
- SQL Server accessible from development machine
- (Optional) `dotnet-ef` tool for EF migrations: `dotnet tool install --global dotnet-ef`

Quick start
1. Restore and build:
   - `dotnet restore`
   - `dotnet build`
2. Configure the database connection:
   - Update `appsettings.Development.json` or environment variables for `ConnectionStrings:DefaultConnection`.
3. Seed or apply migrations:
   - With migrations: `dotnet ef database update` (run from `Trace.Api` project folder)
   - Development mode runs `SeedData.Initialize` automatically (see `Program.cs`).
4. Run the API:
   - `dotnet run --project Trace.Api`

OpenAPI / Swagger
- This project uses `Microsoft.AspNetCore.OpenApi` with `builder.Services.AddOpenApi()` and `app.MapOpenApi()` in development to expose the OpenAPI document.
- `Swashbuckle.AspNetCore` was removed to avoid a runtime binary/ABI mismatch on .NET 10 in this workspace. If you require an interactive Swagger UI during development, either:
  - Re-add `Swashbuckle.AspNetCore` and ensure the package versions align with the ASP.NET/OpenAPI packages, or
  - Host a static UI such as Redoc that points at the OpenAPI JSON endpoint.

CORS
- Policy `AllowBlazor` allows the Blazor dev ports used here: `https://localhost:7220` and `http://localhost:5230`. Update ports if your Blazor dev server uses different ports.

Logging
- Serilog is configured via `Log.Logger = new LoggerConfiguration().ReadFrom.Configuration(builder.Configuration)`. Check `appsettings.*.json` for sink configuration.

Files of interest
- `Trace.Api/Program.cs` — application startup, DI, CORS, OpenAPI mapping, seeding
- `Trace.Api/Trace.Api.csproj` — project references and packages
- `appsettings.json` / `appsettings.Development.json` — connection strings and logging configuration

Troubleshooting
- If you run into a `TypeLoadException` related to Swashbuckle, run:
  - `dotnet restore`
  - `dotnet build`
  - `dotnet list package --include-transitive`
- To re-enable the Swagger UI safely, inspect transitive package versions and align `Swashbuckle.AspNetCore` with the runtime's `Microsoft.OpenApi`/ASP.NET packages.

Contact
- This README was generated automatically. For changes, edit `Trace.Api/README.md` directly.
