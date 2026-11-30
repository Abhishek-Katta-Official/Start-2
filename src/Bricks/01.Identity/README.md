# 01 - Identity

**Group:** Identity & Member
**Main entity:** `UserAccount`
**REST route:** `/api/identity`
**MCP tool prefix:** `identity_`

## Responsibility

Registration, login, JWT issuance, roles (Member, Matchmaker, Admin), password reset and external logins.

Detailed requirements: [REQUIREMENTS.md](REQUIREMENTS.md)

## Projects

| Project | Contains | References |
|---------|----------|------------|
| `Matrimony.Identity.Domain` | `Entities/`, `Enums/`, `Repositories/` (repository interfaces) | SharedKernel |
| `Matrimony.Identity.Models` | `ValueObjects/` used by business logic | none |
| `Matrimony.Identity.DTOs` | `Responses/` (and later `Requests/`) returned to callers | none |
| `Matrimony.Identity.BusinessLogicServices` | `Interfaces/`, `Services/`, `Mappers/`, `IdentityBusinessLogicRegistration` | Domain, Models, DTOs |
| `Matrimony.Identity.Infrastructure` | `Persistence/IdentityDbContext` (schema `identity`, table `UserAccounts`), `Persistence/Configurations/`, `Persistence/Migrations/`, `Repositories/` (EF Core, SQL Server), `IdentityInfrastructureRegistration` | Domain, DataLayer |
| `Matrimony.Identity.Api` | `Endpoints/`, `IdentityApiRegistration` | BusinessLogicServices, DTOs, Infrastructure |
| `Matrimony.Identity.Mcp` | `Tools/`, `IdentityMcpRegistration` | BusinessLogicServices, DTOs, Infrastructure |

## REST endpoints

| Method | Route | Service method |
|--------|-------|----------------|
| GET | `/api/identity` | `ListAsync` |
| GET | `/api/identity/{id}` | `FindAsync` |
| POST | `/api/identity` | `CreateAsync` |
| GET | `/api/identity/statistics` | `CalculateStatisticsAsync` |

## MCP tools

| Tool | Read-only | Service method |
|------|-----------|----------------|
| `identity_list` | Yes | `ListAsync` |
| `identity_find` | Yes | `FindAsync` |
| `identity_create` | No | `CreateAsync` |
| `identity_calculate_statistics` | Yes | `CalculateStatisticsAsync` |
