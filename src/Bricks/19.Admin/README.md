# 19 - Admin

**Group:** Trust & Platform
**Main entity:** `AuditEntry`
**REST route:** `/api/admin`
**MCP tool prefix:** `admin_`

## Responsibility

Platform back-office: user moderation, plan management, tenant approval and configuration.

Detailed requirements: [REQUIREMENTS.md](REQUIREMENTS.md)

## Projects

| Project | Contains | References |
|---------|----------|------------|
| `Matrimony.Admin.Domain` | `Entities/`, `Enums/`, `Repositories/` (repository interfaces) | SharedKernel |
| `Matrimony.Admin.Models` | `ValueObjects/` used by business logic | none |
| `Matrimony.Admin.DTOs` | `Responses/` (and later `Requests/`) returned to callers | none |
| `Matrimony.Admin.BusinessLogicServices` | `Interfaces/`, `Services/`, `Mappers/`, `AdminBusinessLogicRegistration` | Domain, Models, DTOs |
| `Matrimony.Admin.Infrastructure` | `Persistence/AdminDbContext` (schema `admin`, table `AuditEntries`), `Persistence/Configurations/`, `Persistence/Migrations/`, `Repositories/` (EF Core, SQL Server), `AdminInfrastructureRegistration` | Domain, DataLayer |
| `Matrimony.Admin.Api` | `Endpoints/`, `AdminApiRegistration` | BusinessLogicServices, DTOs, Infrastructure |
| `Matrimony.Admin.Mcp` | `Tools/`, `AdminMcpRegistration` | BusinessLogicServices, DTOs, Infrastructure |

## REST endpoints

| Method | Route | Service method |
|--------|-------|----------------|
| GET | `/api/admin` | `ListAsync` |
| GET | `/api/admin/{id}` | `FindAsync` |
| POST | `/api/admin` | `CreateAsync` |
| GET | `/api/admin/statistics` | `CalculateStatisticsAsync` |

## MCP tools

| Tool | Read-only | Service method |
|------|-----------|----------------|
| `admin_list` | Yes | `ListAsync` |
| `admin_find` | Yes | `FindAsync` |
| `admin_create` | No | `CreateAsync` |
| `admin_calculate_statistics` | Yes | `CalculateStatisticsAsync` |
