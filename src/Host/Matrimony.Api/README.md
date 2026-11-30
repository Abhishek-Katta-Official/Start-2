# Matrimony.Api (Host)

The single deployable ASP.NET Core 8 host for the modular monolith. It acts as the API Gateway / BFF layer: REST endpoints, JWT authentication and tenant resolution.

- `Program.cs` lists every module (`IModule`), calls `RegisterServices` on each, then `MapEndpoints`.
- Swagger UI: `https://localhost:7001/swagger` in Development.
- `GET /api/modules` lists the registered modules and their route prefixes.

To add a module: reference its project in `Matrimony.Api.csproj` and add it to the `modules` array in `Program.cs`.
