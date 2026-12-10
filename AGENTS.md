# AGENTS.md

Solution `WebAppPrestamoSalas.sln` (.NET 8, Spanish naming) with two independent projects. No tests, CI, or linters exist.

## Projects
- `WebAppPrestamoSalas/` – ASP.NET Core MVC front end (default route `Dashboard/Index`). Does NOT call the API and does not use EF: `Datos/*DA.cs` classes use `System.Data.SqlClient` and call SQL Server stored procedures directly (e.g. `sp_CRUD_TipoPlazo` with an `Opcion` param: `READ_ALL`, `READ_BY_ID`, ...). New entities follow the pattern Controller -> `Datos/XxxDA` -> stored proc, with `Models/XxxModel`. Only `DashboardService` is DI-registered; DA classes are `new`-ed up per call. `Conexion` reads `ConnectionStrings:CadenaSQL` from `appsettings.json` (cwd-based, so run from the project dir).
- `WebApiPrestamoSalas/` – JWT-secured Web API (EF Core + Swagger, CORS open). Entities in `Models/Tbl*.cs` + `DbprestamoSalasContext` are scaffolded; regenerate with the `Scaffold-DbContext` command in `Generalidades.md` (Package Manager Console; adjust server name) instead of hand-editing. Requires `Jwt:Key` in config. Controllers: `Acceso` (login), `TipoPlazo`; `WeatherForecast` is template leftover.

## Commands
- Build: `dotnet build WebAppPrestamoSalas.sln`
- Run: `dotnet run --project WebAppPrestamoSalas` / `dotnet run --project WebApiPrestamoSalas` (API: http://localhost:5125, `/swagger`).
- Local tool `dotnet-ef` is in `WebAppPrestamoSalas/.config/dotnet-tools.json` (v10, though projects target net8.0).

## Environment
- Requires local SQL Server with DB `DBPrestamoSalas` (connection string uses `(local)\SQLEXPRESS` + Integrated Security); schema/stored procedures live in the DB, not in the repo.
- MVC app uses Razor runtime compilation: view edits apply without rebuild.
- Source files are not UTF-8 in places (comments with accented chars show as `�`); preserve encoding when editing.
