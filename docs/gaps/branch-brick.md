# Branch brick: gaps

This file compares "11. Branch" ([docs/specs/11-branch.md](../specs/11-branch.md), baseline [00-platform-baseline.md](../specs/00-platform-baseline.md)) and the brick's [REQUIREMENTS.md](../../src/Bricks/11.Branch/REQUIREMENTS.md) with the code in `src/Bricks/11.Branch`. The spec's stories are BR-01 to BR-12 (acceptance criteria BR-001 to BR-015). Only a read-only branch directory exists today; every spec phase is open.

Last reviewed: 2026-12-05.

## Decisions taken

These are the project adaptations that apply to this brick. They are not implemented yet and will be recorded here as each one is built.

| # | Decision | What the code does / will do |
|---|----------|------------------------------|
| 1 | Routes | The spec uses `/api/v1/branches`. The project uses `/api/branches` (already mapped in `Matrimony.Branch.Api/Endpoints/BranchEndpoints.cs`). |
| 2 | Platform | .NET 10, EF Core on SQL Server, Expo portals instead of React web, error codes `branch.<reason>` through `BusinessRuleException` (none exist yet). |
| 3 | Entity name | The spec's `Branch` is `BureauBranch`, because an entity can't share the brick's name. |
| 4 | Schema | `BranchDbContext.SchemaName` is `tenant`, the same schema as `TenantDbContext`. Each context has its own history table (`__BranchDbContextMigrations`, from `BrickSqlServerOptions`), so migrations don't collide, but this breaks the "one schema per brick" rule. Decide whether to move to a `branch` schema (a new migration that moves the table) or record this as an accepted exception. |
| 5 | Member placement | Member already owns the member's branch placement (`MemberAccount.BranchId`, `member.MemberBranchHistory`) and a one-step transfer. See "Overlap with Member" below; the spec's `BranchMemberAssignment` and `BranchTransfer` must be reconciled with it, not duplicated. |

## Built

- `BureauBranch` (`Domain/Entities/BureauBranch.cs`): `TenantId`, `Name`, `City`, `Address`, `PhoneNumber`, `Status` (`Pending`/`Active`/`Archived`, stored as a string), audit and soft-delete from `AuditableEntity`, `ITenantScoped`. It has `Activate()` and `Archive()` methods, but nothing calls them.
- Table `tenant.BureauBranches` (migrations `InitialCreate`, `JourneyPhases1And2`), seeded with Hyderabad, Karimnagar and Bengaluru (`Persistence/Seeds/BureauBranchSeed.cs`).
- REST (`Api/Endpoints/BranchEndpoints.cs`): `GET /api/branches` (active branches of every tenant), `GET /api/branches/{id}` (any status), `GET /api/branches/statistics` (total, active and archived counts).
- MCP (`Mcp/Tools/BranchTools.cs`): `branch_list`, `branch_find`, `branch_calculate_statistics`, all read-only.
- SharedKernel contract `IBranchDirectory.FindTenantOfActiveBranchAsync`, implemented by `BusinessLogicServices/Services/BranchDirectory.cs`. Member uses it (`MemberBureauWriter`, `TenantScopeGuard`, `MemberBureauSync`) to check that a branch is active and belongs to the member's tenant.
- Frontend: `bureauApi.listBranches` and the `Branch` type in `@matrimony/api-client`. The Public Portal Bureau screen chooses a branch (`components/bureau/BranchStep.tsx`, `hooks/useBranchSelection.ts`). The Data Entry Portal uses branches in walk-in registration and the membership filters (`hooks/useBureauDirectory.ts`). The Metadata Portal Tenants screen shows a branch statistics card (`app/tenants.tsx`). The shared `MemberBureauPanel` (packages/ui) shows branch history and a same-tenant branch transfer, through Member's endpoints.

## Overlap with Member, Identity and Matchmaker

| Concept in the spec | Where it lives today | Note |
|---------------------|----------------------|------|
| `BranchMemberAssignment` (home branch) | Member: `MemberAccount.BranchId` plus `MemberBranchHistory` (`AssignedOn`, `UnassignedOn`, `AssignmentReason` Initial/Transfer/Reassignment, `AssignedByUserId`, `Remarks`), endpoints `GET/POST /api/members/{memberId}/branches` | One current branch per tenant membership; `SameBranch` is rejected. There is no `AssignmentType` (HOME/SERVICING/REGISTRATION), no `IsPrimary` or effective dates, and only one branch at a time. |
| `BranchTransfer` workflow | Member: `MemberTransferWriter.TransferBranchAsync`, `POST /api/members/{memberId}/branches/transfer`, permission `MEMBER.BRANCH.TRANSFER`, event `MemberBranchTransferred` | The transfer is immediate. There is no request, approval, rejection or cancellation, no destination acceptance, and no open-work check. It keeps the `MemberId`, so BR-010 holds for this path. |
| `BranchUser` (staff) | Identity: branch-scoped `UserRoleAssignment` and `UserTenantAccess.BranchId`, read through `IStaffScopeReader` / `StaffScope.CoversBranch`; Matchmaker: `MatchmakerStaff.BranchId` | Staff-to-branch membership exists in two other bricks, and Branch has none. Identity doesn't check that the branch exists or is active. |
| Branch-level configuration | Profile, Preferences and Search field settings at Branch scope, each with guardrails (`ProfileFieldGuardrails`, `PreferenceFieldGuardrails`, `SearchFieldGuardrails`) | These are per-brick overrides. Branch has no `BranchConfiguration` of its own. |

