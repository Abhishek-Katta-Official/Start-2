# Start-2: Premium Matrimony + Marriage Bureau Platform

.NET 8 modular monolith with one project per product brick (20 bricks).

- Architecture, user journey and brick list: [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md)
- Each module has its own `README.md` under [src/Modules/](src/Modules/)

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
