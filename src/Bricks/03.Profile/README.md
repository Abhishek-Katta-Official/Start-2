# 03 - Profile

**Group:** Identity & Member
**Main entity:** `MemberProfile` (aggregate root; the spec calls it `Profile`, but the brick-name rule keeps the class name)
**REST route:** `/api/profiles`
**MCP tool prefix:** `profile_`

## Responsibility

The member's matrimonial profile: personal, family, education, career and income, religion and lifestyle, horoscope, contact, photos and private documents. It also covers the profile lifecycle, versions, completion and quality, field configuration, and the privacy projection that other members see. Login lives in Identity, membership in Member, and partner criteria in Preferences.

Specification: Confluence "Brick 03 — Profile: Detailed Functional & Technical Requirements". Jira stories PRF-01 to PRF-39 are in `jira/plan/backlog/07-profile.json`. Gaps are listed in [docs/gaps/profile-brick.md](../../../docs/gaps/profile-brick.md), and the detailed requirements are in [REQUIREMENTS.md](REQUIREMENTS.md).

## Model

| Entity | Table | Purpose |
|--------|-------|---------|
| `MemberProfile` | `profile.MemberProfiles` | One profile per member (`OwnerUserId`), with these columns:<br>- `ProfileNumber` (`PRF-000001`, from the `profile.ProfileNumbers` sequence), `ProfileFor` and `ManagedBy`<br>- `Status`, `VersionNumber`, `PublishedVersionNumber`<br>- `CompletionPercent`, `QualityScore`, `IsReviewRequired`<br>- Sections stored as complex-type columns: Basic, Personal, Family, Career, Lifestyle, Horoscope, Contact |
| `ProfileEducation` | `profile.ProfileEducations` | Qualifications; exactly one is primary |
| `ProfileVersion` | `profile.ProfileVersions` | A JSON snapshot taken on every accepted change |
| `ProfileMedia` | `profile.ProfileMedia` | Photos. Moderation status `Pending`, `Approved` or `Rejected`; visibility `Public`, `Registered`, `Matches`, `OnRequest` or `Private`; one primary photo |
| `ProfileDocument` | `profile.ProfileDocuments` | Private evidence documents with review status |
| `ProfileFieldSetting` | `profile.ProfileFieldSettings` | Field overrides at platform, tenant and branch level |
| `PhotoAccessRequest` | `profile.PhotoAccessRequests` | A member asking to see another member's `OnRequest` photos: owner, requester, who asked (`RequestedByUserId`, a delegate or staff), status `Pending`/`Approved`/`Declined`/`Withdrawn`/`Revoked`, decision time and actor. A filtered unique index (`UX_PhotoAccessRequests_OpenPair`) allows one open (Pending or Approved) request per pair |
| `ProfileOutboxMessage` | `profile.ProfileOutboxMessages` | Events published to `IProfileEventSubscriber` after commit |

## Rules (`Domain/Rules`)

- **Lifecycle:** Draft → Submitted → Published or Rejected. From there a profile can move to Unpublished (and back to Published), Archived (and back through Restore), or Suspended.
- **High-impact changes:** if a member or delegate changes gender, date of birth or marital status after approval, the profile goes back to review.
- **Editing rules:** Archived profiles can't be edited. Submitted and Suspended profiles are locked for members but staff can still edit them.
- **Validation:** `PersonalDetailRules`, `FamilyDetailRules`, `IncomeRules`, `EducationRules` and the Horoscope pada range. Errors carry field codes, such as `basic.dateOfBirth: …`.
- **Field configuration:**
  - `ProfileFieldCatalogue` defines each field's code, section, kind, sensitivity, protection and platform limits.
  - `ProfileFieldConfigurationRules` resolves platform → tenant → branch.
  - `ProfileFieldGuardrails` rejects anything that loosens a higher level or breaks platform policy.
  - `ProfileFieldValidation` enforces editability, ranges, lengths and patterns. Staff may change fields that members can't.
- **Completion and quality:**
  - `ProfileCompletion` weights each section by its required fields; optional fields never lower it.
  - `ProfileQuality` scores required fields, consistency (`ProfileConsistency`), an approved photo, an About me of 50+ characters, and education plus career.
- **Photo visibility (`ProfilePhotoVisibilityRules`, `ProfilePhotoExposureRules`):** one rule decides what another member sees, for the profile view and for `/photos/{id}/content` alike. Only approved photos of a published profile are shared. `Public` and `Registered` photos are shown to every member the PrivacySafety `profile.view` decision allows; `Matches` photos only while `IInterestConnectionReader.AreConnectedAsync(owner, viewer)` is true (read live on every request); `OnRequest` photos only to a requester with an approved photo request; `Private` photos never. Owners, delegates with Profile access and staff with `PROFILE.MEDIA.VIEW` in scope keep full access. The view reports `photoAccess` (`Visible`, `AfterConnection`, `RequestAvailable`, `RequestPending`, `RequestDeclined`, `None`) and `hiddenPhotoCount`, never why a photo is hidden; private photos are not counted.
- **Photo requests (`PhotoAccessRequestLifecycle`, `PhotoAccessRequestPolicy`):** Pending → Approved, Declined or Withdrawn; Approved → Revoked; the rest are final. Asking again returns the open request. After a decline or revoke the requester waits 30 days (`profile.photo_request_cooldown`, 409); at most 10 requests a UTC day (`profile.photo_request_limit`, 429). A profile without an approved `OnRequest` photo, not published, the requester's own, or refused by `profile.view` gives the neutral `profile.photo_request_unavailable` (404). Only the owner, a delegate with Profile access or staff with `PROFILE.MEDIA.MODERATE` in scope decide; only the requester side withdraws. An approval reveals `OnRequest` photos to that requester only. `MemberBlocked` (`ProfilePrivacySafetySubscriber`) revokes open requests in both directions. Events `PhotoAccess*` go to the outbox (ids and status only); in-app notices `profile.photo_request` (owner) and `profile.photo_request_approved` (requester), none on decline.
- **Uploads:** `FileSignatures` and `ProfileMediaRules` accept JPG, PNG or WebP photos up to 5 MB (at most 10), and PDF, JPG or PNG documents up to 10 MB.

