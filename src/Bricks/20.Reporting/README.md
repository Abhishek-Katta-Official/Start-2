# 20 - Reporting

**Group:** Trust & Platform
**Main entity:** `ReportDefinition`
**REST route:** `/api/reporting`
**MCP tool prefix:** `reporting_`

## Responsibility

Reporting and analytics: funnels, conversions, matchmaker performance and audit log queries.

Detailed requirements: [REQUIREMENTS.md](REQUIREMENTS.md)

## Projects

| Project | Contains | References |
|---------|----------|------------|
| `Matrimony.Reporting.Domain` | `Entities/`, `Enums/`, `Repositories/` (repository interfaces) | SharedKernel |
| `Matrimony.Reporting.Models` | `ValueObjects/` used by business logic | none |
| `Matrimony.Reporting.DTOs` | `Responses/` (and later `Requests/`) returned to callers | none |
| `Matrimony.Reporting.BusinessLogicServices` | `Interfaces/`, `Services/`, `Mappers/`, `ReportingBusinessLogicRegistration` | Domain, Models, DTOs |
| `Matrimony.Reporting.Infrastructure` | `Persistence/ReportingDbContext` (schema `analytics`, table `ReportDefinitions`), `Persistence/Configurations/`, `Persistence/Migrations/`, `Repositories/` (EF Core, SQL Server), `ReportingInfrastructureRegistration` | Domain, DataLayer |
| `Matrimony.Reporting.Api` | `Endpoints/`, `ReportingApiRegistration` | BusinessLogicServices, DTOs, Infrastructure |
| `Matrimony.Reporting.Mcp` | `Tools/`, `ReportingMcpRegistration` | BusinessLogicServices, DTOs, Infrastructure |

## REST endpoints

| Method | Route | Service method |
|--------|-------|----------------|
| GET | `/api/reporting` | `ListAsync` |
| GET | `/api/reporting/{id}` | `FindAsync` |
| POST | `/api/reporting` | `CreateAsync` |
| GET | `/api/reporting/statistics` | `CalculateStatisticsAsync` |

## MCP tools

| Tool | Read-only | Service method |
|------|-----------|----------------|
| `reporting_list` | Yes | `ListAsync` |
| `reporting_find` | Yes | `FindAsync` |
| `reporting_create` | No | `CreateAsync` |
| `reporting_calculate_statistics` | Yes | `CalculateStatisticsAsync` |
