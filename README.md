# AuditTrailApi (scaffold)

This repository contains a scaffold for the AuditTrail API:
- .NET 7 Web API
- SQL Server (LocalDB by default)
- JWT authentication (extracts user id from token)
- Unit tests (xUnit)
- GitHub Actions CI workflow

How to run locally:
1. Open solution in VS/VSCode.
2. Update appsettings.json connection string and JWT key.
3. From repository root:
   - `cd AuditTrailApi`
   - `dotnet restore`
   - `dotnet ef migrations add InitialCreate`
   - `dotnet ef database update`
   - `dotnet run`

Run tests:
- `cd AuditTrailApi.Tests`
- `dotnet test`

