# Interest brick: gaps

This file compares "07. Interest — Detailed Functional & Technical Requirements" (`docs/specs/07-interest.md`) with the code in `src/Bricks/07.Interest`, `tests/Matrimony.Interest.Tests`, `packages/api-client` and the portals. The spec's stories are INT-01 to INT-39 and its acceptance criteria INT-001 to INT-040. The backend covers spec phases 1 to 3 and part of phase 4. The member-facing UI is still at phase 1.

Last reviewed: 2026-12-06. The brick's `REQUIREMENTS.md` (Draft v2) and `README.md` are older than the code: they still describe `Sent -> Rejected`, a single `Interest` table and four endpoints.

Overall estimate: about 75% of the backend and about 30% of the frontend. Weighted across the whole spec, roughly 60%.

## Decisions taken

| # | Decision | What the code does |
|---|----------|--------------------|
| 1 | Routes | The spec uses `/api/v1/interests`. The routes are `/api/interests`, and a second copy of the same workspace lives under `/api/interests/members/{memberUserId}` for family and staff (`InterestEndpoints`, `InterestWorkspaceEndpoints`). This copy replaces the spec's `/matchmaker/send`, `/matchmaker/assigned/{memberId}` and `/matchmaker/{id}/withdraw`. Operational cancel is `POST /admin/{id}/cancel` instead of `/{id}/cancel`. There is an extra `POST /admin/{id}/hold`. |
| 2 | Member keys | Members are identified by user id (`SenderUserId`, `ReceiverUserId`, `MemberAUserId`), not by `MemberId`. Timestamps use the `...On` naming (`SentOn`, `ExpiresOn`). |
| 3 | Error codes | Codes use the project's `interest.reason` style (`interest.self_request`, `interest.reinterest_not_allowed`, `interest.cooling_off`, `interest.upgrade_required`, `interest.daily_limit`, `interest.not_available`, `interest.invalid_transition`, `interest.expired`, `interest.concurrency_conflict`) instead of `INTEREST_*`. A missing member, an undiscoverable member and a block all return the same `interest.not_available`, which is deliberate for privacy. HTTP status mapping is in `src/Host/Matrimony.Api/Errors/BusinessRuleStatusCodes.cs`. |
| 4 | Entity names | `InterestResponse` is called `InterestReply` (to avoid a clash with the DTO). `InterestStatusHistory` is called `InterestStatusChange`. |
| 5 | Policy limits | The spec's single `MaximumDailyRequests` is split into `FreeDailyRequests` (5) and `PaidDailyRequests` (10), read through `IMembershipTierReader`. The policy also adds `AllowReminders`, `MaximumRemindersPerRequest` (1) and `MaximumInformationRequests` (2). |
| 6 | Reciprocal interest | If B sends to A while A's request to B is still answerable, both requests are accepted and one connection is created (`InterestReciprocator`). |
| 7 | Profile data | Candidate cards use published snapshots from `IMatchProfileSource`. The brick never reads Profile tables. |
| 8 | Policy migration | Each request stores its `ExpiresOn` and `PolicyVersion` when it is sent. Later policy changes don't touch pending requests. |

## Built

