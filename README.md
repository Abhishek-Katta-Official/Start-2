# Start-2: Premium Matrimony + Marriage Bureau Platform

.NET 8 modular monolith with one folder per product brick (20 bricks). Each brick has Domain, Models, DTOs, BusinessLogicServices, Infrastructure, Api and Mcp projects.

- Architecture, user journey and brick list: [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md)
- Each brick has its own `README.md` under [src/Bricks/](src/Bricks/)

## Getting started

```bash
dotnet build Matrimony.sln
dotnet run --project src/Host/Matrimony.Api
```

Swagger UI: https://localhost:7001/swagger

## MCP server

```bash
dotnet run --project src/Host/Matrimony.Mcp
claude mcp add --transport http matrimony http://localhost:5002/mcp
```
