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
| POST | `/api/identity/users` (`MEMBER.RECORD.REGISTER`) | `UserAccountService.RegisterAsync` (walk-in member login) |

### Walk-in registration (ID-24)

`POST /api/identity/users` creates **member logins only** (`WalkInRegistrationRules`, checked before any lookup, so the error never reveals whether the phone number already has an account):

- a `roleCode` other than empty or `MEMBER` (any case) returns 400 `identity.walk_in_role_not_allowed`;
- a `tenantId` or `branchId` returns 400 `identity.walk_in_placement_not_allowed`. Placement comes from the staff scope in the Member brick (`POST /api/members`, `BureauAssisted`).

Staff accounts are created by registering the login, then `POST /api/identity/users/{userId}/roles` (`ROLE.ASSIGN`, `AssignmentGuard`). `RoleCode`, `TenantId` and `BranchId` stay on `RegisterUserRequest` for one release so old clients get a clear error.

## MCP tools

| Tool | Read-only | Service method |
|------|-----------|----------------|
| `identity_list` | Yes | `ListAsync` |
| `identity_find` | Yes | `FindAsync` |
| `identity_create` | No | `CreateAsync` |
| `identity_calculate_statistics` | Yes | `CalculateStatisticsAsync` |
