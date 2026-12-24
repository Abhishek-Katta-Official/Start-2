# 11 - Branch

**Group:** Bureau Network
**Main entity:** `BureauBranch`
**REST route:** `/api/branches`
**MCP tool prefix:** `branch_`

## Responsibility

Physical/local branches of a bureau tenant that members choose in the assisted path.

Detailed requirements: [REQUIREMENTS.md](REQUIREMENTS.md)

## Projects

| Project | Contains | References |
|---------|----------|------------|
| `Matrimony.Branch.Domain` | `Entities/`, `Enums/`, `Repositories/` (repository interfaces) | SharedKernel |
| `Matrimony.Branch.Models` | `ValueObjects/` used by business logic | none |
| `Matrimony.Branch.DTOs` | `Responses/` (and later `Requests/`) returned to callers | none |
| `Matrimony.Branch.BusinessLogicServices` | `Interfaces/`, `Services/`, `Mappers/`, `BranchBusinessLogicRegistration` | Domain, Models, DTOs |
| `Matrimony.Branch.Infrastructure` | `Persistence/BranchDbContext` (schema `tenant`, table `BureauBranches`), `Persistence/Configurations/`, `Persistence/Migrations/`, `Repositories/` (EF Core, SQL Server), `BranchInfrastructureRegistration` | Domain, DataLayer |
| `Matrimony.Branch.Api` | `Endpoints/`, `BranchApiRegistration` | BusinessLogicServices, DTOs, Infrastructure |
| `Matrimony.Branch.Mcp` | `Tools/`, `BranchMcpRegistration` | BusinessLogicServices, DTOs, Infrastructure |

## REST endpoints

| Route | Controller | Who |
|-------|-----------|-----|
| `GET /api/branches`, `GET /api/branches/{id}` | `BranchController` | Signed in: open branches with hours |
| `/api/branches/desk` and `/desk/{id}`, `/hours`, `/activate`, `/suspend`, `/close` | `BranchDeskController` | Staff with `BRANCH.*` in scope |
| `/api/branches/transfers`, `/{id}/accept`, `/decline`, `/cancel` | `BranchTransferController` | Staff with `BRANCH.MEMBER.TRANSFER.*` |
| `/api/branches/transfers/mine`, `/{id}/refuse` | `MyBranchTransferController` | The member, or a relative with communication access |

## MCP tools

`branch_list`, `branch_find` and `branch_calculate_statistics`, all read-only. Write tools stay off until the MCP host has authentication.