- **State machine:** all ten statuses (`InterestRequestStatus`) with an explicit transition table (`Domain/Rules/InterestLifecycle.cs`). Invalid moves throw `interest.invalid_transition`. A declined, withdrawn or expired request can't be accepted, and an admin can't turn a decline into an acceptance (INT-010, INT-011, INT-012, INT-037).
- **Entities:** `InterestRequest`, `InterestReply` (append-only, `IsCurrent`), `InterestMessage` (Introduction, InformationRequest, InformationResponse, with a moderation status), `InterestStatusChange` (every transition, actor, member represented, source, correlation id), `InterestReminder`, `InterestConnection`, `InterestPolicy`, `InterestAudit` and `InterestOutboxMessage`. Each has a configuration in `Infrastructure/Persistence/Configurations`, and enums are stored as strings. `RowVersion` comes from the DataLayer convention. The migrations are `InitialCreate`, `AddInterestLifecycle` and `InterestSpecification` (INT-01, INT-02, INT-11, INT-19).
- **Interest numbers:** `INT-000123`, from the `engagement.InterestNumbers` sequence, with a unique index (`InterestNumberFormatter`, `InterestUnitOfWork.NextInterestNumberAsync`) (INT-03).
- **Send** (`InterestSender`, `InterestEligibilityGuard`, `InterestSendingRules`, `InterestOpener`):
  - checks for self-interest, an active and published sender, an active and published recipient, and blocks in both directions;
  - applies the re-interest rules: Accepted means already connected, Declined is refused unless the policy allows it, Withdrawn and Expired wait for the cooldown, Blocked is refused;
  - enforces the pending outgoing and incoming limits, the free and paid daily limits, and `RequireSubscription`;
  - enforces the message policy: required or optional, length, no phone, email or links;
  - records the sender, the acting user and the source (Self, Family, Matchmaker or Admin);
  - writes `InterestCreated` to the outbox in the same save.
  (INT-001, INT-002, INT-003, INT-006, INT-023, INT-024, INT-026, INT-031)
- **Duplicate prevention:**
  - a filtered unique index `UX_InterestRequests_OpenPerDirection` on the open statuses;
  - a unique `(SenderUserId, IdempotencyKey)` index;
  - a repeat send returns the existing open request (`InterestSender.FindExistingAsync`);
  - a race on the index becomes `interest.concurrency_conflict`.
  (INT-005)
- **Accept, decline and withdraw:**
  - accept establishes or reuses the canonical-pair `InterestConnection`;
  - a filtered unique index `UX_InterestConnections_OpenPair` stops duplicate connections;
  - a decline message is shown only to the recipient;
  - withdraw takes an optional reason.
  (INT-007, INT-008, INT-009, INT-016, INT-017, INT-018)
- **Information request and response:**
  - the request goes through `RequestInformation` and `RespondInformation`, limited per request by the policy;
  - a response moves the request to `ResponseReceived` and never accepts it.
  (INT-013, INT-014, INT-015)
- **Expiry and reminders:**
  - `ExpiresOn` is stored on each request;
  - the daily 01:00 UTC job (`InterestSchedule`) expires due requests, and lists also expire them on read;
  - accept checks `ExpiresOn`, so a late job can't let an expired request be accepted;
  - expiry is idempotent, and an accepted request is never expired;
  - one before-expiry reminder per request, kept unique by a filtered index;
  - manual reminders are allowed 2 days after sending and limited by the policy.
  (INT-020, INT-021, INT-022)
- **Mutual connection:**
  - a member can close a connection, and the history is kept;
  - a block turns an open connection to `Blocked`. This happens on read (`InterestSafetyEnforcer`), on every action (`InterestSafetyGate`) and in the daily sweep.
  - Connections are exposed to Shortlist through `IInterestConnectionReader`.
  (INT-025)
- **Concurrency:** `RowVersion` on every entity. A `DbUpdateConcurrencyException` becomes 409 `interest.concurrency_conflict`, so a concurrent accept and decline can't both succeed (INT-034).
- **Outbox:**
  - `InterestOutboxMessages` are written in the same save as the change;
  - they are dispatched after commit and by an hourly sweep, at most 10 attempts each;
  - alerts go to the Notification brick through `INotificationRequestPublisher` (`InterestNotificationSubscriber`, routes in `InterestAlertRoutes`), with the outbox message id as the source event id and the acting user as actor; received and reminder alerts carry group keys, every alert links to `/interests`, and no name, message or decline reason is sent (INT-44);
  - the Public Portal `/interests` screen refreshes on live `interest.*` notifications and after a reconnect, and shows a "New interest" notice outside the Received tab (INT-44);
  - a failed notification never rolls back the change;
  - payloads carry ids, status, source and tenant only, never message text.
  (INT-032)
