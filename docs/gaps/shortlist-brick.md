# Shortlist brick: gaps

This file compares "08. Shortlist — Detailed System Requirements" (`docs/specs/08-shortlist.md`) with the code in `src/Bricks/08.Shortlist`, `tests/Matrimony.Shortlist.Tests`, `packages/api-client` and the portal screens. The spec's stories are SH-01 to SH-40 (acceptance criteria SH-001 to SH-040). Phases 1 to 3 are mostly built; phase 4 (sharing, matchmaker access, branch configuration) is open, and several cross-cutting items (permissions, optimistic concurrency, entitlements, tenant scope) are missing.

Last reviewed: 2026-12-05 (second pass: every claim checked against the code). Estimated coverage: about 55% of the spec (12 stories done, 22 partial, 6 missing).

Status values: **Done** (works as the spec asks, with a project decision where noted), **Partial** (works but part of the spec is missing), **Missing** (not built).

## Decisions taken

| # | Decision | What the code does |
|---|----------|--------------------|
| 1 | Routes | The spec uses `/api/v1/shortlists`. The project has no versioned routes, so the endpoints live under `/api/shortlists/lists` (named lists, items, notes, tags, reminders, comparison) next to the older flat `/api/shortlists` contract, which still reads and writes the default list. Item reorder is `PUT /lists/{shortlistId}/items/reorder` (per list) instead of the spec's `POST /items/reorder`. |
| 2 | Error codes | Codes follow the project's `brick.reason` style instead of the spec's upper-case names (mapping below). |
| 3 | Candidate data | The brick never reads Profile tables. Candidate cards and the comparison use `IMatchProfileSource` (published snapshots); blocks come from `IMemberBlockReader`, connections from `IInterestConnectionReader`, compatibility from `IMatchScoreReader`. |
| 4 | Reminders | Due reminders are found by a five-minute job (`*/5 * * * *` on `IBackgroundJobScheduler`) and delivered in-app through `INotificationDispatcher` (`shortlist.reminder`) via the outbox. |
| 5 | Lower limits | Lowering a setting never deletes data; it applies to the next action (spec rule). Existing settings rows keep every feature on after the migration. |
| 6 | Identity of owner and candidate | The spec's `OwnerMemberId` / `CandidateMemberId` are user ids (`OwnerUserId`, `CandidateUserId`), the project's shared key between bricks. |
| 7 | Entity names | Spec `Shortlist` is `MemberShortlist` (an entity can't share the brick name) and spec `ShortlistItem` is `ShortlistEntry` (table `ShortlistEntries`); DTOs and routes say "item". |
| 8 | Removal | Removing an item soft-deletes it (`ISoftDeletable`, `IsDeleted` filter on the unique index) instead of a `RemovedAt` column; its notes and tag assignments are soft-deleted with it and open reminders are cancelled. |
| 9 | Duplicate add | Adding a candidate already in the list returns the existing item with `isAlreadySaved: true` (the spec's first option) instead of `CANDIDATE_ALREADY_SHORTLISTED`. |
| 10 | Default list | The default list (`My Shortlist`) can't be archived or deleted (`shortlist.default_locked`); it is created on first use (`DefaultShortlistProvider`). |

### Error code mapping

| Spec code | Project code | Status |
|-----------|--------------|--------|
| `SHORTLIST_NOT_FOUND` | `shortlist.not_found` | Done |
| `SHORTLIST_LIMIT_REACHED` | `shortlist.limit_reached` | Done |
| `SHORTLIST_ITEM_LIMIT_REACHED` | `shortlist.full` / `shortlist.upgrade_required` | Done |
| `CANDIDATE_NOT_FOUND`, `CANDIDATE_NOT_DISCOVERABLE` | `shortlist.profile_not_available` (one code, so the reason is never revealed) | Done |
| `CANNOT_SHORTLIST_SELF` | `shortlist.self` | Done |
| `CANDIDATE_ALREADY_SHORTLISTED` | none: existing item returned with `isAlreadySaved` (decision 9) | Done |
| `SHORTLIST_ACCESS_DENIED` | none: another member's resource returns `not_found`; there is no 403 path because there is no delegated access | Partial |
| `SHORTLIST_ARCHIVED` | `shortlist.archived` | Done |
| `NOTE_LIMIT_EXCEEDED` | `shortlist.note_limit_exceeded` | Done |
| `INVALID_REMINDER_DATE` | `shortlist.invalid_reminder_date` | Done |
| `INVALID_COMPARISON_COUNT` | `shortlist.invalid_comparison_count` | Done |
| `CONCURRENCY_CONFLICT` | `shortlist.concurrent_change`, raised only on a duplicate-key race; there is no row version | Partial |

## Built (verified)

- Named shortlists: create, rename and describe, archive (cancels open reminders), restore, delete (soft; cancels reminders, removes items), reorder; one default list protected by a filtered unique index; maximum active lists per member; names unique per owner ignoring case; candidate count and last activity per list. `MemberShortlist`, `MemberShortlistService`, `ShortlistListRules`.
- Items: add with source, priority and review status (once per list, allowed in several lists, unique filtered index `(ShortlistId, CandidateUserId)`), self-shortlist refused, blocked or unpublished candidates refused, per-plan size limit, remove (idempotent, cancels reminders), priority, review status, custom order, sort (custom, recently added, oldest, recently updated, priority), filters by tag, priority and status, paging (max 100). `ShortlistItemService`, `ShortlistItemAdder`, `ShortlistCapacityGuard`, `ShortlistItemFilter`.
- Private notes (several per item) with author, written and edited time, configurable count and length. `ShortlistNote`, `ShortlistNoteService`, `ShortlistNoteRules`.
- System tags (the spec's seven, read-only) and custom tags with colour, unique per owner ignoring case, member and per-item limits, assign and unassign. `ShortlistTag`, `ShortlistItemTag`, `ShortlistTagRules`, `DefaultShortlistTagProvider`.
- Comparison of 2 to the configured maximum (default 4, up to 10) with 16 fields from `GET /lists/compare/fields`; income and horoscope only when connected; unavailable or blocked candidates show "Not available"; missing values "Not provided"; compatibility from Matching, left out if Matching fails. `ShortlistComparisonService`, `ShortlistComparisonMapper`.
- Reminders: schedule with type, title, description, time and IANA time zone (within one year), reschedule, complete, dismiss, cancel; per-item open limit; cancelled when the item or list goes or the list is archived; the worker marks a reminder Sent once and the in-app notification goes through the outbox. `ShortlistReminder`, `ShortlistReminderRules`, `ShortlistMaintenanceService`, `ShortlistNotificationSubscriber`.
- Append-only `ShortlistActivity` per change and transactional outbox written in the same save (`ShortlistJournal`, `ShortlistOutboxMessages` → `IShortlistEventSubscriber`, retries up to 10 attempts, nightly sweep at 02:30 UTC). Event payloads carry ids only, never notes.
- Clean-up on `MemberDeletionRequested`: the member's lists, items, notes, tags and reminders, and other members' entries for them (`ShortlistMemberEventSubscriber`).
- Settings for every limit and feature switch (`ShortlistSettings`, `GET/PUT /api/shortlists/settings`, Metadata Portal Engagement screen).
- Public Portal `/shortlists` (lists dashboard with create, archive, restore, delete, upcoming reminders) and `/shortlists/[shortlistId]` (filters, priority, review status, tags, notes, reminders, compare selection and comparison table); api-client `shortlistListsApi`, `shortlistKeys`; MCP read tools; 27 unit tests in `tests/Matrimony.Shortlist.Tests`.

## Corrections to the earlier gap file

- "MCP read tools": `shortlist_list_lists` is marked `ReadOnly` but `MemberShortlistService.ListAsync` creates and saves the default list when missing.
- `REQUIREMENTS.md` NFR-08-01 says "optimistic concurrency on every record (409 shortlist.concurrent_change)". No entity has a row version or concurrency token and no endpoint reads `If-Match`; the code only maps a duplicate-key race to that code.
- The one-tap Shortlist button on Matches and Search still calls the flat `POST /api/shortlists`, which has no `source`, so those additions are stored as `Manual`, not `Search` or `Matching` (SH-010 not met).
- Staff assisted endpoints (`/api/shortlists/members/{memberUserId}`) use only the `Staff` policy: no `IStaffScopeReader` scope check and no member-access check, so any staff user can read and add to any member's default list. The flat response also returns the legacy `ShortlistEntry.Note`, so staff see that private note without a grant.
- `GET /api/shortlists/statistics` has no authorization requirement (anonymous) and loads every entry into memory.
- Missing from the earlier list: owner membership status is never checked (`IMemberStatusReader` exists but is unused); entitlements use `IMembershipTierReader` (paid or not) instead of `IFeatureGate`; no `FAILED` reminder status or `NotificationReferenceId`; no tag description; activity has no old/new values, reason or correlation id; Interest status in the comparison is only Connected / Not connected; the portal never creates, renames or deletes custom tags, never edits notes, never reorders, never shows item history; the profile view page has no Shortlist action; the list read loads every published profile (`ShortlistAvailability.ReadVisibleAsync` calls `ListPublishedAsync`) and filters items in memory.

## Gaps

### Entities and data

| Area | Status | Gap | Story |
|------|--------|-----|-------|
| `Shortlist` (MemberShortlist) | Partial | No `UpdatedByUserId` column of its own (only audit fields) and no `RowVersion`. | SH-01, SH-02 |
| `ShortlistItem` (ShortlistEntry) | Partial | No `RowVersion`; soft delete instead of `RemovedAt` (decision 8). Legacy `Note` column (300 chars) still exists next to `ShortlistNote`. | SH-01, SH-02 |
| `ShortlistNote` | Partial | No `AuthorMemberId` (user id only; fine until delegation exists). | SH-01 |
| `ShortlistTag` | Partial | No `Description`. | SH-01 |
| `ShortlistReminder` | Partial | No `FAILED` status and no `NotificationReferenceId`; a failed notification stays `Sent` while the outbox retries. | SH-01, SH-22 |
| `ShortlistAccessGrant` | Missing | Entity, table, index `IX_ShortlistAccessGrant_Grantee` and statuses ACTIVE/EXPIRED/REVOKED. | SH-24 |
| `ShortlistActivity` | Partial | No `ActorMemberId`, `OldValueJson`, `NewValueJson`, `Reason`, `CorrelationId`; no `ACCESS_GRANTED` / `ACCESS_REVOKED` actions. `Detail` (200 chars) holds a short change description. | SH-16 |
| Configuration entities | Missing | `ShortlistConfiguration` (per level), `ShortlistConfigurationVersion`, `ShortlistTagDefinition` (system tags are a code constant), `ShortlistAudit`, `ShortlistImportJob`. | SH-27, SH-28 |
| Optimistic concurrency | Missing | No concurrency token on lists, items, notes or reminders; two simultaneous reorders or updates silently overwrite each other. | SH-02, SH-036 |
| Tenant scope | Missing | No entity implements `ITenantScoped`; no tenant or branch column. Also waits for tenant resolution (JP7-06). | SH-26, SH-033 |

### Business rules

| Area | Status | Gap | Story |
|------|--------|-----|-------|
| Owner validation | Missing | Owner membership status (active, suspended) is not checked before create or add; `IMemberStatusReader` is available. | SH-03, SH-07 |
| Add from every source | Partial | Named-list `POST /lists/{id}/items` records the source; the flat contract used by Matches, Search and Interests always records `Manual`. No add from Profile view, no `Import`. | SH-07, SH-010, SH-33 |
| Concurrent duplicate add | Partial | Two simultaneous adds of the same candidate: the unique index holds, but the loser gets `shortlist.concurrent_change` instead of the existing item. | SH-08 |
| Move between lists | Partial | `ShortlistEntry.MoveTo` only changes order; there is no move or copy between lists. | SH-10 |
| Review status transitions | Partial | Any status can be set from any status; the spec's "valid transition" is not defined. `AllowPriority` / `AllowReviewStatus` switches don't exist. | SH-11, SH-12, SH-023 |
| Notes audit | Partial | Note changes are recorded as activity without content (good), but there is no old/new value; the legacy note on the flat contract is not audited. | SH-13, SH-017 |
| Candidate availability | Partial | Blocks (both directions) and unpublished profiles hide the candidate ("Not available"); membership deactivation or suspension is only covered when Profile unpublishes. No event handler for Privacy & Safety or Member visibility changes (reads are live, so no projection is needed). | SH-19, SH-034, SH-039 |
| Entitlements | Partial | Item limit depends on paid / free (`IMembershipTierReader`); list count, notes, tags, comparison and reminders use platform settings, not Subscription entitlements (`IFeatureGate`). | SH-20, SH-035 |
| Reminder worker | Partial | Marks `Sent` and writes the outbox in one save, so a reminder is never picked twice; but the notification has no idempotency key, so an outbox retry after a delivered-but-unsaved send can notify twice, and the worker does not re-check owner access. | SH-22, SH-028, SH-037 |
| Reminder channels | Partial | In-app only; email, SMS and push wait for real providers behind the notification sockets. | SH-23 |
| Deletion retention | Partial | Deletion soft-deletes records and keeps them forever; no `ShortlistRetentionDays`, no anonymisation of activity and outbox rows (which keep candidate ids), no purge. | SH-06, SH-014, SH-040 |
| Outbox events | Partial | All spec events are published (plus Deleted, TagAssigned/Removed, Reminder Updated/Dismissed/Cancelled). Payload lacks `tenantId`, `correlationId` and `source`; no `ShortlistAccessGranted/Revoked`. Subscribers are re-run together on retry, so each must be idempotent. | SH-29 |
| Validation and errors | Partial | Business errors are stable codes; no 403 path, no row-version 409, no rate limiting of repeated adds or bulk operations. | SH-30 |

### APIs

| Endpoint group | Status | Gap | Story |
|----------------|--------|-----|-------|
| Lists (`/lists`, `/{id}`, archive, restore, delete, reorder) | Done | | SH-03..SH-06 |
| Items (`/{id}/items`, `/items/{id}`, activity, reorder) | Done | Reorder route differs (decision 1). | SH-07..SH-12, SH-16 |
| Notes, tags, tag assignments | Done | | SH-13..SH-15 |
| Comparison (`/compare`, `/compare/fields`) | Partial | No profile completeness or employment type; Interest status is only Connected / Not connected (no sent, pending, declined). `/compare/fields` has no auth requirement beyond the group. | SH-17, SH-18 |
| Reminders | Done | | SH-21 |
| Sharing (`/{id}/access-grants`, `/access-grants/{id}`, `/shared-with-me`) | Missing | | SH-24 |
| Matchmaker access | Partial | Default list only, and only for the assigned matchmaker with the member's `shortlist.manage` permission (cycle 4, SH-41). Named lists, notes, tags, reminders and comparison stay member-only. | SH-25, SH-41 |
| Settings and statistics | Partial | `PUT /settings` is PlatformAdmin only; `GET /statistics` is anonymous and counts every entry in memory. | SH-26, SH-27 |
| MCP tools | Partial | Read tools only; `shortlist_list_lists` writes (creates the default list). No authentication (host-wide note). | SH-26 |

### Configuration (spec 7.2)

| Property | Status | Notes |
|----------|--------|-------|
| `MaxShortlistsPerMember` | Done | `MaxShortlists` |
| `MaxCandidatesPerShortlist` | Done | `FreeLimit` / `PaidLimit` |
| `AllowNotes`, `MaxNotesPerCandidate`, `MaxNoteLength` | Done | |
| `AllowCustomTags`, `MaxTagsPerMember`, `MaxTagsPerCandidate` | Done | |
| `AllowCandidateComparison`, `MaxCandidatesForComparison` | Done | `AllowComparison` |
| `AllowReminders`, `MaxRemindersPerCandidate` | Done | |
| `EnableShortlist` | Missing | |
| `AllowCustomShortlistName`, `AllowShortlistDescription` | Missing | |
| `MaxShortlistNameLength`, `MaxDescriptionLength` | Missing | Fixed constants 60 and 300. |
| `AllowPriority`, `AllowReviewStatus` | Missing | |
| `AllowShortlistSharing`, `AllowMatchmakerAccess`, `MaxSharedUsers` | Missing | |
| `AllowCandidateExport` | Missing | No export. |
| `ShortlistRetentionDays` | Missing | |
| `ConfigurationVersion`, `EffectiveFrom` | Missing | Saved immediately, no versions, no scheduling. |
| Platform → Tenant → Branch hierarchy | Missing | One platform row; no overrides, guardrails, drafts, preview, publish or rollback. |

### Permissions (spec 8.1)

| Area | Status | Gap | Story |
|------|--------|-----|-------|
| `SHORTLIST.*` catalogue | Missing | None of the 25 permissions exist in Identity's catalogue; endpoints use `SignedIn`, `Staff` and `PlatformAdmin`. Ownership is checked on every member operation (every query filters by owner). | SH-26 |
| Staff scope | Missing | Assisted endpoints don't use `IStaffScopeReader` or `IMemberAccessReader`. | SH-25, SH-032 |
| Delegated (family) access | Missing | No grants; family logins can't see a member's shortlist even with a `MemberUser` link. | SH-24, SH-030, SH-031 |

### Frontend

| Area | Status | Gap | Story |
|------|--------|-----|-------|
| Dashboard | Partial | Lists, counts, last activity, create, archive, restore, delete. No rename or description edit, no drag reorder, no shared-with-me section. | SH-31 |
| List detail | Partial | Candidate cards with priority, status, tags, notes, reminders, compare selection, filters and paging. No compatibility or completeness on the card, no Interest status, no view-profile link, no item reorder, no move between lists, no activity history, no added-date or age/location filters. | SH-32 |
| Add-to-list picker | Missing | One-tap Shortlist on Matches, Search and Interests adds to the default list through the flat contract; no list or priority picker, no duplicate message; no Shortlist action on the profile view page. | SH-33 |
| Notes, tags, priority UI | Partial | Create and delete notes; assign and unassign tags. No note edit, no custom tag create, rename or delete (api-client has them, no screen calls them). | SH-34 |
| Comparison UI | Partial | Table inside the list detail (not a separate page); no links to profiles and no remove-from-selection per column. | SH-35 |
| Reminder UI | Partial | Schedule, complete, dismiss, cancel and upcoming list. No reschedule. | SH-36 |
| Sharing UI | Missing | | SH-37 |
| Configuration UI | Partial | Metadata Portal edits every existing limit and switch; no hierarchy, preview, publish or schedule. | SH-38 |
| Data Entry Portal | Partial | Shows and edits only the default list through the flat contract. | SH-25 |

### Tests and non-functional

| Area | Status | Gap | Story |
|------|--------|-----|-------|
| Domain rule tests | Partial | 27 unit tests cover self-add, archived list, default lock, organise changes, sorting, notes, tags, reminders, comparison and settings. Not covered: list name uniqueness and limits, restore, capacity guard, duplicate add, removal cascade. | SH-39 |
| Security and privacy tests | Missing | No API-level tests for IDOR, note privacy, staff scope or tenant isolation. | SH-39 |
| Integration, concurrency, load tests | Missing | No tests for the outbox, reminder worker retries, concurrent adds or reorders, or the P95 targets; the edge cases in spec 12.1 have no tests. | SH-40 |
| Performance | Partial | List reads load every published profile snapshot and filter in memory; comparison calls `AreConnectedAsync` once per candidate. | SH-40 |
| Observability | Missing | No correlation ids or shortlist metrics. | SH-40 |

## Acceptance criteria

| ID | Status | Note |
|----|--------|------|
| SH-001 | Done | |
| SH-002 | Done | Filtered unique index on the default list. |
| SH-003 | Done | Always unique ignoring case (not configurable). |
| SH-004 | Done | `shortlist.limit_reached`. |
| SH-005 | Done | |
| SH-006 | Done | Existing item returned; concurrent race gives 409. |
| SH-007 | Done | |
| SH-008 | Done | |
| SH-009 | Done | Rejected with `shortlist.profile_not_available`. |
| SH-010 | Partial | Correct on `/lists/{id}/items`; Matches and Search buttons record `Manual`. |
| SH-011 | Done | No Interest call. |
| SH-012 | Done | Archived list refuses changes. |
| SH-013 | Done | |
| SH-014 | Partial | Reminders cancelled, items removed; no retention period, no grants to revoke. |
| SH-015 | Done | |
| SH-016 | Done | Another member gets `not_found`. Staff see the legacy note through the flat contract. |
| SH-017 | Partial | Activity recorded without old/new values. |
| SH-018 | Done | Soft delete. |
| SH-019 | Done | Custom tag via API; no UI to create. |
| SH-020 | Done | Unique filtered index on assignments. |
| SH-021 | Done | |
| SH-022 | Done | |
| SH-023 | Partial | No transition rules. |
| SH-024 | Partial | Connection-gated income and horoscope; no completeness. |
| SH-025 | Done | |
| SH-026 | Done | |
| SH-027 | Done | |
| SH-028 | Partial | Worker can't pick a reminder twice; notification retry has no dedupe key. |
| SH-029 | Done | Archive cancels open reminders. |
| SH-030 | Missing | |
| SH-031 | Missing | |
| SH-032 | Missing | Staff have unscoped default-list access. |
| SH-033 | Missing | |
| SH-034 | Done | Block in either direction hides the candidate. |
| SH-035 | Partial | Paid / free item limit only. |
| SH-036 | Missing | No optimistic concurrency. |
| SH-037 | Done | Outbox retries up to 10 times. |
| SH-038 | Done | Shortlist never reads or changes Interest data. |
| SH-039 | Done | Generic "Not available". |
| SH-040 | Partial | Data soft-deleted, not anonymised or purged. |

## Stories

| Story | Status | Main gap |
|-------|--------|----------|
| SH-01 Domain entities and enums | Partial | No `ShortlistAccessGrant`, `FAILED` reminder status, tag description, activity old/new values. |
| SH-02 Schema and EF configurations | Partial | No row versions, tenant columns or access-grant table. |
| SH-03 Creation and default list | Partial | Owner status not checked. |
| SH-04 Listing and details | Done | |
| SH-05 Update, archive, restore | Done | |
| SH-06 Deletion and retention | Partial | No retention policy or anonymisation. |
| SH-07 Add candidate | Partial | Owner status not checked; flat contract loses the source. |
| SH-08 Duplicate prevention | Done | Concurrent loser gets 409 instead of the item. |
| SH-09 Removal | Done | |
| SH-10 Ordering | Partial | No move between lists; no UI reorder. |
| SH-11 Priority | Done | No `AllowPriority` switch. |
| SH-12 Review status | Partial | No transitions, no `AllowReviewStatus` switch. |
| SH-13 Private notes | Done | |
| SH-14 Tags | Done | |
| SH-15 Tag assignments | Done | |
| SH-16 Activity history | Partial | No old/new values, reason, correlation id. |
| SH-17 Comparison API | Partial | No completeness, employment type, full Interest status. |
| SH-18 Profile summaries | Partial | Snapshot has no completeness or photo; full published list loaded per read. |
| SH-19 Privacy & Safety | Partial | Blocks and publication only; no membership status. |
| SH-20 Subscription entitlements | Partial | Paid / free only, not `IFeatureGate`. |
| SH-21 Reminder management | Done | |
| SH-22 Reminder worker | Partial | No owner re-check, no `FAILED` state. |
| SH-23 Notification | Partial | In-app only; no dedupe key. |
| SH-24 Sharing and access grants | Missing | |
| SH-25 Matchmaker access | Partial | Default list, with the member's permission (SH-41). |
| SH-26 Permissions and policies | Missing | No `SHORTLIST.*` permissions, no staff scope, no tenant isolation; anonymous statistics endpoint. |
| SH-27 Configuration management | Partial | Platform-only settings; many spec properties missing. |
| SH-28 Configuration publishing | Missing | |
| SH-29 Outbox and events | Partial | Payload lacks tenant, correlation, source. |
| SH-30 Validation and errors | Partial | No 403, no row-version 409, no rate limits. |
| SH-31 Dashboard UI | Partial | No rename, reorder, shared section. |
| SH-32 Candidate list UI | Partial | No compatibility, Interest status, profile link, history. |
| SH-33 Add-to-shortlist interaction | Missing | No list picker; nothing on profile view. |
| SH-34 Notes, tags, priority UI | Partial | No note edit or custom tag management. |
| SH-35 Comparison UI | Partial | No profile links or per-column remove. |
| SH-36 Reminder UI | Partial | No reschedule. |
| SH-37 Sharing UI | Missing | |
| SH-38 Configuration UI | Partial | No hierarchy or publish. |
| SH-39 Security and privacy tests | Missing | Unit tests only. |
| SH-40 Integration, performance, concurrency tests | Missing | |

## Next steps (suggested order)

1. SH-26 / SH-25: add `SHORTLIST.*` permissions, scope the assisted endpoints with `IStaffScopeReader` and member access, protect `/statistics`, stop returning the legacy note to staff.
2. SH-02 / SH-036: row versions on lists, items, notes and reminders with `If-Match`.
3. SH-33 / SH-010: list picker on Matches, Search, Interests and Profile view, sending `source` to `/lists/{id}/items`.
4. SH-20 / SH-03: entitlements through `IFeatureGate` and owner status through `IMemberStatusReader`.
5. SH-24 / SH-37 then SH-27 / SH-28: access grants and the configuration hierarchy with publishing.
