# 08 - Shortlist

**Group:** Engagement
**Main entity:** `ShortlistEntry`
**REST route:** `/api/shortlists`
**MCP tool prefix:** `shortlist_`

## Responsibility

Members shortlist (favourite) profiles for later action.

Detailed requirements: [REQUIREMENTS.md](REQUIREMENTS.md)

## Projects

| Project | Contains | References |
|---------|----------|------------|
| `Matrimony.Shortlist.Domain` | `Entities/`, `Enums/`, `Repositories/` (repository interfaces) | SharedKernel |
| `Matrimony.Shortlist.Models` | `ValueObjects/` used by business logic | none |
| `Matrimony.Shortlist.DTOs` | `Responses/` (and later `Requests/`) returned to callers | none |
| `Matrimony.Shortlist.BusinessLogicServices` | `Interfaces/`, `Services/`, `Mappers/`, `ShortlistBusinessLogicRegistration` | Domain, Models, DTOs |
| `Matrimony.Shortlist.Infrastructure` | `Persistence/ShortlistDbContext` (schema `engagement`, table `ShortlistEntries`), `Persistence/Configurations/`, `Persistence/Migrations/`, `Repositories/` (EF Core, SQL Server), `ShortlistInfrastructureRegistration` | Domain, DataLayer |
| `Matrimony.Shortlist.Api` | `Endpoints/`, `ShortlistApiRegistration` | BusinessLogicServices, DTOs, Infrastructure |
| `Matrimony.Shortlist.Mcp` | `Tools/`, `ShortlistMcpRegistration` | BusinessLogicServices, DTOs, Infrastructure |

## REST endpoints

| Method | Route | Service method |
|--------|-------|----------------|
| GET | `/api/shortlists` | `ListAsync` |
| GET | `/api/shortlists/{id}` | `FindAsync` |
| POST | `/api/shortlists` | `CreateAsync` |
| GET | `/api/shortlists/statistics` | `CalculateStatisticsAsync` |

## MCP tools

| Tool | Read-only | Service method |
|------|-----------|----------------|
| `shortlist_list` | Yes | `ListAsync` |
| `shortlist_find` | Yes | `FindAsync` |
| `shortlist_create` | No | `CreateAsync` |
| `shortlist_calculate_statistics` | Yes | `CalculateStatisticsAsync` |
