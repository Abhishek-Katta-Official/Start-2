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

| Method | Route | Service method |
|--------|-------|----------------|
| GET | `/api/branches` | `ListAsync` |
| GET | `/api/branches/{id}` | `FindAsync` |
| POST | `/api/branches` | `CreateAsync` |
| GET | `/api/branches/statistics` | `CalculateStatisticsAsync` |

## MCP tools

| Tool | Read-only | Service method |
|------|-----------|----------------|
| `branch_list` | Yes | `ListAsync` |
| `branch_find` | Yes | `FindAsync` |
| `branch_create` | No | `CreateAsync` |
| `branch_calculate_statistics` | Yes | `CalculateStatisticsAsync` |