## REST endpoints

The same workspace routes exist for `/api/profiles/me` (the signed-in member) and for `/api/profiles/members/{memberUserId}`. The member routes use the policy `PermissionOrMemberAccess(PROFILE.UPDATE, Profile)`: staff need the permission and the member inside their scope, and family managers need delegated profile access. A save can send `If-Match: "<versionNumber>"`; a stale version returns 409.

| Method | Route (under the workspace) | Purpose |
|--------|-----------------------------|---------|
| GET / POST | `/` | Read the profile; create it (`profileFor`). A second create returns 409 |
| PUT | `/basic`, `/personal`, `/family`, `/career`, `/lifestyle`, `/horoscope`, `/contact` | Save one section |
| POST / PUT / DELETE | `/education`, `/education/{id}` | Qualifications |
| POST | `/submit`, `/publish`, `/unpublish`, `/archive` | Lifecycle |
| POST | `/restore` (members route only) | Restore an archived profile. Needs `PROFILE.RESTORE` |
| GET / POST | `/versions`, `/versions/{n}/restore` | Version history |
| GET | `/preview`, `/configuration` | Privacy projection; effective field configuration |
| GET / POST / PUT / DELETE | `/photos`, `/photos/{id}/visibility`, `/photos/{id}/primary`, `/photos/reorder`, `/photos/{id}` | Photos (upload as multipart `file` + `kind`) |
| GET / POST / DELETE | `/documents`, `/documents/{id}` | Private documents |

The remaining endpoints sit directly under `/api/profiles`:

| Method | Route | Purpose |
|--------|-------|---------|
| GET | `/{id}`, `/{id}/view`, `/`, `/statistics` | Card, privacy-filtered view, staff list, statistics |
| POST | `/search`, `/staff-search` | Search |
| GET / POST | `/review-queue`, `/{id}/approve`, `/{id}/reject` | Review. Needs `PROFILE.REVIEW.APPROVE` |
| GET / POST | `/photos/review-queue`, `/photos/{id}/approve`, `/photos/{id}/reject` | Photo moderation. Needs `PROFILE.MEDIA.MODERATE` |
| GET / POST | `/documents/review-queue`, `/documents/{id}/approve`, `/documents/{id}/reject` | Document review. Needs `PROFILE.DOCUMENT.MODERATE` |
| GET | `/photos/{id}/content`, `/documents/{id}/content` | Protected file content. Access is checked per viewer |
| POST | `/{profileId}/photo-requests`, `/{profileId}/photo-requests/{requestId}/withdraw` | Ask to see a profile's On request photos; withdraw a pending request (signed in) |
| GET / POST | `/me/photo-requests?direction=Incoming\|Outgoing&status=`, `/me/photo-requests` (body `profileId`), `/me/photo-requests/{requestId}/approve\|decline\|revoke\|withdraw` | Photo requests inbox; the same under `/members/{memberUserId}/photo-requests` with `PermissionOrMemberAccess(PROFILE.MEDIA.MODERATE, Profile)` |
| GET | `/configuration/fields?tenantId&branchId` | Effective field configuration |
| GET / PUT | `/configuration/{Platform\|Tenant\|Branch}?scopeId=` | Overrides at one level. Needs `PROFILE.CONFIG.VIEW` or `PROFILE.CONFIG.MANAGE` |

## MCP tools

These tools are read-only: `profile_list`, `profile_find`, `profile_review_queue`, `profile_search`, `profile_calculate_statistics`, `profile_list_versions`, `profile_list_effective_fields`, `profile_list_photo_requests`. `profile_decide_photo_request` approves, declines or revokes a request as the owner.

## Tests

- `tests/Matrimony.Profile.Tests` holds the lifecycle, section rule, configuration guardrail, completion, quality and upload tests.

## Portal screens

- `ProfileViewCard` shows the server's `photoAccess` state through `ProfilePhotoAccessNotice` ("Photos visible after you connect", "Request photo", "Request pending", "Not available right now"); it never computes visibility itself.
- `PhotoRequestInbox` (Received and Sent tabs; Approve, Decline, Revoke with confirmation, Withdraw) appears in the Photos tab of `ProfileManagementPanel`, in the "Photo requests" tab of `MemberWorkspace`, and on the Public Portal screen `/photo-requests`.