Recommended direction: Branch becomes the source of truth for branch lifecycle, staff membership and the transfer workflow (request, approve, complete). Member stays the owner of the member record and its placement history, and applies the completed transfer through a SharedKernel contract (for example `IMemberBranchPlacement`) or by subscribing to `MemberBranchTransferred` from Branch. Member's direct transfer endpoint should then go through the Branch workflow, or be limited to tenants whose policy needs no approval. Decide this with the Member brick before BR-04 and BR-05.

## Coverage by spec section

| Section | Status | Evidence / gap |
|---------|--------|----------------|
| 11.2 `Branch` entity | Partial | `BureauBranch` has id, tenant, name, address, phone and status. It is missing `BranchCode`, `Description`, `BranchType`, structured address, `CountryCode`, coordinates, `Email`, `TimeZoneId`, `IsHeadOffice`, `OpenedAtUtc`, `ClosedAtUtc` and `RowVersion`. Its statuses (Pending/Active/Archived) don't match the spec's DRAFT/ACTIVE/INACTIVE/SUSPENDED/CLOSED. |
| 11.2 `BranchUser` | Missing | Staff membership lives in Identity and Matchmaker (see above). |
| 11.2 `BranchMemberAssignment` | Missing in Branch | Partly covered by Member's `MemberBranchHistory`. |
| 11.2 `BranchTransfer` | Missing | Member's immediate transfer only. |
| 11.2 `BranchConfiguration` | Missing | — |
| 11.2 `BranchOperatingHours` | Missing | No hours, time zone or overnight support (also FR-11-01, US-11-02). |
| 11.2 `BranchStatusHistory`, `BranchAudit` | Missing | No history or audit; no outbox. |
| 11.3 Rules | Missing | No rule classes and no `Domain/Rules` folder. The only enforced rules are in Member: the branch must be active and in the member's tenant. |
| 11.4 Transfer workflow (steps 1-10) | Missing in Branch | Member covers steps 2, 3, 8 (close the prior assignment and add a new one in one save) and 9 (event) without approval. |
| 11.5 Configuration inheritance | Missing | — |
| 11.6 APIs | Partial | Only `GET /`, `GET /{id}` and `GET /statistics` exist. `POST /`, `PUT /{id}`, the lifecycle endpoints, users, members, transfers, operating hours, configuration and audit are missing. |
| 11.7 Frontend | Partial | There is a branch picker in the Public Portal and pickers in the Data Entry Portal, and a statistics card in the Metadata Portal. There are no directory/details, staff, assignment, transfer queue, hours, configuration or performance screens. |
| 11.7 Permissions | Missing | There are no `BRANCH.*` permissions in `Identity.Domain/Catalogue/PermissionCatalogue.cs`. Only `MEMBER.BRANCH.ASSIGN` and `MEMBER.BRANCH.TRANSFER` exist (Member). |
| Events (baseline C) | Missing | No `BranchCreated`, `BranchActivated` or `BranchClosed`. `MemberBranchTransferred` is published by Member, not Branch. Branch doesn't consume `TenantSuspended`, and Tenant has no Suspended status yet (`BureauTenantStatus` is Pending/Active/Archived). |
| Tests | Missing | There is no `tests/Matrimony.Branch.Tests`. |

## Acceptance criteria

