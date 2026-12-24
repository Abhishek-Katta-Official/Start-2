# Cycle 3: scope and implementation plan

Lifecycle step 3 ([DELIVERY-LIFECYCLE.md](../DELIVERY-LIFECYCLE.md)), written 2026-12-24. Theme: trust you can see. A member can have their age, education or job compared with a document, and others read exactly what was compared, how and when. The cycle also closes access gaps found in our own code.

Inputs: [gaps.md](../../market/gaps.md) section 9, [competitors.md](../../market/competitors.md) cycle 3, [16-verification.md](../../specs/16-verification.md), the brick gap files, and the open finding QA-20261213-6.

## 1. Scope

| Item | Stories | Brick |
|------|---------|-------|
| CY3-1 Say what was checked | VER-01, VER-02, VER-08, VER-11 | 16 Verification, 03 Profile |
| CY3-2 Consent before a document | VER-03 | 16 Verification |
| CY3-3 Private documents, recorded and deleted | VER-04, VER-05, VER-14 | 16 Verification, Integrations |
| CY3-4 Review desk | VER-06, VER-12 | 16 Verification, Data Entry Portal |
| CY3-5 Checks that end, second review | VER-09, VER-10 | 16 Verification |
| CY3-6 Access gaps | MEM-34, MAT-26 | 02 Member, 06 Matching, 19 Admin |
| CY3-7 Search by checked details, interest status on cards | SRCH-37 | 05 Search |
| CY3-8 Forget cached data | ID-26 | Portals |
| CY3-9 Sign in on several devices at once (found in step 6) | ID-27 | 01 Identity |

17 stories, 53 points *(estimate)*. All but SRCH-37 (3 points) come from the open rows of the gap files or from findings, so the rule that half the points fix existing gaps is met.

The stories are in `jira/plan/backlog/16-verification.json`, `05-identity.json`, `06-member.json`, `10-matching.json` and `11-search.json`.

## 2. Decisions

- **D1. Three checks only.** Age, education and job. Government ID and address stay switched off in `VerificationTypeCatalogue` until the owner decides on the law (R-47).
- **D2. No bare "Verified".** Every badge names the detail and the text says what the check does not prove. Older hard-coded "Verified" wording was removed.
- **D3. A check covers one value.** When the profile detail changes, the check ends.
- **D4. People stay apart.** Nobody reviews themselves or a request they made or uploaded for. A refusal can be reviewed once more, by another person.
- **D5. Scope.** Bureau staff review members of their own bureau. Members in no bureau are reviewed by platform staff only.
- **D6. Deletion.** A document is deleted 30 days after the decision.
- **D7. Scanner socket.** `IMalwareScanner` has a development adapter that recognises only the standard test file. It is not protection. A real scanner is R-49 and must be plugged in before members upload real documents.
- **D8. Sign-in conflicts.** Sign-in retries when another device of the same person changed the same rows. A reused code and refresh-token rotation still fail.

## 3. Contracts

`IVerificationStatusReader`, `IVerificationEventSubscriber` and `IProfileClaimReader` in SharedKernel, and `IMalwareScanner` in Integrations.Abstractions.

## 4. Migrations

| Migration | Brick | Note |
|-----------|-------|------|
| `AddVerificationCases` | Verification | Drops the unused scaffold table `VerificationRequests`. It was empty here; check it is empty in any other database before migrating. |
| `AddVerifiedDetails` | Search | Adds the checked details to the search index |
| `AddVerificationPermissions` | Identity | Seeds `VERIFICATION.*` |
| `AddVerificationNotifications` | Notification | Seeds the message templates |

## 5. Result

Tests and findings: [findings-2026-12-24-cycle-3.md](../../qa/findings-2026-12-24-cycle-3.md). Demo: `npm run demo:checks`.

Waiting for the owner: R-47 (government ID and address), R-48 (legal review of the consent wording), R-49 (malware scanner). Jira and Confluence were not synced, because the credentials file is not on the machine that ran this cycle.
