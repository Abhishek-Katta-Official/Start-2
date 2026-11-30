# 07 - Interest

**Group:** Engagement
**Main entity:** `InterestRequest`
**REST route:** `/api/interests`
**MCP tool prefix:** `interest_`

## Responsibility

Send, accept, decline and expire interests between members. Gates chat and contact unlock.

Detailed requirements: [REQUIREMENTS.md](REQUIREMENTS.md)

## Projects

| Project | Contains | References |
|---------|----------|------------|
| `Matrimony.Interest.Domain` | `Entities/`, `Enums/`, `Repositories/` (repository interfaces) | SharedKernel |
| `Matrimony.Interest.Models` | `ValueObjects/` used by business logic | none |
| `Matrimony.Interest.DTOs` | `Responses/` (and later `Requests/`) returned to callers | none |
| `Matrimony.Interest.BusinessLogicServices` | `Interfaces/`, `Services/`, `Mappers/`, `InterestBusinessLogicRegistration` | Domain, Models, DTOs |
| `Matrimony.Interest.Infrastructure` | `Persistence/InterestDbContext` (schema `engagement`, table `InterestRequests`), `Persistence/Configurations/`, `Persistence/Migrations/`, `Repositories/` (EF Core, SQL Server), `InterestInfrastructureRegistration` | Domain, DataLayer |
| `Matrimony.Interest.Api` | `Endpoints/`, `InterestApiRegistration` | BusinessLogicServices, DTOs, Infrastructure |
| `Matrimony.Interest.Mcp` | `Tools/`, `InterestMcpRegistration` | BusinessLogicServices, DTOs, Infrastructure |

## REST endpoints

| Method | Route | Service method |
|--------|-------|----------------|
| GET | `/api/interests` | `ListAsync` |
| GET | `/api/interests/{id}` | `FindAsync` |
| POST | `/api/interests` | `CreateAsync` |
| GET | `/api/interests/statistics` | `CalculateStatisticsAsync` |

## MCP tools

| Tool | Read-only | Service method |
|------|-----------|----------------|
| `interest_list` | Yes | `ListAsync` |
| `interest_find` | Yes | `FindAsync` |
| `interest_create` | No | `CreateAsync` |
| `interest_calculate_statistics` | Yes | `CalculateStatisticsAsync` |
