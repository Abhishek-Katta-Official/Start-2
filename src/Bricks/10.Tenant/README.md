# 10 - Tenant

**Group:** Bureau Network
**Main entity:** `BureauTenant`
**REST route:** `/api/tenants`
**MCP tool prefix:** `tenant_`

## Responsibility

Marriage bureau tenants: onboarding, settings, branding and tenant isolation/resolution.

Detailed requirements: [REQUIREMENTS.md](REQUIREMENTS.md)

## Projects

| Project | Contains | References |
|---------|----------|------------|
| `Matrimony.Tenant.Domain` | `Entities/`, `Enums/`, `Repositories/` (repository interfaces) | SharedKernel |
| `Matrimony.Tenant.Models` | `ValueObjects/` used by business logic | none |
| `Matrimony.Tenant.DTOs` | `Responses/` (and later `Requests/`) returned to callers | none |
| `Matrimony.Tenant.BusinessLogicServices` | `Interfaces/`, `Services/`, `Mappers/`, `TenantBusinessLogicRegistration` | Domain, Models, DTOs |
| `Matrimony.Tenant.Infrastructure` | `Persistence/TenantDbContext` (schema `tenant`, table `BureauTenants`), `Persistence/Configurations/`, `Persistence/Migrations/`, `Repositories/` (EF Core, SQL Server), `TenantInfrastructureRegistration` | Domain, DataLayer |
| `Matrimony.Tenant.Api` | `Endpoints/`, `TenantApiRegistration` | BusinessLogicServices, DTOs, Infrastructure |
| `Matrimony.Tenant.Mcp` | `Tools/`, `TenantMcpRegistration` | BusinessLogicServices, DTOs, Infrastructure |

## REST endpoints

| Method | Route | Service method |
|--------|-------|----------------|
| GET | `/api/tenants` | `ListAsync` |
| GET | `/api/tenants/{id}` | `FindAsync` |
| POST | `/api/tenants` | `CreateAsync` |
| GET | `/api/tenants/statistics` | `CalculateStatisticsAsync` |

## MCP tools

| Tool | Read-only | Service method |
|------|-----------|----------------|
| `tenant_list` | Yes | `ListAsync` |
| `tenant_find` | Yes | `FindAsync` |
| `tenant_create` | No | `CreateAsync` |
| `tenant_calculate_statistics` | Yes | `CalculateStatisticsAsync` |
