# 12 - Matchmaker

**Group:** Bureau Network
**Main entity:** `MatchmakerStaff`
**REST route:** `/api/matchmakers`
**MCP tool prefix:** `matchmaker_`

## Responsibility

Matchmaker staff: assignment to branches and members, profile verification and curated match suggestions.

Detailed requirements: [REQUIREMENTS.md](REQUIREMENTS.md)

## Projects

| Project | Contains | References |
|---------|----------|------------|
| `Matrimony.Matchmaker.Domain` | `Entities/`, `Enums/`, `Repositories/` (repository interfaces) | SharedKernel |
| `Matrimony.Matchmaker.Models` | `ValueObjects/` used by business logic | none |
| `Matrimony.Matchmaker.DTOs` | `Responses/` (and later `Requests/`) returned to callers | none |
| `Matrimony.Matchmaker.BusinessLogicServices` | `Interfaces/`, `Services/`, `Mappers/`, `MatchmakerBusinessLogicRegistration` | Domain, Models, DTOs |
| `Matrimony.Matchmaker.Infrastructure` | `Persistence/MatchmakerDbContext` (schema `crm`, table `MatchmakerStaff`), `Persistence/Configurations/`, `Persistence/Migrations/`, `Repositories/` (EF Core, SQL Server), `MatchmakerInfrastructureRegistration` | Domain, DataLayer |
| `Matrimony.Matchmaker.Api` | `Endpoints/`, `MatchmakerApiRegistration` | BusinessLogicServices, DTOs, Infrastructure |
| `Matrimony.Matchmaker.Mcp` | `Tools/`, `MatchmakerMcpRegistration` | BusinessLogicServices, DTOs, Infrastructure |

## REST endpoints

| Method | Route | Service method |
|--------|-------|----------------|
| GET | `/api/matchmakers` | `ListAsync` |
| GET | `/api/matchmakers/{id}` | `FindAsync` |
| POST | `/api/matchmakers` | `CreateAsync` |
| GET | `/api/matchmakers/statistics` | `CalculateStatisticsAsync` |

## MCP tools

| Tool | Read-only | Service method |
|------|-----------|----------------|
| `matchmaker_list` | Yes | `ListAsync` |
| `matchmaker_find` | Yes | `FindAsync` |
| `matchmaker_create` | No | `CreateAsync` |
| `matchmaker_calculate_statistics` | Yes | `CalculateStatisticsAsync` |
