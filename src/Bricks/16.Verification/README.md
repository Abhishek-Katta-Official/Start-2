# 16 - Verification

**Group:** Trust & Platform
**Main entity:** `VerificationCase`
**REST route:** `/api/verification`
**MCP tool prefix:** `verification_`

## Responsibility

Compares one profile detail (age, education or job) with a document, and says exactly what was checked, how, when and until when. It never vouches for the whole person.

Detailed requirements: [REQUIREMENTS.md](REQUIREMENTS.md). Open items: [docs/gaps/verification-brick.md](../../../docs/gaps/verification-brick.md).

## Rules

| Rule | Where |
|------|-------|
| Types, scope statements, consent texts; government ID and address are switched off | `Domain/Rules/VerificationTypeCatalogue` |
| Status moves and open statuses | `VerificationLifecycle` |
| Limits: 5 files of 10 MB, 5 requests in 30 days, 30-day document retention, 30-day appeal, 24-hour review hold, 30-day renewal window | `VerificationPolicy` |
| Nobody reviews a check about themselves, or one they asked for or uploaded to | `ReviewerRules` |
| Refusal reasons and the exact text the member reads | `VerificationReasonCodes` |

## REST endpoints

| Method | Route | Who |
|--------|-------|-----|
| GET | `/api/verification/me` | Member: types and cases |
| POST | `/me/cases`, `/me/cases/{id}/evidence`, `/me/cases/{id}/submit`, `/withdraw`, `/appeal` | Member |
| DELETE | `/me/cases/{id}/evidence/{evidenceId}` | Member |
| same | `/api/verification/members/{memberUserId}/...` | Family manager with profile access, or staff with `VERIFICATION.CASE.CREATE` in scope |
| GET | `/admin/queue`, `/admin/cases/{id}` | `VERIFICATION.REVIEW.QUEUE`, own bureau or branch |
| POST | `/admin/cases/{id}/claim`, `/admin/cases/{id}/decision` | `VERIFICATION.REVIEW.ASSIGN`, `VERIFICATION.DECISION.MAKE` |
| GET | `/admin/cases/{id}/evidence/{evidenceId}/content` | Assigned reviewer only; the opening is recorded first |
| GET | `/admin/cases/{id}/audit` | `VERIFICATION.AUDIT.VIEW` |

Members placed in no bureau are reviewed by platform staff.

## Contracts for other bricks

| Contract | Used by |
|----------|---------|
| `IVerificationStatusReader` (SharedKernel `Verification/`) | Profile view, Search projection, Matching cards |
| `IVerificationEventSubscriber` | Search projection, notifications |

The brick reads `IProfileClaimReader` (Profile), `IMemberPlacementReader` (Member) and `IStaffScopeReader` (Identity), and stores and scans files through `IFileStorage` and `IMalwareScanner`.

## Jobs

`VerificationUpkeepRunner` runs hourly: reminds before a job check ends, ends it after 12 months and deletes documents 30 days after a decision. A profile change runs `VerificationClaimWatcher`, which ends a badge whose detail changed.

## MCP tools

| Tool | Read-only |
|------|-----------|
| `verification_list_current` | Yes |
