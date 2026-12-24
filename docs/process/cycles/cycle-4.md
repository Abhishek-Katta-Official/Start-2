# Cycle 4: scope and implementation plan

Lifecycle step 3 ([DELIVERY-LIFECYCLE.md](../DELIVERY-LIFECYCLE.md)), written 2026-12-24. Theme: a matchmaker who works with your permission. A member knows who looks after them, decides what that person may do in their name, answers proposed matches and reads what was done. Staff rights that reached further than that are closed.

Inputs: [gaps.md](../../market/gaps.md) section 10, [competitors.md](../../market/competitors.md) cycle 4, [12-matchmaker.md](../../specs/12-matchmaker.md), [matchmaker-brick.md](../../gaps/matchmaker-brick.md), and the open finding QA-20261224-21.

## 1. Scope

| Item | Stories | Points | Brick |
|------|---------|--------|-------|
| CY4-6 Close our own access gaps | MM-01, MM-14, INT-46, SH-41, MEM-35 | 12 | 12, 07, 08, 02 |
| CY4-2 Assignment with history and reason | MM-02 | 8 | 12 Matchmaker, 02 Member |
| CY4-1 Permission action by action | MM-03, MM-12 | 10 | 12 Matchmaker, Public Portal |
| CY4-3 Proposed matches the member answers | MM-07, MM-08 | 8 | 12 Matchmaker, both portals |
| CY4-4 Activity the member can read | MM-15 | 3 | 12 Matchmaker |
| CY4-5 Caseload limit | MM-11 | 3 | 12 Matchmaker |
| Matchmaker desk and workload screens | MM-04, MM-13 | 8 | Data Entry Portal |
| CY4-7 Reading a chat clears its notification | CHAT-18 | 1 | 09 Chat, 18 Notification |

15 stories, 53 points *(estimate)*. All come from open rows of the gap files or from findings.

**Not in this cycle:** tasks with SLA (MM-10, needs branch hours), introductions, performance reports, delegation for profile and preference edits (staff data entry stays governed by permissions and scope), delegation for pinning and hiding matches in Curate, matchmaker specialisations and employee codes.

## 2. Decisions

- **D1. Three delegated actions.** `interest.send` (send, withdraw, remind, ask for information), `interest.answer` (accept, decline, answer information), `shortlist.manage` (view, add, remove). Nothing is allowed by default. Constants: `DelegatedActions` in SharedKernel.
- **D2. Who may act.** Only the matchmaker of the active assignment, with an active permission that includes the action. Every other staff account, platform administrators included, is refused with `matchmaker.permission_missing` (403).
- **D3. How permission is given.** The member gives it in the Public Portal, or a relative with communication access does. For members who come to the branch or call, the assigned matchmaker records it with the method and a note; the member is notified and sees who recorded it. If the member withdrew the last permission themselves, only the member can give it again.
- **D4. Permission ends** when withdrawn, after its days run out (30, 90 or 180; default 90), or when the assignment ends. Checked on every action, no caching.
- **D5. Changing a permission** closes the old record and adds a new one, so history stays.
- **D6. Assignment.** One active assignment per member. The Matchmaker brick is the source of truth; `MemberAccount.MatchmakerId` follows it. A new assignment ends the old one with a reason. Members and staff keep using the Member `/bureau` endpoints, which now call `IMatchmakerAssigner`.
- **D7. Caseload.** `CapacityLimit` per matchmaker, default 100. A full matchmaker is refused with `matchmaker.capacity_reached`; a supervisor raises the limit, which is recorded.
- **D8. Proposals** are shown to the member at once, end after 14 days without an answer, and never notify or contact the candidate. Saying Interested does not send an interest.
- **D9. Schema.** Tables move from `crm` to `matchmaker`. The migration history table stays in `crm`, so databases that already ran the older migrations continue.
- **D10. Existing members** with a matchmaker get an assignment at start-up through `IAssistedMemberSource`. They get no permission; their matchmaker must ask.

## 3. Contracts (SharedKernel `Matchmaking/`)

| Contract | Implemented by | Used by |
|----------|----------------|---------|
| `IMatchmakerDelegationReader` (`RequireAsync` extension) | 12 Matchmaker | 07 Interest, 08 Shortlist |
| `IMatchmakerAssigner`, `IMatchmakerDirectory` | 12 Matchmaker | 02 Member |
| `IAssistedMemberSource` | 02 Member | 12 Matchmaker |
| `IMatchmakerEventSubscriber` | 02 Member (follows the assignment), 12 Matchmaker (notifications) | 12 Matchmaker |
| `INotificationReadMarker` (`Notifications/`) | 18 Notification | 09 Chat |

## 4. API

All under `/api/matchmakers`, JSON in camelCase. Dates are ISO-8601.

