# Branch brick: gaps

This file compares "11. Branch" ([docs/specs/11-branch.md](../specs/11-branch.md), baseline [00-platform-baseline.md](../specs/00-platform-baseline.md)) with the code in `src/Bricks/11.Branch`.

After cycle 5 the record, lifecycle, opening hours, moves, history, permissions and the staff and member screens are built. Settings that inherit (BR-06), assignment types (BR-04), distance and performance are not.

Last reviewed: 2026-12-24.

## Decisions taken

The binding list is D1 to D11 in [cycle-5.md](../process/cycles/cycle-5.md). Differences from the spec:

| # | Decision | What the code does |
|---|----------|--------------------|
| 1 | Stack and routes | .NET 10, SQL Server, `/api/branches/...` without a version, codes `branch.<reason>`, Expo portals. |
| 2 | Entity name | The spec's `Branch` is `BureauBranch`, because an entity can't share the brick's name. |
| 3 | Schema | `tenant`, shared with the Tenant brick; each has its own migration history table. Accepted exception. |
| 4 | Staff | No `BranchUser`. Identity's branch roles and tenant access are the only source; Branch reads them (`IBranchStaffReader`). |
| 5 | Members | No `BranchMemberAssignment`. Member keeps the placement and its history; Branch owns the request and calls `IMemberBranchMover`. |
| 6 | Statuses | Draft, Active, Suspended, Closed. The spec's Inactive is Suspended. |
| 7 | Moves | The member can refuse, which the spec does not ask for. |

## Acceptance criteria

| ID | Criterion | Status |
|----|-----------|--------|
| BR-001 | Unique branch code per tenant | Done |
| BR-002 | Branch requires a valid tenant | Done |
| BR-003 | Can't activate under a suspended tenant | Done |
| BR-004 | Branch user must be a tenant user | Partial: Identity gives a role without asking Branch whether the branch is closed |
| BR-005 | Unassigned branch access denied | Done |
| BR-006 | Member assignment validates tenant | Done (Member) |
| BR-007 | No duplicate active primary assignment | Done (Member) |
| BR-008 | Transfer approval checks authority | Done |
| BR-009 | Transfer completion is atomic | Done: two saves, finished exactly once by the hourly job after an interruption |
| BR-010 | MemberId and Profile preserved | Done, unit-tested |
| BR-011 | Transfer history retained | Done |
| BR-012 | Branch closure resolves open work | Done: closing is refused until the branch is empty |
| BR-013 | Configuration can't weaken guardrails | Missing in Branch; guardrails exist in Profile, Preferences and Search settings |
| BR-014 | Hours respect time zone | Done |
| BR-015 | Cross-tenant access denied | Done in the services and unit-tested; branch scope is also tested in the browser suite |

## Open gaps

| Priority | Gap | Story |
|----------|-----|-------|
| P1 | Closing a full branch means moving members one by one; there is no bulk move | BR-02, BR-05 |
| P1 | A branch that is being closed at the same instant as a member joins can end up closed with one member | BR-02 |
| P1 | Supervisors get no notification of a new move; they see the number on the Branches screen | BR-09 |
| P2 | Settings that a branch inherits from its bureau, with draft and publish | BR-06, BR-013 |
| P2 | Home, servicing and registration assignments at the same time | BR-04 |
| P2 | Finding a branch by distance, directions and booking a visit | BR-13 |
| P2 | A suspended bureau hides its branches, but the branches keep their own status | BR-10 |
| P2 | Branch lists show at most 200 moves without paging | BR-09 |
| P2 | Performance per branch, from Reporting | BR-08 |
| P2 | Branch screens in the Metadata Portal; platform staff use the Data Entry Portal | BR-08 |
| P2 | Write tools in MCP stay off until the MCP host has authentication | BR-10 |