| ID | Criterion | Status | Evidence / gap |
|----|-----------|--------|----------------|
| BR-001 | Unique branch code per tenant | Missing | No `BranchCode` column and no unique index. |
| BR-002 | Branch requires a valid tenant | Missing | `TenantId` is a plain column; branches can't be created, and nothing checks `ITenantDirectory`. |
| BR-003 | Can't activate under a suspended tenant | Missing | No activation endpoint, and Tenant has no Suspended status. |
| BR-004 | Branch user must be a tenant user | Missing | No `BranchUser`. Identity assigns branch-scoped roles without asking Branch. |
| BR-005 | Unassigned branch access denied | Missing | Branch endpoints have no `RequireAuthorization`. `GET /{id}` and `/statistics` are anonymous and cross-tenant. Member enforces this for its own branch endpoints (`StaffScope.CoversBranch`). |
| BR-006 | Member assignment validates tenant | Partial (Member) | `MemberBureauWriter.EnsureBranchInTenantAsync` uses `IBranchDirectory`. |
| BR-007 | No duplicate active primary assignment | Partial (Member) | One current `MemberBranchHistory` per tenant membership; `RecordErrors.SameBranch`. |
| BR-008 | Transfer approval checks authority | Missing | No approval step. |
| BR-009 | Transfer completion is atomic | Partial (Member) | Unassign and assign happen in one Member save, but there is no `BranchTransfer` record. |
| BR-010 | MemberId and Profile preserved | Partial (Member) | Member's transfer keeps `MemberId`; there are no tests. |
| BR-011 | Transfer history retained | Partial (Member) | `MemberBranchHistory` rows are closed, not deleted. Transfer requests aren't recorded. |
| BR-012 | Branch closure resolves open work | Missing | `Archive()` is unused. Archiving a branch would leave members with `MemberAccount.BranchId` pointing at it, and leave staff and matchmakers attached. |
| BR-013 | Configuration can't weaken guardrails | Missing in Branch | Guardrails exist only in Profile, Preferences and Search field settings. |
| BR-014 | Hours respect time zone | Missing | — |
| BR-015 | Cross-tenant access denied | Missing | No tenant check on Branch endpoints, and `PlatformTenantContext` is a placeholder (JP7-06). |

## Gaps

### P0: foundations, security and the model

| Area | Status | Gap | Story / acceptance |
|------|--------|-----|--------------------|
| Authorization | Missing | Every Branch endpoint is anonymous. Add `BRANCH.*` permissions to Identity's catalogue and role seeds (an additive change in Identity, owned by that brick), protect every endpoint, and check the tenant and branch scope through `IStaffScopeReader`. Keep only a public, minimal branch-finder list anonymous. | BR-11, BR-005, BR-015 |
| Branch model | Partial | Add `BranchCode` (unique per tenant), `BranchType`, `Description`, structured address, `CountryCode`, `Email`, `TimeZoneId`, `IsHeadOffice`, opened and closed dates, and `RowVersion`. Replace the statuses with Draft/Active/Inactive/Suspended/Closed and backfill: `Pending` → `Draft`, `Archived` → `Closed`, seeds get codes `HYD`, `KNR`, `BLR` and time zone `Asia/Kolkata`. | BR-01, BR-001 |
| Create, update and lifecycle | Missing | `POST /`, `PUT /{id}`, `activate`, `deactivate`, `suspend` and `close`, with `Domain/Rules` (`BranchLifecycle`: allowed transitions, at most one active head office, tenant must be active through `ITenantDirectory`). The README already lists `POST /api/branches` and `branch_create`, but neither exists. | BR-02, BR-002, BR-003 |
| History and outbox | Missing | Append-only `BranchStatusHistory` and `BranchAudit`, and `BranchOutboxMessages` saved in the same save, publishing `BranchCreated`, `BranchActivated` and `BranchClosed`. | BR-01, BR-11 |
| Staff assignment | Missing | `BranchUser` (`IsPrimaryBranch`, status, assigned and removed dates). `GET/POST /{id}/users` and `DELETE /{id}/users/{userId}`. The user must be an active tenant user, which needs a new SharedKernel contract implemented by Identity or Tenant. Decide whether Identity's branch-scoped access is derived from `BranchUser` or the other way round. | BR-03, BR-004 |
| Ownership of the transfer workflow | Missing | Agree with Member who owns assignment and transfer (see Overlap). Without this, building `BranchMemberAssignment` creates a second source of truth beside `MemberBranchHistory`. | BR-04, BR-05 |
| Tests | Missing | Create `tests/Matrimony.Branch.Tests` with unit tests for every rule. | BR-12 |

### P1: workflows

