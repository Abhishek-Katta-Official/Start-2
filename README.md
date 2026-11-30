# Start-2: Premium Matrimony + Marriage Bureau Platform

- **Backend:** .NET 10 modular monolith on SQL Server (EF Core 10) with one folder per product brick (20 bricks). Each brick has Domain, Models, DTOs, BusinessLogicServices, Infrastructure, Api and Mcp projects.
- **Frontend:** three Expo (React Native + web) portals that run in browsers on laptops, tablets and phones, and as Android / iOS apps.

Docs:

- Architecture, user journey and brick list: [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md)
- Each brick has a `README.md` and a `REQUIREMENTS.md` under [src/Bricks/](src/Bricks/)
- Each portal has a `README.md` under [apps/](apps/)

## Backend

```bash
dotnet build Matrimony.sln
dotnet run --project src/Host/Matrimony.Api
```

API: http://localhost:5001 (Swagger UI at http://localhost:5001/swagger)

Requires the .NET 10 SDK and SQL Server LocalDB (installed with Visual Studio). In Development the API creates and migrates the `Matrimony` database on `(localdb)\MSSQLLocalDB` at startup.

## Database

```powershell
./scripts/database.ps1 update                    # apply every brick's migrations
./scripts/database.ps1 add AddProfilePhotos -Brick Profile   # new migration for one brick
./scripts/database.ps1 list                      # migrations per brick
./scripts/database.ps1 script                    # idempotent SQL per brick in artifacts/sql
./scripts/database.ps1 drop                      # delete the local database
```

Override the connection with `ConnectionStrings:Matrimony` in `appsettings.json` or the `MATRIMONY_CONNECTION_STRING` environment variable.

## MCP server

```bash
dotnet run --project src/Host/Matrimony.Mcp
claude mcp add --transport http matrimony http://localhost:5002/mcp
```

## Frontend portals

```bash
npm install
npm run public        # Public Portal in the browser
npm run data-entry    # Data Entry Portal in the browser
npm run metadata      # Metadata Portal in the browser
```

On a phone or emulator, run `npm run android` or `npm run ios` inside `apps/<portal>`, and set `EXPO_PUBLIC_API_URL` to your computer's LAN address (for example `http://192.168.1.10:5001`).
