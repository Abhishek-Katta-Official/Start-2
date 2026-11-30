# 02 - Member

**Group:** Identity & Member
**Main entity:** `MemberAccount`
**REST route:** `/api/members`
**MCP tool prefix:** `member_`

## Responsibility

The member account record: lifecycle status (active, paused, married, deleted), ownership (self, parent, sibling) and tenant affiliation.

Detailed requirements: [REQUIREMENTS.md](REQUIREMENTS.md)

## Projects

| Project | Contains | References |
|---------|----------|------------|
| `Matrimony.Member.Domain` | `Entities/`, `Enums/`, `Repositories/` (repository interfaces) | SharedKernel |
| `Matrimony.Member.Models` | `ValueObjects/` used by business logic | none |
| `Matrimony.Member.DTOs` | `Responses/` (and later `Requests/`) returned to callers | none |
| `Matrimony.Member.BusinessLogicServices` | `Interfaces/`, `Services/`, `Mappers/`, `MemberBusinessLogicRegistration` | Domain, Models, DTOs |
| `Matrimony.Member.Infrastructure` | `Persistence/MemberDbContext` (schema `member`, table `MemberAccounts`), `Persistence/Configurations/`, `Persistence/Migrations/`, `Repositories/` (EF Core, SQL Server), `MemberInfrastructureRegistration` | Domain, DataLayer |
| `Matrimony.Member.Api` | `Endpoints/`, `MemberApiRegistration` | BusinessLogicServices, DTOs, Infrastructure |
| `Matrimony.Member.Mcp` | `Tools/`, `MemberMcpRegistration` | BusinessLogicServices, DTOs, Infrastructure |

## REST endpoints

| Method | Route | Service method |
|--------|-------|----------------|
| GET | `/api/members` | `ListAsync` |
| GET | `/api/members/{id}` | `FindAsync` |
| POST | `/api/members` | `CreateAsync` |
| GET | `/api/members/statistics` | `CalculateStatisticsAsync` |

## MCP tools

| Tool | Read-only | Service method |
|------|-----------|----------------|
| `member_list` | Yes | `ListAsync` |
| `member_find` | Yes | `FindAsync` |
| `member_create` | No | `CreateAsync` |
| `member_calculate_statistics` | Yes | `CalculateStatisticsAsync` |
