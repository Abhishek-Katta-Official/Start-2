# 06 - Matching

**Group:** Discovery & Matching
**Main entity:** `MatchCandidate`
**REST route:** `/api/matching`
**MCP tool prefix:** `matching_`

## Responsibility

Match Engine: hard filters, compatibility score, horoscope match and matchmaker override. Produces personalized recommendations.

Detailed requirements: [REQUIREMENTS.md](REQUIREMENTS.md)

## Projects

| Project | Contains | References |
|---------|----------|------------|
| `Matrimony.Matching.Domain` | `Entities/`, `Enums/`, `Repositories/` (repository interfaces) | SharedKernel |
| `Matrimony.Matching.Models` | `ValueObjects/` used by business logic | none |
| `Matrimony.Matching.DTOs` | `Responses/` (and later `Requests/`) returned to callers | none |
| `Matrimony.Matching.BusinessLogicServices` | `Interfaces/`, `Services/`, `Mappers/`, `MatchingBusinessLogicRegistration` | Domain, Models, DTOs |
| `Matrimony.Matching.Infrastructure` | `Persistence/MatchingDbContext` (schema `matching`, table `MatchCandidates`), `Persistence/Configurations/`, `Persistence/Migrations/`, `Repositories/` (EF Core, SQL Server), `MatchingInfrastructureRegistration` | Domain, DataLayer |
| `Matrimony.Matching.Api` | `Endpoints/`, `MatchingApiRegistration` | BusinessLogicServices, DTOs, Infrastructure |
| `Matrimony.Matching.Mcp` | `Tools/`, `MatchingMcpRegistration` | BusinessLogicServices, DTOs, Infrastructure |

## REST endpoints

| Method | Route | Service method |
|--------|-------|----------------|
| GET | `/api/matching` | `ListAsync` |
| GET | `/api/matching/{id}` | `FindAsync` |
| POST | `/api/matching` | `CreateAsync` |
| GET | `/api/matching/statistics` | `CalculateStatisticsAsync` |

## MCP tools

| Tool | Read-only | Service method |
|------|-----------|----------------|
| `matching_list` | Yes | `ListAsync` |
| `matching_find` | Yes | `FindAsync` |
| `matching_create` | No | `CreateAsync` |
| `matching_calculate_statistics` | Yes | `CalculateStatisticsAsync` |
