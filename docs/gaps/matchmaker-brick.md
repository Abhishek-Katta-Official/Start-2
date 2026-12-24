# Matchmaker brick: gaps

This file compares "12. Matchmaker" ([docs/specs/12-matchmaker.md](../specs/12-matchmaker.md), baseline [00-platform-baseline.md](../specs/00-platform-baseline.md)) with the code in `src/Bricks/12.Matchmaker`.

After cycle 5, matchmaker records can be added, changed, paused and archived (MM-01), and an hourly job finishes or corrects a choice that was interrupted (MM-16). Before that, in cycle 4, the server side of MM-02, MM-03, MM-07, MM-08, MM-11 and MM-15 was built. The screens (MM-04, MM-12, MM-13) and the browser tests (MM-14, `demo/tests/13-matchmaker.spec.ts`) are done. MM-10 is not built.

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
| 12 | Paused matchmakers | They keep their members and may still act for them, but get no new ones. |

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
| MM-014 | Capacity enforced | Done |
| MM-015 | SLA uses branch timezone and business hours | Missing |
| MM-016 | Internal notes restricted | Partial: there are no internal notes. A supervisor's reason for ending an assignment is shown to the member |
| MM-017 | Cross-tenant access denied | Done in the services and unit-tested; branch scope is also tested in the browser suite |
| MM-018 | Member can revoke delegation | Done (API) |
| MM-019 | Activity audited | Done |

## Open gaps

| Priority | Gap | Story |
|----------|-----|-------|
| P2 | Work contacts, employee codes and specialisations on a matchmaker record | MM-01 |
| P2 | An event that fails once and is retried late can put an older matchmaker on the member record | MM-02 |
| P2 | Supervisors are not notified of a change request; they see it on the workload and desk | MM-13 |
| P2 | Delegation for profile and preference edits, and for Curate | MM-03, MM-06 |
| P2 | Tasks with SLA. Branch has opening hours since cycle 5, so this can be built | MM-10 |
| P2 | Introductions between two members | MM-09 |
| P2 | Performance figures for Reporting, and service tiers from Subscription | MM-11 |
| P2 | Proposals and activity show the latest 50 without paging | MM-08, MM-15 |