- **Delegation and staff:**
  - family members act through `IMemberAccessReader` (`MemberAccessArea.Communication`);
  - staff need `INTEREST.MATCHMAKER.SEND` or `INTEREST.MATCHMAKER.MANAGE` and the member inside their tenant or branch scope (`InterestStaffScope`, `InterestAccessGuard`);
  - acting for someone else writes an `interest.acted_on_behalf` audit.
  (INT-006, INT-027, INT-040)
- **Policies:**
  - Platform, Tenant and Branch versions in `InterestPolicy`, each draft then published, with the previous version superseded;
  - lower levels can only tighten (`InterestPolicyRules.Narrow`, `EnsureOnlyTightens`, `InterestPolicyAuthority`);
  - the effective policy is resolved per member placement;
  - the admin API is under `/admin/policies` with `INTEREST.CONFIG.*` permissions;
  - policy changes are audited (INT-20).
- **Moderation:** hold for review, then review (clear, block or cancel) and cancel with a required reason. Moderation is scoped to staff coverage, audited, and exposed at `/admin/moderation` and `/admin/audit` (INT-28, partly INT-35).
- **Permissions:** all 22 spec permissions are in Identity's `PermissionCatalogue` and `RoleCatalogue` (`Domain/Rules/InterestPermissions.cs`) (INT-27).
- **API:** send, sent, received, pending, summary, counts, detail, history, accept, decline, withdraw, request-information, respond-information, remind, effective policy, connections (list, detail, close) and administration (`Api/Endpoints/*`). Detail responses include server-computed `availableActions` and `nextActions` (INT-26).
- **MCP:** read tools plus `interest_expire_due` (`Mcp/Tools/InterestTools.cs`).
- **Unit tests:** 42 domain tests in `tests/Matrimony.Interest.Tests` cover the lifecycle, sending rules, policy narrowing, available actions and connections.
- **Frontend:**
  - Public Portal `/interests` has Received and Sent tabs with accept, decline and withdraw, and Send interest with an optional message from Matches and Search (`EngagementPanel`, `useSendInterest`);
  - the Data Entry Portal has an Engagement screen for assisted members;
  - the Metadata Portal Engagement screen edits four platform values (expiry, cooldown, free and paid daily limits);
  - the api-client has `interestsApi` and `interestPolicyApi`.

## Gaps

### P0: risky or blocking

| Area | Status | Gap | Story / acceptance |
|------|--------|-----|-------|
| Block disclosure | Partial, contradicts spec 11.1.8 | The API returns the raw status `Blocked` on requests and connections to both members. Connections also carry the closure reason "A safety restriction applies to this pair." (`InterestMapper.MapToResponse`, `InterestConnectionMapper`). Only the UI relabels it as "Closed" (`packages/ui/src/formatting/describeInterest.ts`). The API should project a neutral status for the non-blocking party. | INT-22, INT-030, INT-024 |
| Matchmaker assignment | Partial | Staff may act for any member inside their tenant or branch scope. There is no check against Matchmaker-brick assignments, and no SharedKernel assignment contract. `INTEREST.MATCHMAKER.MANAGE` lets staff accept and decline for a member with no explicit authority in a grant. | INT-25, INT-028 |
| Delegated authority granularity | Partial | Family actors are checked only against `MemberAccessArea.Communication`, the same area for send, accept and decline. The spec says accept and decline must be explicitly included in the grant. Grant expiry is whatever `IMemberAccessReader` enforces. | INT-027, spec 10.2 |
| Chat and contact integration | Missing | `IConnectionCapabilityReader` is implemented only by `ClosedConnectionCapabilityReader`, which always returns "none". Chat doesn't implement it or subscribe to `MutualInterestEstablished`, so `nextActions.chatAvailable` is always false. The UI says "Chat and contact details open in the next release." | INT-24, INT-038 |
| Member-facing UI beyond phase 1 | Missing | `InterestCard` works out actions in the browser (`listInterestActions`: Pending only) and ignores the server's `availableActions`. Request-information, respond, remind and close actions aren't reachable. There are no confirmation dialogs for decline or withdraw. The portal never sends an `idempotencyKey`. | INT-29, INT-30, INT-31, spec 8.3 and 8.4 |
| MCP impersonation | Partial | MCP tools build `InterestActor.Self(memberUserId)` from a parameter, so any MCP caller can read any member's inbox and messages. The server is unauthenticated and limited to localhost (CLAUDE.md note), but this is the most sensitive brick to expose. | INT-029, INT-37 |

