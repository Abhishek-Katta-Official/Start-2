# 03 - Profile

**Group:** Identity & Member
**Main entity:** `MemberProfile`
**REST route:** `/api/profiles`
**MCP tool prefix:** `profile_`

## Responsibility

Biodata: personal, family, education, career, lifestyle, photos and horoscope details (flexible fields stored as SQL Server JSON columns).

Detailed requirements: [REQUIREMENTS.md](REQUIREMENTS.md)

## Projects

| Project | Contains | References |
|---------|----------|------------|
| `Matrimony.Profile.Domain` | `Entities/`, `Enums/`, `Repositories/` (repository interfaces) | SharedKernel |
| `Matrimony.Profile.Models` | `ValueObjects/` used by business logic | none |
| `Matrimony.Profile.DTOs` | `Responses/` (and later `Requests/`) returned to callers | none |
| `Matrimony.Profile.BusinessLogicServices` | `Interfaces/`, `Services/`, `Mappers/`, `ProfileBusinessLogicRegistration` | Domain, Models, DTOs |
| `Matrimony.Profile.Infrastructure` | `Persistence/ProfileDbContext` (schema `profile`, table `MemberProfiles`), `Persistence/Configurations/`, `Persistence/Migrations/`, `Repositories/` (EF Core, SQL Server), `ProfileInfrastructureRegistration` | Domain, DataLayer |
| `Matrimony.Profile.Api` | `Endpoints/`, `ProfileApiRegistration` | BusinessLogicServices, DTOs, Infrastructure |
| `Matrimony.Profile.Mcp` | `Tools/`, `ProfileMcpRegistration` | BusinessLogicServices, DTOs, Infrastructure |

## REST endpoints

| Method | Route | Service method |
|--------|-------|----------------|
| GET | `/api/profiles` | `ListAsync` |
| GET | `/api/profiles/{id}` | `FindAsync` |
| POST | `/api/profiles` | `CreateAsync` |
| GET | `/api/profiles/statistics` | `CalculateStatisticsAsync` |

## MCP tools

| Tool | Read-only | Service method |
|------|-----------|----------------|
| `profile_list` | Yes | `ListAsync` |
| `profile_find` | Yes | `FindAsync` |
| `profile_create` | No | `CreateAsync` |
| `profile_calculate_statistics` | Yes | `CalculateStatisticsAsync` |
