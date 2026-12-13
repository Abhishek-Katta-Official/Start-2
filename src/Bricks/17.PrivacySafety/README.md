# 17 - PrivacySafety

**Group:** Trust & Platform
**Main entities:** `MemberBlock`, `ConsentRecord`, `PrivacyPreference`, `SafetyReport`, `ModerationCase`, `SafetyRestriction`, `DataSubjectRequest`
**REST route:** `/api/privacy-safety`
**MCP tool prefix:** `privacy_safety_`
**Schema:** `privacy`

## Responsibility

The authority for consent, privacy preferences, blocks, safety reports, moderation, restrictions and data-subject requests. Other bricks ask it for decisions through SharedKernel `Safety/` contracts and never read its tables.

Detailed requirements: [REQUIREMENTS.md](REQUIREMENTS.md). Spec: [docs/specs/17-privacy-safety.md](../../../docs/specs/17-privacy-safety.md). Gaps: [docs/gaps/privacy-safety-brick.md](../../../docs/gaps/privacy-safety-brick.md).

## Projects

| Project | Contains | References |
|---------|----------|------------|
| `Matrimony.PrivacySafety.Domain` | `Entities/`, `Enums/`, `Values/`, `Rules/` (business rules, errors, permission codes), `Repositories/` (interfaces) | SharedKernel |
| `Matrimony.PrivacySafety.Models` | reserved for value objects | none |
| `Matrimony.PrivacySafety.DTOs` | `Requests/`, `Responses/` | none |
| `Matrimony.PrivacySafety.BusinessLogicServices` | `Interfaces/`, `Services/` (services and SharedKernel contract implementations), `Helpers/`, `Mappers/`, `PrivacySafetyBusinessLogicRegistration` | Domain, Models, DTOs, Integrations.Abstractions |
| `Matrimony.PrivacySafety.Infrastructure` | `Persistence/PrivacySafetyDbContext` (schema `privacy`), `Configurations/`, `Migrations/`, `Seeds/` (consent purposes and wording), `Repositories/` (EF Core, SQL Server) | Domain, DataLayer |
| `Matrimony.PrivacySafety.Api` | `Controllers/`, `PrivacySafetyApiRegistration` | BusinessLogicServices, DTOs, Infrastructure |
| `Matrimony.PrivacySafety.Mcp` | `Tools/`, `PrivacySafetyMcpRegistration` | BusinessLogicServices, DTOs, Infrastructure |

## Contracts implemented (SharedKernel `Safety/`)

| Contract | Implementation | Used by |
|----------|----------------|---------|
| `IPrivacyPolicyDecider` | `PrivacyPolicyDecider` (`profile.view`, `search.discover`, `interest.send`, `chat.send`) | Profile, Search, Matching, Interest, Chat |
| `IMemberBlockReader` | `MemberBlockReader` | Search |
| `IConsentReader` | `ConsentReader` | Onboarding, Notification |
| `ISafetyReportSubmitter` | `SafetyReportSubmitter` | Chat |
| `IActivityVisibilityReader` | `ActivityVisibilityReader`: the coarse "recently active" audience follows `LastSeenVisibility` (`ActivityAudienceMapper`); members without a stored preference get the default, Connections (PS-18) | Search |

Contracts consumed: `ISearchCandidateSource.FindAsync` (Profile, preferred display name in the blocked list), `IUserDisplayNameReader` (Identity, fallback display name), `IMemberPlacementReader` (Member, moderation scope), `IMemberEventSubscriber` (`PrivacySafetyMemberEventSubscriber` imports the registration consents carried by `MemberCreated`), and for the one-off startup `RegistrationConsentBackfill`: `IMemberConsentReader` (Member), `ISearchCandidateSource` (Profile owners) and `IMemberActivityReader` (Identity).

## REST endpoints

Member routes use `SignedIn` and always act on the caller. Staff routes use `PRIVACY.*` / `SAFETY.*` permissions and are scoped to the staff tenant by `ModerationScope`.

| Method | Route | Who |
|--------|-------|-----|
| GET, PUT | `/preferences` (PUT requires `expectedVersion`: missing → 400 `privacy_safety.expected_version_required`, stale → 409 `privacy_safety.conflict`) | member |
| GET, POST | `/blocks` (each block carries `blockedDisplayName`) | member |
| DELETE | `/blocks/{blockedUserId}` | member |
| POST | `/admin/blocks/revoke` | `PRIVACY.BLOCK.REVOKE` |
| GET | `/consents/purposes`, `/consents` | member |
| POST | `/consents`, `/consents/{recordId}/withdraw` | member |
| GET, POST | `/members/{memberUserId}/consents` | `PRIVACY.CONSENT.VIEW` / `GRANT` |
| POST | `/admin/consents/purposes/{purposeCode}/texts` | `PRIVACY.POLICY.MANAGE` |
| POST, GET | `/reports`, `/reports/{reportId}` | member |
| GET, POST | `/restrictions`, `/restrictions/{restrictionId}/appeal` | member |
| GET, POST | `/admin/moderation/queue`, `/{caseId}`, `/assign`, `/notes`, `/actions` | `SAFETY.MODERATION.*` |
| GET, POST | `/admin/restrictions`, `/pending`, `/{id}/review`, `/lift`, `/appeal-decision` | `SAFETY.MODERATION.*` |
| POST, GET | `/data-subject-requests`, `/{requestId}/cancel` | member |
| GET, POST | `/admin/data-subject-requests`, `/{requestId}/status` | `PRIVACY.DATA_REQUEST.PROCESS` |
| GET | `/admin/audit`, `/admin/decisions` | `PRIVACY.AUDIT.VIEW` |
| GET | `/statistics` | staff |

## Events

Written to `PrivacySafetyOutboxMessages` in the same save as the change and dispatched to `IPrivacySafetyEventSubscriber`s after commit (plus an hourly sweep): `MemberBlocked`, `MemberUnblocked`, `ConsentGranted`, `ConsentWithdrawn`, `SafetyRestrictionApplied`, `SafetyRestrictionRemoved`, `DataSubjectRequestCreated`, `DataSubjectRequestCompleted`, `PrivacyPreferencesChanged` (subject id and the new version in `Code`, never the values; PS-18). Events and `PrivacyAuditEntry` rows carry codes and ids only.

## MCP tools

| Tool | Read-only |
|------|-----------|
| `privacy_safety_list_consent_purposes` | Yes |
| `privacy_safety_list_moderation_queue` | Yes |
| `privacy_safety_list_restrictions` | Yes |
| `privacy_safety_decide` | Yes |
| `privacy_safety_calculate_statistics` | Yes |

## Portal screens

- Public Portal `/privacy` (privacy centre, PS-15 part 1): Visibility, Blocked and Consents tabs; linked from Profile and the navigation. api-client `privacySafetyApi`, `privacySafetyKeys`.

## Tests

`tests/Matrimony.PrivacySafety.Tests`: blocks, consent, decision rules, restrictions and appeals, moderation, data-subject requests, activity audience mapping and reader, the preferences-changed outbox message, the expected-version rule and blocked display names.