### P1

| Area | Status | Gap | Story / acceptance |
|------|--------|-----|-------|
| Mutual interests, detail and history screens | Missing | No Mutual Interests page, no Interest Details page with timeline and messages, and no Interest History page. The api-client has `readDetail`, `readHistory`, `listConnections` and `closeConnection`, but no app uses them. | INT-32, INT-33, INT-039 |
| Policy administration UI | Partial | The Metadata Portal edits four platform fields through `PUT /api/interests/settings`, which creates and publishes a platform policy in one step. No screen exists for tenant or branch drafts, publishing (`interestPolicyApi` is unused), the moderation queue or the audit log. The field "Cooling-off days after a decline" is mislabelled: the cooldown applies after withdrawal or expiry, and re-interest after a decline is refused by default. | INT-35 |
| Matchmaker UI | Partial | The Data Entry Portal lists, sends and accepts, declines or withdraws for one assisted member using the same client-side action rule. It has no information-request, reminder or connection handling. | INT-34 |
| Simultaneous reciprocal sends | Partial | `InterestReciprocator` links only when the reverse request is already committed. Two concurrent opposite sends both succeed as separate pending requests. Accepting either one later reuses the connection, but nothing links them automatically. | INT-15, INT-018, edge case 14.1 |
| Event idempotency and retry | Partial | One failing subscriber marks the message failed. The retry then re-runs every subscriber, so a subscriber can run twice (alerts are de-duplicated by the Notification brick on the outbox message id). There is no backoff (hourly sweep, 10 attempts) and no consumer dedupe by event id. | INT-36, INT-033 |
| Alert wording variables | Workaround | The Notification brick's in-app wording for received, accepted, information requested and information responded needs `{{displayName}}`, and reminder needs `{{pendingCount}}`; a missing variable renders as empty text. Interest sends the fixed values "A member" and "some" in `InterestAlertRoutes`. Remove them once Notification falls back to the plain body. | INT-44, NTF-01 |
| Reminder grouping | Partial | Interest sends the group key `interest.reminder`, but `NotificationTypeCatalogue` gives that type no `MergeUnread` policy and there is no `interest.reminder.grouped` wording, so reminders aren't grouped. Both belong to the Notification brick. | INT-44 |
| Alert end-to-end tests | Missing | INT-44 has unit tests only; the API check (`/api/notifications/mine` after a send) and the two-member live-refresh browser test are not written. | INT-44 |
| Member lifecycle events | Missing | No subscriber for member suspension, closure or `MemberDeletionRequested`. Pending interests to or from a suspended member stay pending until accept checks the counterpart (`EnsureCounterpartActiveAsync`) or expiry. Data isn't anonymised on deletion, and there is no retention policy. | INT-036, spec 4.1, edge cases |
| Block reaction latency | Partial | Blocks are applied lazily: on the member's own reads, on actions, and in the daily sweep. There is no subscription to PrivacySafety block events. | INT-22, INT-025 |
| Tenant and branch sharing rules | Missing | Members can send interests across any tenant or branch. Spec 4.1 rule 12 (sharing rules) isn't modelled, and `PlatformTenantContext` is still a placeholder (JP7-06). The audit list (`/admin/audit`) isn't filtered by the viewer's scope. | INT-035 |
| Discoverability and field visibility | Partial | Eligibility is "published profile and status not unavailable". Profile privacy visibility (hidden, verified-only) isn't checked through a contract. Cards show snapshot fields (name, age, city, religion, occupation) without per-viewer field visibility. | INT-030, spec 4.1 rule 6, 11.1 rule 6 |
| Unused policy switches | Missing | `RequireMatchmakerApproval` is stored and narrowed but never enforced. `AllowBulkInterest` has no bulk endpoint, so bulk sending is effectively disabled. | INT-20, INT-25 |
| Abuse prevention | Missing | No request rate limiting (no `RateLimiter` in the host), no suspicious-pattern recording, no enumeration protection beyond the uniform `not_available`, and no detection of repeat targeting across branches or accounts. | spec 11.2 |
| Member permission checks | Partial | Self actors pass `InterestAccessGuard` without checking `INTEREST.SEND`, `INTEREST.ACCEPT` and the other member permissions. Only staff paths check permissions. | INT-27, INT-004 |

