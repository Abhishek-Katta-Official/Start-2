# 12 - Matchmaker

**Group:** Bureau Network
**Main entity:** `MatchmakerStaff`
**REST route:** `/api/matchmakers`
**MCP tool prefix:** `matchmaker_`

## Responsibility

Who looks after a member, what that person may do in the member's name, the matches they propose, and a record of what was done. The rules come from [cycle 4](../../../docs/process/cycles/cycle-4.md).

Detailed requirements: [REQUIREMENTS.md](REQUIREMENTS.md)

## Projects

| Project | Contains | References |
|---------|----------|------------|
| `Matrimony.Matchmaker.Domain` | `Entities/`, `Enums/`, `Repositories/` (repository interfaces) | SharedKernel |
| `Matrimony.Matchmaker.Models` | `ValueObjects/` used by business logic | none |
| `Matrimony.Matchmaker.DTOs` | `Responses/` (and later `Requests/`) returned to callers | none |
| `Matrimony.Matchmaker.BusinessLogicServices` | `Interfaces/`, `Services/`, `Mappers/`, `MatchmakerBusinessLogicRegistration` | Domain, Models, DTOs |
| `Matrimony.Matchmaker.Infrastructure` | `Persistence/MatchmakerDbContext` (schema `matchmaker`; the migration history table stays in schema `crm`), `Persistence/Configurations/`, `Persistence/Migrations/`, `Repositories/` (EF Core, SQL Server), `MatchmakerInfrastructureRegistration` | Domain, DataLayer |
| `Matrimony.Matchmaker.Api` | `Controllers/`, `MatchmakerApiRegistration` | BusinessLogicServices, DTOs, Infrastructure |
| `Matrimony.Matchmaker.Mcp` | `Tools/`, `MatchmakerMcpRegistration` | BusinessLogicServices, DTOs, Infrastructure |

## Rules

- One active assignment per member. A new one ends the old one, its permission and its open proposals, and history stays.
- A matchmaker has a caseload limit (default 100). Every new member touches the matchmaker's row, so parallel choices cannot pass the limit.
- Nothing is allowed by default. The member, or a relative with communication access, allows `interest.send`, `interest.answer` or `shortlist.manage` for 30, 90 or 180 days. The assigned matchmaker may record a permission given in person or by phone, unless the member withdrew the last one.
- The permission is read from the database on every action. It stops when withdrawn or run out, when the assignment ends, when the matchmaker is archived, or when the membership is stopped.
- The assigned matchmaker can never use the member's side, even when linked to the member.
- A proposal is open for 14 days and never reaches the candidate. A candidate who is no longer published or visible is shown as "This profile is not available".

## REST endpoints

| Method | Route | Who |
|--------|-------|-----|
| GET | `/api/matchmakers`, `/{id}` | Signed in |
| GET | `/api/matchmakers/me`, `/statistics` | Staff |
| GET | `/api/matchmakers/my-service`, `/members/{memberUserId}/service` | The member, or a relative with communication access |
| PUT, DELETE | `.../permission` | Same |
| POST | `.../change-request`, `.../proposals/{proposalId}/answer` | Same |
| GET | `/api/matchmakers/desk/members?scope=mine\|all`, `/desk/members/{memberUserId}` | Assigned matchmaker, or supervisor in scope |
| POST | `/desk/members/{memberUserId}/permission` | Assigned matchmaker |
| POST | `/desk/members/{memberUserId}/permission/withdraw` | Assigned matchmaker or supervisor |
| POST | `/desk/members/{memberUserId}/proposals`, `/proposals/{proposalId}/withdraw` | Assigned matchmaker |
| POST | `/desk/members/{memberUserId}/assignment` | Supervisor in scope |
| GET, PUT | `/desk/workload`, `/desk/workload/{matchmakerId}` | Supervisor in scope |

## Contracts and events

| Contract (SharedKernel `Matchmaking/`) | Used by |
|----------------------------------------|---------|
| `IMatchmakerDelegationReader` | Interest, Shortlist |
| `IMatchmakerAssigner`, `IMatchmakerDirectory` | Member |

Events are saved in `MatchmakerOutboxMessages` with the change and go to `IMatchmakerEventSubscriber`. The brick listens to Interest, Shortlist and Member events.

Jobs: import of members who already had a matchmaker (at start), outbox sweep (minute 7), expiry of proposals and permissions (minute 52).

## MCP tools

| Tool | Read-only |
|------|-----------|
| `matchmaker_list` | Yes |
| `matchmaker_find` | Yes |
| `matchmaker_calculate_statistics` | Yes |

Unit tests: `tests/Matrimony.Matchmaker.Tests`.