| Route | Who | Body / result |
|-------|-----|---------------|
| `GET /?branchId=` | signed in | `MatchmakerListing[]`: `id, branchId, displayName, languages, yearsOfExperience, hasRoom` (no user or tenant id) |
| `GET /{id}` | signed in | `MatchmakerListing` |
| `GET /me`, `GET /statistics` | staff | unchanged |
| `GET /records` | staff | matchmaker records with user ids, for staff screens |
| `GET /my-service` and `GET /members/{memberUserId}/service` | member; relative with communication access | `MatchmakerService` |
| `PUT .../permission` | same | `{ actions: string[], days: 30\|90\|180 }` → `MatchmakerService` |
| `DELETE .../permission` | same | → `MatchmakerService` |
| `POST .../change-request` | same | `{ reason: string }` (5-500 characters) → `MatchmakerService` |
| `POST .../proposals/{proposalId}/answer` | same | `{ isInterested: boolean, reasonCode?: string, note?: string }` → `MatchmakerService` |
| `GET /desk/members?scope=mine\|all` | `MATCHMAKER.WORKSPACE.VIEW`; `all` needs `MATCHMAKER.ASSIGNMENT.VIEW` and returns the caller's scope | `DeskMember[]` |
| `GET /desk/members/{memberUserId}` | assigned matchmaker, or `MATCHMAKER.ASSIGNMENT.VIEW` in scope | `DeskMemberDetail` |
| `POST /desk/members/{memberUserId}/permission` | assigned matchmaker with `MATCHMAKER.DELEGATION.RECORD` | `{ actions, days, method: 'InPerson'\|'Phone', note }` (note 5-500) → `DeskMemberDetail` |
| `POST /desk/members/{memberUserId}/permission/withdraw` | same, or supervisor | → `DeskMemberDetail` |
| `POST /desk/members/{memberUserId}/proposals` | assigned matchmaker with `MATCHMAKER.PROPOSAL.CREATE` | `{ candidateUserId, reason }` (reason 10-500) → `DeskMemberDetail` |
| `POST /desk/members/{memberUserId}/proposals/{proposalId}/withdraw` | same | → `DeskMemberDetail` |
| `POST /desk/members/{memberUserId}/assignment` | `MATCHMAKER.ASSIGNMENT.MANAGE` in scope | `{ matchmakerId, reason }` (reason 5-500) → `DeskMemberDetail` |
| `GET /desk/workload` | `MATCHMAKER.ASSIGNMENT.VIEW` in scope | `MatchmakerWorkload[]` |
| `PUT /desk/workload/{matchmakerId}` | `MATCHMAKER.CAPACITY.MANAGE` in scope | `{ capacityLimit }` (1-500) → `MatchmakerWorkload[]` |

Response shapes:

```ts
MatchmakerService { assignment: Assignment | null; permission: Permission | null; actions: ActionOption[]; dayOptions: number[]; answerReasons: { code, title }[]; proposals: Proposal[]; activity: Activity[]; pastAssignments: Assignment[] }
Assignment { id, matchmakerId, displayName, languages, yearsOfExperience, assignedOn, endedOn: string|null, endReason: string|null, changeRequestedOn: string|null }
Permission { id, actions: string[], method: 'Online'|'InPerson'|'Phone', note: string|null, recordedByName: string|null, grantedOn, expiresOn }
ActionOption { code, title, description }
Proposal { id, candidateUserId, profileId: string|null, displayName, age: number|null, city: string|null, highestEducation: string|null, occupation: string|null, isAvailable: boolean, reason, status: 'Presented'|'Interested'|'NotInterested'|'Withdrawn'|'Expired', presentedOn, expiresOn, answeredOn: string|null, answerReason: string|null, answerNote: string|null }
Activity { id, action, title, actorName: string|null, targetUserId: string|null, targetName: string|null, occurredOn }
DeskMember { memberUserId, displayName, matchmakerId, matchmakerName, assignedOn, allowedActions: string[], permissionExpiresOn: string|null, openProposalCount, changeRequestedOn: string|null, changeRequestReason: string|null }
DeskMemberDetail { member: DeskMember; isMine: boolean; canRecordPermission: boolean; permission: Permission|null; actions: ActionOption[]; dayOptions: number[]; proposals: Proposal[]; activity: Activity[]; pastAssignments: Assignment[] }
MatchmakerWorkload { matchmakerId, branchId, displayName, activeCount, capacityLimit, changeRequestCount }
```

Errors: `matchmaker.not_found` 404; `matchmaker.forbidden`, `matchmaker.permission_missing` 403; `matchmaker.conflict`, `matchmaker.capacity_reached`, `matchmaker.permission_withdrawn`, `matchmaker.proposal_closed`, `matchmaker.proposal_open` 409; validation 400 (`matchmaker.not_active`, `matchmaker.wrong_branch`, `matchmaker.action_unknown`, `matchmaker.days_unknown`, `matchmaker.reason_required`, `matchmaker.note_required`, `matchmaker.candidate_unavailable`).

A supervisor who is not the member's matchmaker sees `change request`, permission and activity, and can assign; they cannot propose or record permission.

`changeRequestReason` is empty for the matchmaker it is about. `answerReason` is the readable title of the reason.

## 5. Migrations

| Migration | Brick |
|-----------|-------|
| `AddMatchmakerService` | Matchmaker: moves `MatchmakerStaff` to schema `matchmaker`, adds `CapacityLimit`, assignments, delegations, proposals, activity, outbox |
| `AddMatchmakerPermissions` | Identity: seeds six `MATCHMAKER.*` permissions |
| `AddMatchmakerNotifications` | Notification: seeds the message templates |

## 6. Result

Built and tested on 2026-12-24. An independent review found 3 high, 6 medium and 8 low problems; all high and medium ones are fixed except one remainder of the crash case, listed in [matchmaker-brick.md](../../gaps/matchmaker-brick.md). Tests: [findings-2026-12-24-cycle-4.md](../../qa/findings-2026-12-24-cycle-4.md). MM-01 stays in progress: there is no screen or API yet to create, edit or suspend a matchmaker. Demo: `npm run demo:matchmaker`, 13 chapters in two windows.
