# Cycle 5: scope and implementation plan

Lifecycle step 3 ([DELIVERY-LIFECYCLE.md](../DELIVERY-LIFECYCLE.md)), written 2026-12-24. Theme: branches that are run properly. A bureau can add, open, pause and close its branches, members see when a branch is open, and nobody is moved to another branch without being asked.

Inputs: [gaps.md](../../market/gaps.md) section 11, [competitors.md](../../market/competitors.md) cycle 5, [11-branch.md](../../specs/11-branch.md), [branch-brick.md](../../gaps/branch-brick.md), and the open rows MM-01 and MM-02 of [matchmaker-brick.md](../../gaps/matchmaker-brick.md).

## 1. Scope

| Item | Stories | Points | Brick |
|------|---------|--------|-------|
| CY5-1 A branch record with a lifecycle | BR-01, BR-02 | 10 | 11 Branch |
| CY5-2 People at a branch, matchmaker records | BR-03, MM-01 (rest) | 5 | 11 Branch, 12 Matchmaker, 01 Identity |
| CY5-3 Moves that are asked, accepted and refusable | BR-05, BR-09 | 11 | 11 Branch, 02 Member, portals |
| CY5-4 Opening hours and a branch finder | BR-07, BR-13 | 8 | 11 Branch, Public Portal |
| CY5-5 Branch screens for staff | BR-08 | 5 | Data Entry Portal |
| CY5-6 Permissions, scope, and repair of interrupted saves | BR-11, MM-16 | 6 | 11, 12, 01 |

11 stories, 45 points *(estimate)*. All come from open rows of the gap files.

**Not in this cycle:** moving many members at once when a branch closes, settings that a branch inherits from its bureau, distance and map, tasks with SLA (now possible, because hours exist), notifications to supervisors, branch screens in the Metadata Portal, performance figures.

## 2. Decisions

- **D1. Who chooses.** A member chooses and changes their own branch freely. Staff may place a member who has no branch. Staff who want to move a placed member must ask.
- **D2. Who accepts.** Someone with `BRANCH.MEMBER.TRANSFER.APPROVE` at the receiving branch, never the person who asked. The bureau's own administrators may accept for any branch of the bureau.
- **D3. The member can stay.** While a move is open, the member, or a relative who may speak for them, can refuse it. No reason is needed. The member is told when a move is asked and when it is done.
- **D4. What ends.** An accepted move ends the matchmaker and the permission, as in cycle 4. The member chooses a new matchmaker at the new branch.
- **D5. Finished once.** Accepting saves the answer first and then moves the member. If the second save is interrupted or meets another change, the hourly job finishes it. Only a real refusal marks a move as failed.
- **D6. Open moves follow the member.** A move ends by itself after 30 days, when the member changes branch, and when the membership is closed, merged or asked to be deleted. A deletion request also erases the words.
- **D7. Lifecycle.** Draft, Active, Suspended (shown as Paused), Closed. The spec's Inactive is the same as Suspended. Closing is final and needs an empty branch: no members, matchmakers, staff with access or open moves.
- **D8. Staff access stays in Identity.** The branch shows who has a role there; it does not keep a second list.
- **D9. Hours.** Weekly periods in the branch's time zone, periods past midnight, closed dates. Without hours the member reads "Ask the branch for its hours". The API sends the next change with the branch's own offset, so portals never need time zone data.
- **D10. Old copies.** Every change of a branch or matchmaker record carries the revision the person saw. An old copy is refused, and the form says so without losing what was typed.
- **D11. Schema** stays `tenant`, shared with the Tenant brick, because existing databases use it. Accepted exception.

## 3. Contracts (SharedKernel)

| Contract | Implemented by | Used by |
|----------|----------------|---------|
| `IMemberBranchMover`, `MemberBranchMoveBusyException` | 02 Member | 11 Branch |
| `IBranchWorkCounter` (many) | 02 Member, 12 Matchmaker, 01 Identity, 11 Branch | 11 Branch |
| `IBranchStaffReader` | 01 Identity | 11 Branch |
| `IBranchEventSubscriber` | 11 Branch (notifications) | 11 Branch |
| `IAssistedMemberCorrector` | 02 Member | 12 Matchmaker |

## 4. API

| Route | Who |
|-------|-----|
| `GET /api/branches`, `GET /api/branches/{id}` | signed in; open branches with their hours |
| `GET\|POST /api/branches/desk`, `GET\|PUT /desk/{id}`, `PUT /desk/{id}/hours`, `POST /desk/{id}/activate\|suspend\|close` | `BRANCH.*` inside the staff scope |
| `GET\|POST /api/branches/transfers`, `POST /transfers/{id}/accept\|decline\|cancel` | `BRANCH.MEMBER.TRANSFER.*` |
| `GET /api/branches/transfers/mine`, `POST /mine/{id}/refuse` (`?memberUserId=`) | the member, or a relative with communication access |
| `GET\|POST /api/matchmakers/desk/records`, `PUT /{id}`, `POST /{id}/pause\|resume\|archive`, `GET /{id}/history` | view: `MATCHMAKER.ASSIGNMENT.VIEW`; change: `MATCHMAKER.RECORD.MANAGE` |

`POST /api/members/{id}/branches` and `/branches/transfer` refuse to move a placed member (`member.move_needs_request`), and a bureau transfer to the member's own bureau is refused.

## 5. Migrations

| Migration | Brick |
|-----------|-------|
| `AddBranchManagement` | Branch: new columns, hours, moves, history, outbox. Existing branches get a code, a time zone and a status (Pending becomes Draft, Archived becomes Closed), and one head office per bureau |
| `AddBranchPermissions` | Identity: eight `BRANCH.*` permissions and `MATCHMAKER.RECORD.MANAGE` |
| `AddMatchmakerRecords`, `AddMatchmakerRevision` | Matchmaker: one open record per person, revision |
| `IndexMemberPlacement` | Member: indexes on branch and matchmaker |
| `AddBranchNotifications` | Notification: two message templates |

## 6. Result

Built and tested on 2026-12-24. An independent review found 11 problems and the browser tests 3 more, one of them an older defect in how six bricks run follow-up work; all are fixed. Tests and findings: [findings-2026-12-24-cycle-5.md](../../qa/findings-2026-12-24-cycle-5.md). Demo: `npm run demo:branches`.
