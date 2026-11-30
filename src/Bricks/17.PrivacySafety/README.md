# 17 - PrivacySafety

**Group:** Trust & Platform
**Main entity:** `AbuseReport`
**REST route:** `/api/privacy-safety`
**MCP tool prefix:** `privacy_safety_`

## Responsibility

Photo/contact visibility rules, block and report, contact unlock policy and abuse handling.

Detailed requirements: [REQUIREMENTS.md](REQUIREMENTS.md)

## Projects

| Project | Contains | References |
|---------|----------|------------|
| `Matrimony.PrivacySafety.Domain` | `Entities/`, `Enums/`, `Repositories/` (repository interfaces) | SharedKernel |
| `Matrimony.PrivacySafety.Models` | `ValueObjects/` used by business logic | none |
| `Matrimony.PrivacySafety.DTOs` | `Responses/` (and later `Requests/`) returned to callers | none |
| `Matrimony.PrivacySafety.BusinessLogicServices` | `Interfaces/`, `Services/`, `Mappers/`, `PrivacySafetyBusinessLogicRegistration` | Domain, Models, DTOs |
| `Matrimony.PrivacySafety.Infrastructure` | `Persistence/PrivacySafetyDbContext` (schema `privacy`, table `AbuseReports`), `Persistence/Configurations/`, `Persistence/Migrations/`, `Repositories/` (EF Core, SQL Server), `PrivacySafetyInfrastructureRegistration` | Domain, DataLayer |
| `Matrimony.PrivacySafety.Api` | `Endpoints/`, `PrivacySafetyApiRegistration` | BusinessLogicServices, DTOs, Infrastructure |
| `Matrimony.PrivacySafety.Mcp` | `Tools/`, `PrivacySafetyMcpRegistration` | BusinessLogicServices, DTOs, Infrastructure |

## REST endpoints

| Method | Route | Service method |
|--------|-------|----------------|
| GET | `/api/privacy-safety` | `ListAsync` |
| GET | `/api/privacy-safety/{id}` | `FindAsync` |
| POST | `/api/privacy-safety` | `CreateAsync` |
| GET | `/api/privacy-safety/statistics` | `CalculateStatisticsAsync` |

## MCP tools

| Tool | Read-only | Service method |
|------|-----------|----------------|
| `privacy_safety_list` | Yes | `ListAsync` |
| `privacy_safety_find` | Yes | `FindAsync` |
| `privacy_safety_create` | No | `CreateAsync` |
| `privacy_safety_calculate_statistics` | Yes | `CalculateStatisticsAsync` |
