# 04 - Preferences

**Group:** Identity & Member
**Main entity:** `PartnerPreference`
**REST route:** `/api/preferences`
**MCP tool prefix:** `preferences_`

## Responsibility

Partner preferences: age, height, religion/caste, location, education, income. Feeds hard filters in the Matching Engine.

Detailed requirements: [REQUIREMENTS.md](REQUIREMENTS.md)

## Projects

| Project | Contains | References |
|---------|----------|------------|
| `Matrimony.Preferences.Domain` | `Entities/`, `Enums/`, `Repositories/` (repository interfaces) | SharedKernel |
| `Matrimony.Preferences.Models` | `ValueObjects/` used by business logic | none |
| `Matrimony.Preferences.DTOs` | `Responses/` (and later `Requests/`) returned to callers | none |
| `Matrimony.Preferences.BusinessLogicServices` | `Interfaces/`, `Services/`, `Mappers/`, `PreferencesBusinessLogicRegistration` | Domain, Models, DTOs |
| `Matrimony.Preferences.Infrastructure` | `Persistence/PreferencesDbContext` (schema `preference`, table `PartnerPreferences`), `Persistence/Configurations/`, `Persistence/Migrations/`, `Repositories/` (EF Core, SQL Server), `PreferencesInfrastructureRegistration` | Domain, DataLayer |
| `Matrimony.Preferences.Api` | `Endpoints/`, `PreferencesApiRegistration` | BusinessLogicServices, DTOs, Infrastructure |
| `Matrimony.Preferences.Mcp` | `Tools/`, `PreferencesMcpRegistration` | BusinessLogicServices, DTOs, Infrastructure |

## REST endpoints

| Method | Route | Service method |
|--------|-------|----------------|
| GET | `/api/preferences` | `ListAsync` |
| GET | `/api/preferences/{id}` | `FindAsync` |
| POST | `/api/preferences` | `CreateAsync` |
| GET | `/api/preferences/statistics` | `CalculateStatisticsAsync` |

## MCP tools

| Tool | Read-only | Service method |
|------|-----------|----------------|
| `preferences_list` | Yes | `ListAsync` |
| `preferences_find` | Yes | `FindAsync` |
| `preferences_create` | No | `CreateAsync` |
| `preferences_calculate_statistics` | Yes | `CalculateStatisticsAsync` |
