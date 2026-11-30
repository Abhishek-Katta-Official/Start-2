# Matrimony.DataLayer

Shared Entity Framework Core (SQL Server) building blocks. Every brick's Infrastructure project references this project and owns its own DbContext, schema and migrations.

| File | Purpose |
|------|---------|
| `MatrimonyDbContext.cs` | Base DbContext: default schema per brick, applies the brick's configurations, GUID v7 keys, `RowVersion` concurrency token, soft-delete and tenant query filters. |
| `AuditingInterceptor.cs` | Sets `CreatedOn/By`, `UpdatedOn/By`, assigns `TenantId` on insert, and turns deletes of `ISoftDeletable` entities into soft deletes. |
| `DataLayerRegistration.cs` | `AddBrickDbContext<TContext>(configuration, schema)` registers a brick's DbContext with SQL Server, retries and the interceptor. |
| `BrickSqlServerOptions.cs` | `UseBrickSqlServer<TContext>()`: SQL Server provider with a migrations history table per brick (`<schema>.__<Context>Migrations`). |
| `DatabaseMigrator.cs` | `ApplyMigrationsAsync()` applies every registered brick's migrations. |
| `BrickDesignTimeDbContextFactory.cs` | Base for each brick's design-time factory used by `dotnet ef`. |
| `DbContextRegistry.cs` | Keeps the list of registered brick DbContexts. |
| `DatabaseConnection.cs` | Connection string name (`Matrimony`), environment variable (`MATRIMONY_CONNECTION_STRING`) and the LocalDB default. |
| `PlatformTenantContext.cs`, `SystemUserContext.cs` | Defaults until authentication and tenant resolution exist (EPIC-09, EPIC-10). `PlatformTenantContext` sees every tenant. |

## Connection string

Resolved in this order:

1. `ConnectionStrings:Matrimony` in the host's `appsettings.json`.
2. The `MATRIMONY_CONNECTION_STRING` environment variable.
3. `Server=(localdb)\MSSQLLocalDB;Database=Matrimony;Trusted_Connection=True;...`.

## Migrations

```bash
dotnet ef migrations add <Name> \
  --project src/Bricks/03.Profile/Matrimony.Profile.Infrastructure \
  --context ProfileDbContext \
  --output-dir Persistence/Migrations

dotnet ef database update \
  --project src/Bricks/03.Profile/Matrimony.Profile.Infrastructure \
  --context ProfileDbContext
```

Or run `pwsh ./scripts/database.ps1 add <Name>` / `update` for every brick at once.
