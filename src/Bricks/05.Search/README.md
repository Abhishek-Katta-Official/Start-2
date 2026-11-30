# 05 - Search

**Group:** Discovery & Matching
**Main entity:** `SavedSearch`
**REST route:** `/api/search`
**MCP tool prefix:** `search_`

## Responsibility

Self-service search and filter over profiles, saved searches, and the matchmaker's database search for the assisted path.

Detailed requirements: [REQUIREMENTS.md](REQUIREMENTS.md)

## Projects

| Project | Contains | References |
|---------|----------|------------|
| `Matrimony.Search.Domain` | `Entities/`, `Enums/`, `Repositories/` (repository interfaces) | SharedKernel |
| `Matrimony.Search.Models` | `ValueObjects/` used by business logic | none |
| `Matrimony.Search.DTOs` | `Responses/` (and later `Requests/`) returned to callers | none |
| `Matrimony.Search.BusinessLogicServices` | `Interfaces/`, `Services/`, `Mappers/`, `SearchBusinessLogicRegistration` | Domain, Models, DTOs |
| `Matrimony.Search.Infrastructure` | `Persistence/SearchDbContext` (schema `search`, table `SavedSearches`), `Persistence/Configurations/`, `Persistence/Migrations/`, `Repositories/` (EF Core, SQL Server), `SearchInfrastructureRegistration` | Domain, DataLayer |
| `Matrimony.Search.Api` | `Endpoints/`, `SearchApiRegistration` | BusinessLogicServices, DTOs, Infrastructure |
| `Matrimony.Search.Mcp` | `Tools/`, `SearchMcpRegistration` | BusinessLogicServices, DTOs, Infrastructure |

## REST endpoints

| Method | Route | Service method |
|--------|-------|----------------|
| GET | `/api/search` | `ListAsync` |
| GET | `/api/search/{id}` | `FindAsync` |
| POST | `/api/search` | `CreateAsync` |
| GET | `/api/search/statistics` | `CalculateStatisticsAsync` |

## MCP tools

| Tool | Read-only | Service method |
|------|-----------|----------------|
| `search_list` | Yes | `ListAsync` |
| `search_find` | Yes | `FindAsync` |
| `search_create` | No | `CreateAsync` |
| `search_calculate_statistics` | Yes | `CalculateStatisticsAsync` |
