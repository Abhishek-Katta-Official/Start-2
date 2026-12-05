# Shortlist brick: gaps

This file compares "08. Shortlist — Detailed System Requirements" with the code in `src/Bricks/08.Shortlist`. The spec's stories are SH-01 to SH-40 (acceptance criteria SH-001 to SH-040); phases 1 to 3 are built and phase 4 is open.

Last reviewed: 2026-12-05.

## Decisions taken

| # | Decision | What the code does |
|---|----------|--------------------|
| 1 | Routes | The spec uses `/api/v1/shortlists`. The project has no versioned routes, so the endpoints live under `/api/shortlists/lists` (named lists, items, notes, tags, reminders, comparison) next to the older flat `/api/shortlists` contract, which still reads and writes the default list. |
| 2 | Error codes | Codes follow the project's `brick.reason` style (`shortlist.duplicate_item`, `shortlist.invalid_comparison_count`, `shortlist.concurrent_change`) instead of the spec's upper-case names. |
| 3 | Candidate data | The brick never reads Profile tables. Candidate cards and the comparison use `IMatchProfileSource` (published snapshots); blocks come from `IMemberBlockReader`, connections from `IInterestConnectionReader`, compatibility from `IMatchScoreReader`. |
| 4 | Reminders | Due reminders are found by a five-minute job (`*/5 * * * *` on `IBackgroundJobScheduler`; the in-process adapter learned minute-interval schedules) and delivered in-app through `INotificationDispatcher` (`shortlist.reminder`) via the outbox. |
| 5 | Lower limits | Lowering a setting never deletes data; it applies to the next action (spec rule). Existing settings rows keep every feature on after the migration. |

## Built

- Named shortlists: create, rename, archive, restore, delete, reorder; one default list; maximum lists per member.
- Items: add (once per list, in several lists), remove, priority, review status, custom order, sorting, filters by tag, priority and status, paging.
- Private notes with author, limit and length; system and custom tags with colour, assign and unassign.
- Comparison of 2 to 4 candidates with 16 fields; income and horoscope only when connected; unavailable or blocked candidates show "Not available"; missing values "Not provided".
- Reminders: schedule, reschedule, complete, dismiss, cancel; cancelled when the item, list or member goes; in-app notification when due.
- Append-only `ShortlistActivity` history per item and transactional outbox (`ShortlistOutboxMessages` → `IShortlistEventSubscriber`), nightly outbox sweep.
- Clean-up on `MemberDeletionRequested`: the member's lists and other members' entries for them.
- Settings for every limit and feature switch (Metadata Portal Engagement screen).
- Public Portal Shortlists dashboard and list detail; MCP read tools; unit tests in `tests/Matrimony.Shortlist.Tests`.

## Gaps

| Area | Status | Gap | Story |
|------|--------|-----|-------|
| Sharing with family | Missing | No `ShortlistAccessGrant`; lists can't be shared, and family members can't view, comment or edit. No sharing UI. | SH-24, SH-37 |
| Matchmaker scoped access | Partial | Staff use the older assisted endpoints (`/api/shortlists/members/{memberUserId}`) for the default list only; named lists, notes, tags and reminders are member-only. The Data Entry Portal shows only the default list. | SH-25 |
| Permission catalogue | Missing | No `SHORTLIST.*` permissions in Identity; endpoints use `SignedIn` and the staff policies. | SH-26 |
| Configuration hierarchy | Missing | One platform-wide `ShortlistSettings` row, saved immediately; no Tenant or Branch overrides, guardrails, drafts or publishing. | SH-27, SH-28 |
| Tenant isolation | Partial | Waits for tenant resolution (`PlatformTenantContext` is a placeholder, JP7-06). | SH-26 |
| Add-to-list picker | Missing | One-tap Shortlist on matches and search adds to the default list; the user can't pick a list there. | SH-33 |
| Move between lists | Partial | `ShortlistEntry.MoveTo` exists in the domain but there is no endpoint or UI. | SH-10 |
| Profile completeness in comparison | Missing | The profile snapshot carries no completeness, so the comparison doesn't show it. | SH-17, SH-18 |
| Reminder channels | Partial | In-app only; email, SMS and push wait for real providers behind the notification sockets. | SH-23 |
| Deletion retention | Partial | Deletion soft-deletes records; the spec asks to anonymise activity history kept for audit, with a retention period. | SH-06 |
| Configuration UI | Partial | The Metadata Portal edits every limit and switch but has no hierarchy, preview or publish step. | SH-38 |
| Security, integration and load tests | Missing | Rules are unit-tested; there are no API-level authorization, integration, concurrency or load tests. | SH-39, SH-40 |
