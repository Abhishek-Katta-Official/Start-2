# 07 - Interest

**Group:** Engagement
**Main entity:** `InterestRequest`
**REST route:** `/api/interests`
**MCP tool prefix:** `interest_`

## Responsibility

Send, accept, decline and expire interests between members. Gates chat and contact unlock.

Detailed requirements: [REQUIREMENTS.md](REQUIREMENTS.md)

## Projects

| Project | Contains | References |
|---------|----------|------------|
| `Matrimony.Interest.Domain` | `Entities/`, `Enums/`, `Repositories/` (repository interfaces) | SharedKernel |
| `Matrimony.Interest.Models` | `ValueObjects/` used by business logic | none |
| `Matrimony.Interest.DTOs` | `Responses/` (and later `Requests/`) returned to callers | none |
| `Matrimony.Interest.BusinessLogicServices` | `Interfaces/`, `Services/`, `Mappers/`, `InterestBusinessLogicRegistration` | Domain, Models, DTOs |
| `Matrimony.Interest.Infrastructure` | `Persistence/InterestDbContext` (schema `engagement`, table `InterestRequests`), `Persistence/Configurations/`, `Persistence/Migrations/`, `Repositories/` (EF Core, SQL Server), `InterestInfrastructureRegistration` | Domain, DataLayer |
| `Matrimony.Interest.Api` | `Endpoints/`, `InterestApiRegistration` | BusinessLogicServices, DTOs, Infrastructure |
| `Matrimony.Interest.Mcp` | `Tools/`, `InterestMcpRegistration` | BusinessLogicServices, DTOs, Infrastructure |

## REST endpoints

| Method | Route | Service method |
|--------|-------|----------------|
| GET | `/api/interests` | `ListAsync` |
| GET | `/api/interests/{id}` | `FindAsync` |
| POST | `/api/interests` | `CreateAsync` |
| GET | `/api/interests/statistics` | `CalculateStatisticsAsync` |

## MCP tools

| Tool | Read-only | Service method |
|------|-----------|----------------|
| `interest_list` | Yes | `ListAsync` |
| `interest_find` | Yes | `FindAsync` |
| `interest_create` | No | `CreateAsync` |
| `interest_calculate_statistics` | Yes | `CalculateStatisticsAsync` |

## Contracts implemented for other bricks

| Contract (SharedKernel) | Implementation | What it returns |
|-------------------------|----------------|-----------------|
| `IInterestConnectionReader` | `InterestConnectionReader` | Whether two members have an active connection. |
| `IInterestHistoryReader` | `InterestHistoryReader` (INT-43) | The distinct user ids a member has contacted in either direction: every open request, plus Accepted and Declined (`InterestHistoryRules.ContactedStatuses`). Withdrawn, Expired, Cancelled and Blocked requests are left out. Ids only, never statuses, messages or dates. Used by Search to hide already-contacted profiles (SRCH-36). |

## Cycle 1 rules

- **Polite decline reasons (INT-40).** `POST /api/interests/{id}/decline` (and the `/members/{memberUserId}` mount) takes an optional `reasonCode` from `InterestDeclineReasons`: `NOT_MY_PREFERENCE`, `LOCATION`, `FAMILY_DECISION`, `ALREADY_IN_TALKS`, `OTHER` (case-insensitive). Any other code returns `interest.invalid_reason` (400) and the interest stays open. The reason is stored on the `InterestReply` and, with any decline text, on a `Decline` `InterestMessage`. The receiver, their delegates and staff acting for them see the reason (`declineReasonCode` and the message); the sender only ever sees the fixed kind message "They have decided not to take this forward. We wish you the very best." (`InterestMessageMapper`, `DescribeVisibleReply`). Events keep ids and status only.
- **Alerts (INT-44).** `InterestNotificationSubscriber` publishes interest events through `INotificationRequestPublisher` (routes in `InterestAlertRoutes`), de-duplicated by outbox message id and linking to `/interests`. No names, messages or decline reasons are sent. The Public Portal `/interests` screen refreshes on live `interest.*` notifications.
- **Reply nudge (INT-42).** `InterestPolicySettings` has `ReplyNudgeThreshold` (default 10, 0 turns it off, at most 500) and `ReplyNudgeAfterDays` (default 3, 1 to 30), stored as `Settings_ReplyNudgeThreshold` / `Settings_ReplyNudgeAfterDays` on `InterestPolicies` (migration `AddReplyNudgePolicy`, existing rows get 10 and 3). A send is refused with `interest.reply_pending` (409, details `overdueCount`, `threshold`, `afterDays`) when the sender has at least the threshold of received interests waiting for their reply (Pending or ResponseReceived, not expired) for longer than the days (`InterestReplyNudgeRules`, checked by `InterestReplyNudgeGuard` in the send path). Self and Family sends are checked; Matchmaker and Admin sends bypass and write an `interest.reply_nudge_bypassed` audit entry. Tenant and branch policies may only tighten (a non-zero threshold not above the parent's, or turning it on when the parent is off; days not above the parent's), otherwise `interest.policy_too_loose` (400). `GET /api/interests/summary` returns `awaitingReplyCount`, `overdueReplyCount`, `isSendingPaused`, `replyNudgeThreshold` and `replyNudgeAfterDays`; the Engagement settings (`/api/interests/settings`) edit the two platform values. Public Portal Interests shows `ReplyPendingBanner`; Metadata Portal Engagement shows the two fields.
- **Cards follow `availableActions` (INT-41).** The shared `InterestCard` (`@matrimony/ui`) renders buttons only from the server's `availableActions` (`interestActionMapper`: Accept, Decline, Withdraw, Send a reminder, Ask for more information, Answer their question) and never derives them from status, so expired and other final interests show no buttons. Decline opens `DeclineReasonSheet`; the two information actions open `InterestMessageSheet`. The Public Portal routes each action through `useInterestActions` / `interestMutationMapper` and refetches after success or an `interest.invalid_transition` race. The Data Entry Portal uses the same card for assisted members.