| Area | Status | Gap | Story / acceptance |
|------|--------|-----|--------------------|
| Member assignment | Partial (Member) | `GET /{id}/members` and `POST /{id}/members/{memberId}/assign` with Home, Servicing and Registration assignment types, a single primary home branch, and multiple servicing branches when policy allows. Member data comes through `IMemberPlacementReader` and a new placement-write contract, never Member's tables. | BR-04, BR-006, BR-007 |
| Transfer workflow | Missing | `BranchTransfer` Requested → Approved/Rejected → Completed, plus Cancelled. Endpoints `POST /{id}/members/{memberId}/transfer` and `POST /transfers/{id}/approve`, `reject` and `complete`. Check that both branches are active and in the same tenant, check the member's status and open work, and check approval authority (`BRANCH.MEMBER.TRANSFER.APPROVE` plus scope). Completion must be atomic and idempotent, publish `MemberBranchTransferred`, and update Member, Matchmaker and CRM through events. | BR-05, BR-008, BR-009, BR-010, BR-011 |
| Branch closure | Missing | Closing requires that staff, members, open matchmaker tasks and CRM leads are reassigned first. Branch needs read contracts from Member, Matchmaker and CRM to count open work. | BR-02, BR-012, FR-11-04 |
| Tenant events | Missing | Consume `TenantSuspended` and `TenantClosed`, which suspend or close the tenant's branches. This depends on Tenant adding those statuses and events. | BR-10, BR-003 |
| Operating hours | Missing | `BranchOperatingHours` per weekday with an IANA time zone, overnight ranges (closes before it opens) and a holiday calendar reference. `GET/PUT /{id}/operating-hours`. Add a rule class with tests for overnight hours and time zones. | BR-07, BR-014, US-11-02 |
| Admin UI | Missing | Branch directory, details and edit, lifecycle actions, and a staff tab in the Metadata Portal (Tenants and Branches) and the Data Entry Portal. Add a `branchesApi` and `branchKeys` to `@matrimony/api-client`. | BR-08 |
| Transfer UI | Partial | `MemberBureauPanel` transfers immediately through Member. It needs a transfer request, a queue, approve and reject, and history. | BR-09 |

### P2: configuration, finder and reporting

| Area | Status | Gap | Story / acceptance |
|------|--------|-----|--------------------|
| Branch configuration | Missing | Versioned `BranchConfiguration` (typed JSON, effective date, draft and publish), resolved Platform → Tenant → Branch. It may set only allowed keys (hours, contact, permitted branding, local workflow options, assignment rules, local templates), with guardrails that refuse privacy, verification, settlement and security keys. `GET/PUT /{id}/configuration` and `POST /{id}/configuration/publish`. | BR-06, BR-013 |
| Audit endpoint | Missing | `GET /{id}/audit` (`BRANCH.AUDIT.VIEW`). | BR-11 |
| Branch finder | Partial | The Public Portal lists every active branch as chips matched by name. It has no tenant filter, no list by distance (needs protected coordinates) and no typed-city fallback. | US-11-01, NFR-11-01 |
| Performance summary | Missing | The only summary is the statistics card (counts). A per-branch summary should come from Reporting projections, not live queries across bricks. | BR-08 |
| MCP tools | Partial | Add write tools (`branch_create`, `branch_activate`, `branch_request_transfer` and the others) once the services exist. The MCP host has no authentication, so write tools must stay off until it does. | BR-10 |
| Isolation and integration tests | Missing | Tests for cross-tenant access, branch scope, and transfer concurrency and idempotency. | BR-12, BR-015 |
| REQUIREMENTS.md | Out of date | It still describes the Confluence v2 draft (`BranchStaff`, schema `tenant`, two business rules). Update `jira/plan/brickRequirements.json` to the BR stories and regenerate. | — |

## Risks in the current code

1. The README lists `POST /api/branches` (`CreateAsync`) and `branch_create`, but neither exists; `IBureauBranchRepository.AddAsync` is unused.
2. `GET /api/branches/{id}` and `/statistics` are anonymous, cross-tenant and return any status, which breaks baseline rule 7 (authorization on every operation) and BR-005 and BR-015.
3. There are two sources of truth for a member's branch. Member's `MemberAccount.BranchId` and `MemberBranchHistory`, which can transfer without approval, already exist, and the spec puts assignment and transfer in Branch.
4. There are three sources of staff-to-branch membership: Identity scoped roles and tenant access, `MatchmakerStaff.BranchId`, and the future `BranchUser`. None of them checks the branch's status.
5. Archiving a branch (if wired up) would leave members, staff and matchmakers pointing at it, because `IBranchDirectory` only answers for active branches and nothing reassigns them.
6. Branch and Tenant share the `tenant` schema.

## Suggested implementation order

1. Settle the ownership split with Member (assignments and transfers) and Identity (`BranchUser` and branch-scoped roles); add the SharedKernel contracts that need.
2. Add `BRANCH.*` permissions and protect the existing endpoints (BR-11, BR-005, BR-015).
3. Extend the model, statuses, history, audit and outbox, with a backfill migration and `Matrimony.Branch.Tests` (BR-01, BR-001).
4. Build create, update and the lifecycle with tenant checks (BR-02, BR-002, BR-003).
5. Build staff assignment (BR-03, BR-004).
6. Build operating hours with time zones (BR-07, BR-014).
7. Build member assignment and the transfer workflow, with completion applied to Member through a contract or event (BR-04, BR-05, BR-006 to BR-011).
8. Build closure with open-work disposition, and the `TenantSuspended` consumer (BR-012, BR-10).
9. Build the admin and transfer UI (BR-08, BR-09).
10. Build configuration inheritance and guardrails, the audit endpoint, the branch finder by distance, then isolation tests (BR-06, BR-013, BR-12).
