# System 01: Member Onboarding & Lifecycle

This system tracks one onboarding case per member, from registration to a published profile. The code is in `src/Systems/01.MemberOnboarding` and the data is in schema `onboarding`.

## Participating bricks

| Brick | Read through | Changed through |
|-------|--------------|-----------------|
| Member | `IMemberAccountService.FindMineAsync`, `IMemberConsentReader`, `IMemberPlacementReader` | none: registration stays in the Member screens |
| Profile | `IProfileEditingService.FindAsync` (missing fields, section completion, photos, status) | `IProfileLifecycleService` submit, approve, reject |
| Preferences | `IPartnerPreferenceService.FindMineAsync` | none |
| Subscription | `IMembershipTierReader` (optional plan step) | none |
| Notification | none | `INotificationDispatcher` (`onboarding.status_changed`) |

## Workflow v1 (`OnboardingWorkflow`)

| Step | Done when | Can be overridden |
|------|-----------|-------------------|
| Account registration | always (signed in) | no |
| Member details | a member record exists | no |
| Personal profile | the profile has no missing mandatory fields | no |
| Education and career | the Career or Education section is complete | yes |
| Partner preferences | preferences are saved | yes |
| Photos and documents | at least one photo that isn't rejected | yes |
| Consent and privacy | Terms and Privacy consents are active | yes |
| Submit for review | the profile was submitted | no |
| Verification | at least one photo is approved | yes |
| Approval | the profile was approved once | no |
| Publication | the profile is published | no |
| Membership plan (optional) | a paid plan is active | yes |

**Status** follows the bricks, in this order of priority:
- Suspended (member suspended or closed, profile suspended or archived)
- ResubmissionRequired (profile rejected)
- Published
- Approved (approved before but not published now)
- UnderVerification or UnderReview (profile submitted, depending on photo approval)
- ProfileInProgress, MemberCreated, AccountCreated
- Cancelled is set by staff and stops further evaluation.

**Approval gate:** `POST /api/onboarding/members/{id}/approve` refuses with `onboarding.not_ready` until every required step before Approval is done or overridden. Only then does it call the Profile brick.

**Events:** profile and member outbox events refresh the case. A refresh writes only when something changed, and the request path retries on a concurrent change.

## API

| Method | Route | Policy |
|--------|-------|--------|
| GET | `/api/onboarding/me` | signed in |
| POST | `/api/onboarding/me/start`, `/me/submit` | signed in |
| GET | `/api/onboarding/cases?status=` | `ONBOARDING.CASE.VIEW`, filtered to the staff scope |
| GET | `/api/onboarding/members/{id}` | `ONBOARDING.CASE.MANAGE` or delegated profile access |
| POST | `/members/{id}/start`, `/submit` | `ONBOARDING.CASE.MANAGE` or delegated profile access |
| POST | `/members/{id}/assign`, `/cancel` | `ONBOARDING.CASE.MANAGE` |
| POST | `/members/{id}/override` | `ONBOARDING.CASE.OVERRIDE` (supervisors); reason required |
| POST | `/members/{id}/approve`, `/reject` | `PROFILE.REVIEW.APPROVE` |

## Screens

- **Public Portal › Onboarding:** progress, steps with links, open issues, history, and submit.
- **Data Entry › Onboarding:** a case list with a status filter, and a case screen with assign, submit, approve, reject, override and cancel.

## Tests

- 17 unit tests are in `tests/Matrimony.MemberOnboarding.Tests`.
- A 16-step API smoke run covers start, evaluation, submit, the verification block, overrides and permissions, approval to Published, scoped lists, unpublish and cancel.
