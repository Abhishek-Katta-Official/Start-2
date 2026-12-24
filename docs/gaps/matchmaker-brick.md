# Matchmaker brick: gaps

This file compares "12. Matchmaker" ([docs/specs/12-matchmaker.md](../specs/12-matchmaker.md), baseline [00-platform-baseline.md](../specs/00-platform-baseline.md)) with the code in `src/Bricks/12.Matchmaker`.

After cycle 4 the server side of MM-02, MM-03, MM-07, MM-08, MM-11 and MM-15 is built. MM-01, MM-04 and MM-14 are partly built. The screens (MM-04, MM-12, MM-13) are separate work in the portals. MM-10 is not built.

Last reviewed: 2026-12-24.

## Decisions taken

The binding list is D1 to D10 in [cycle-4.md](../process/cycles/cycle-4.md). Differences from the spec:

| # | Decision | What the code does |
|---|----------|--------------------|
| 1 | Stack and routes | .NET 10, SQL Server, `/api/matchmakers/...` without a version, codes `matchmaker.<reason>`, Expo portals. |
| 2 | Schema | Tables are in schema `matchmaker`. The migration history table stays in `crm`, so existing databases continue. |
| 3 | Assignment | One active assignment per member with status Active or Ended. No primary, secondary, temporary or paused assignments. |
| 4 | Delegation | Three actions instead of the spec's long permission set. The permission itself is the consent record (who, when, how, note), not a reference to PrivacySafety. |
| 5 | Recommendation | `MatchmakerProposal`, shown to the member at once. There is no internal draft step. |
| 6 | Capacity | A limit on the matchmaker's record instead of a `MatchmakerCapacity` entity. A supervisor raises the limit; there is no one-time override. |
| 7 | Tenant scope | Assignments, permissions, proposals and activity copy the tenant and branch of the matchmaker and are checked explicitly, because members have platform scope. |
| 8 | After the member withdraws | The next matchmaker cannot record a permission either. Only the member can give it again. |
| 9 | Hidden candidates | When a candidate becomes unavailable, the matchmaker's reason text is hidden too, because it may describe the person. |
| 10 | Deletion request | Ends the assignment and erases proposals (also those where the person was the candidate), notes and activity targets. |
| 11 | Stopped memberships | They cannot get a matchmaker, the matchmaker cannot act, and no message is sent. |

## Acceptance criteria

| ID | Criterion | Status |
|----|-----------|--------|
| MM-001 | Only an active matchmaker receives a new assignment | Done |
| MM-002 | Assignment is tenant/branch-scoped | Done |
| MM-003 | Delegation checked before sensitive access | Partial: Interest and Shortlist. Profile, preferences and Curate still use staff permissions and scope |
| MM-004 | Revocation immediately blocks action | Done |
| MM-005 | Actual actor and represented member recorded | Done for interests, shortlist and this brick |
| MM-006 | Cannot edit Preferences without permission | Partial: staff permission, not the member's |
| MM-007 | Manual search does not mutate Preferences | Done by Search |
| MM-008 | Internal recommendation does not notify candidate | Done |
| MM-009 | Recommendation is not Interest | Done |
| MM-010 | Shortlist addition requires delegation | Done |
| MM-011 | Interest send requires explicit permission | Done |
| MM-012 | Cannot forge member response | Done: `interest.answer` is needed, and the assigned matchmaker cannot answer proposals |
| MM-013 | Reassignment preserves history | Done |
| MM-014 | Capacity enforced | Partial: see the first open gap |
| MM-015 | SLA uses branch timezone and business hours | Missing |
| MM-016 | Internal notes restricted | Partial: there are no internal notes. A supervisor's reason for ending an assignment is shown to the member |
| MM-017 | Cross-tenant access denied | Done in the services and unit-tested. No automated test through the API |
| MM-018 | Member can revoke delegation | Done (API) |
| MM-019 | Activity audited | Done |

## Open gaps

| Priority | Gap | Story |
|----------|-----|-------|
| P1 | Member saves the chosen matchmaker before this brick accepts it. When two choices race for the last place, the refused member keeps a `MatchmakerId` without an assignment, and the next start-up import then assigns them above the limit. Member should assign first, or undo on refusal | MM-02, MM-11, Member brick |
| P1 | Staff with `MEMBER.BRANCH.ASSIGN` can still change a member's matchmaker through Member's `/bureau` endpoint without `MATCHMAKER.ASSIGNMENT.MANAGE` | MM-02, Member brick |
| P1 | Staff with `MEMBER.ACCESS.GRANT` could give another staff account communication access to a member, which opens the member's side. Only the assigned matchmaker is blocked | MM-14, Member brick |
| P1 | Creating, editing and suspending matchmakers; work contacts and specialisations. Records only come from the seed | MM-01 |
| P1 | Desk, workload and member screens | MM-04, MM-12, MM-13 |
| P1 | Automated API tests for authorization, tenant scope and parallel choices (checked by hand in cycle 4) | MM-14 |
| P2 | Delegation for profile and preference edits, and for Curate | MM-03, MM-06 |
| P2 | Tasks with SLA. Needs business hours from Branch | MM-10 |
| P2 | Introductions between two members | MM-09 |
| P2 | Performance figures for Reporting, and service tiers from Subscription | MM-11 |
| P2 | Proposals and activity show the latest 50 without paging | MM-08, MM-15 |
| P2 | `REQUIREMENTS.md` must be regenerated from `jira/plan/brickRequirements.json` | MM-01 |
