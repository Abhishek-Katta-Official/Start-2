# 13 - Crm

**Group:** Bureau Network
**Main entity:** `CrmLead`
**REST route:** `/api/crm`
**MCP tool prefix:** `crm_`

## Responsibility

Bureau CRM: leads, follow-ups, notes, meetings and family discussion tracking for assisted members.

Detailed requirements: [REQUIREMENTS.md](REQUIREMENTS.md)

## Projects

| Project | Contains | References |
|---------|----------|------------|
| `Matrimony.Crm.Domain` | `Entities/`, `Enums/`, `Repositories/` (repository interfaces) | SharedKernel |
| `Matrimony.Crm.Models` | `ValueObjects/` used by business logic | none |
| `Matrimony.Crm.DTOs` | `Responses/` (and later `Requests/`) returned to callers | none |
| `Matrimony.Crm.BusinessLogicServices` | `Interfaces/`, `Services/`, `Mappers/`, `CrmBusinessLogicRegistration` | Domain, Models, DTOs |
| `Matrimony.Crm.Infrastructure` | `Persistence/CrmDbContext` (schema `crm`, table `CrmLeads`), `Persistence/Configurations/`, `Persistence/Migrations/`, `Repositories/` (EF Core, SQL Server), `CrmInfrastructureRegistration` | Domain, DataLayer |
| `Matrimony.Crm.Api` | `Endpoints/`, `CrmApiRegistration` | BusinessLogicServices, DTOs, Infrastructure |
| `Matrimony.Crm.Mcp` | `Tools/`, `CrmMcpRegistration` | BusinessLogicServices, DTOs, Infrastructure |

## REST endpoints

| Method | Route | Service method |
|--------|-------|----------------|
| GET | `/api/crm` | `ListAsync` |
| GET | `/api/crm/{id}` | `FindAsync` |
| POST | `/api/crm` | `CreateAsync` |
| GET | `/api/crm/statistics` | `CalculateStatisticsAsync` |

## MCP tools

| Tool | Read-only | Service method |
|------|-----------|----------------|
| `crm_list` | Yes | `ListAsync` |
| `crm_find` | Yes | `FindAsync` |
| `crm_create` | No | `CreateAsync` |
| `crm_calculate_statistics` | Yes | `CalculateStatisticsAsync` |