### P2

| Area | Status | Gap | Story / acceptance |
|------|--------|-----|-------|
| Final reminder | Partial | Only one before-expiry reminder, 3 days before by default. There is no optional final reminder 1 day before. | INT-17 |
| Moderation decision bug | Partial | `InterestModerationService.ApplyDecision` with `Block` writes an `InterestBlocked` event and audit even when `BlockIfOpen` returns false, for example on an accepted request. | INT-28 |
| Side-effecting reads | Partial | Every list read runs a platform-wide `ExpireDueAsync` batch and a block enforcement with commits. This works, but GETs write and slow down. | spec 13 |
| Performance | Partial | `InterestPeople.MapAllAsync` loads every published profile on each inbox, list and connection read. The inbox is capped at 200 items, and paging is by offset, not cursor. There are no P95 measurements. | INT-39, spec 13 |
| Docs out of date | Partial | The brick's `README.md` and `REQUIREMENTS.md` (and `jira/plan/brickRequirements.json`) still describe the old four-endpoint `Sent/Rejected` model. | INT-01 |
| Audit detail | Partial | The audit has no IP, user agent or old and new values (REQUIREMENTS NFR-07-06). Ordinary member transitions are only in the status history. | INT-040 |
| Phase 4 analytics | Missing | Only `/statistics` counts by status. There are no interest analytics, abuse dashboards or advanced subscription policies. | spec phase 4 |
| Security, integration, concurrency and load tests | Missing | Only domain unit tests exist. There are no API authorization tests, cross-brick integration tests, concurrency tests (simultaneous accept and decline, reciprocal race) or load tests. | INT-37, INT-38, INT-39 |

## Acceptance criteria status

| Status | Criteria |
|--------|----------|
| Done | INT-001, 002, 003, 005, 006, 007, 008, 009, 010, 011, 012, 013, 014, 015, 016, 017, 019, 020, 021, 022, 023, 026, 031, 032, 034, 037 |
| Partial | INT-004, 018, 024, 025, 027, 028, 029, 030, 033, 035, 039, 040 |
| Missing | INT-036, 038 |

## Cycle 1 (2026-12-12)

Stories from lifecycle step 3, cycle 1 ([cycle-1.md](../process/cycles/cycle-1.md)); details in `jira/plan/backlog/12-interest.json`.

| Gap | Status | Story |
|-----|--------|-------|
| Decline reasons: fixed list `InterestDeclineReasons` (`interest.invalid_reason`), stored on the reply and a `Decline` message, shown to the receiver side only; the sender sees the kind message. Member `DeclineReasonSheet` in `InterestCard`. | Done | INT-40 |
| `InterestCard` renders only `availableActions` (decline and information sheets). Still open: per-person accessible button names and a disabled button state need optional props on the shared `PremiumButton` (outside this brick); a spinner replaces the buttons while an action runs. No TypeScript unit-test runner exists for `interestActionMapper`. | Done | INT-41 |
| Reply nudge: `ReplyNudgeThreshold`/`ReplyNudgeAfterDays` (migration `AddReplyNudgePolicy`), `interest.reply_pending` on send, staff bypass audited, tighten-only narrowing (`interest.policy_too_loose`), summary counts, Public Portal banner and Metadata Engagement fields. Send buttons outside the Interests screen (Matches, Search, profile view) show the server message through `describeError` rather than a dedicated paused state. | Done | INT-42 |
| No contract for other bricks to learn whom a member already contacted. `InterestHistoryReader` now implements `IInterestHistoryReader` (open, Accepted and Declined requests in either direction, distinct ids only). | Done | INT-43 |
