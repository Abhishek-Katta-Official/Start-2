# Profile brick gaps

Source: `docs/specs/03-profile.md` ("Brick 03 — Profile: Detailed Functional & Technical Requirements", spec stories PF-01..PF-25, acceptance PF-001..PF-026), the brick's `REQUIREMENTS.md` and the backlog stories PRF-01..PRF-39 in `jira/plan/backlog/07-profile.json`. Every row below was checked against the code, not against earlier docs. When a gap is closed, set the story to `Done` in `jira/plan/backlog/07-profile.json`, run `npm run jira:backlog`, then remove the row.

Last reviewed: 2026-12-06 (full code check against the detailed spec).

Overall coverage: about 60% of the spec. The core aggregate, sections, versions, lifecycle, field configuration, privacy projection and media are built. Normalised child entities, lookups, configuration versioning, tenant isolation on staff and review endpoints, the suspend path and integration tests are missing.

Paths below are relative to `src/Bricks/03.Profile/` unless they start with `apps/`, `packages/` or `tests/`.

## Decisions taken (project adaptations)

| Spec | Project decision |
|------|------------------|
| .NET 8, PostgreSQL, `jsonb`, `timestamptz` | .NET 10, SQL Server schema `profile`, snapshots as JSON text, `DateTimeOffset` (CLAUDE.md wins) |
| Base route `/api/v1/profiles`, `/{profileId}/...` | `/api/profiles/me/...` and `/api/profiles/members/{memberUserId}/...` keyed by user id (the shared key between bricks). Review and moderation use `/api/profiles/{id}/approve|reject`, `/photos/{id}/...` and `/documents/{id}/...` |
| `ProfileStatus` DRAFT, IN_REVIEW, PUBLISHED, UNPUBLISHED, ARCHIVED | `Draft, Submitted, Published, Rejected, Suspended, Unpublished, Archived` (`Domain/Enums/MemberProfileStatus.cs`). Submitted = IN_REVIEW; Rejected and Suspended are extra |
| `ChangeType` CREATED, MEMBER_EDIT, MATCHMAKER_EDIT, ADMIN_EDIT, IMPORT | `Created, MemberEdit, DelegateEdit, StaffEdit, Restored` (`Domain/Enums/ProfileChangeType.cs`). There is no Import type and matchmaker and admin are not told apart |
| Separate section tables (`ProfilePersonalDetails`, `ProfileFamilyDetails`, ...) | Sections are EF complex types on `MemberProfile` (`Domain/Sections/*`); Religion lives in `LifestyleDetails`, Location in `PersonalDetails` |
| Completion weights Personal 20, Family 10, Education 10, Career 15, Religion 10, Lifestyle 10, Location 10, Horoscope 5, Photos 10 | Basic 15, Personal 15, Family 10, Education 10, Career 15, Lifestyle 15, Horoscope 5, Photos 10, Contact 5 (`Domain/Rules/ProfileFieldCatalogue.cs` `SectionWeights`) |
| `PROFILE.REVIEW` | `PROFILE.REVIEW.APPROVE` (`Domain/Rules/ProfilePermissions.cs`) |
| Admin approval configurable per tenant (decision 3) | Approval is always required today; this is gap PRF-33 |
| FluentValidation | Domain rule classes in `Domain/Rules/` that throw `BusinessRuleException` with field codes |

## What is built (verified in code)

| Spec area | Status | Evidence |
|-----------|--------|----------|
| 3.2 A1 Profile aggregate (number, ProfileFor, ManagedBy, status, completion, quality, PublishedAt, LastReviewedAt, row version, soft delete) | Done | `Domain/Entities/MemberProfile.cs`; unique `OwnerUserId` and `ProfileNumber` (`Infrastructure/Persistence/Configurations/MemberProfileConfiguration.cs`, `MemberProfileCoreMappings.cs`); `RowVersion` from `DataLayer/Conventions/EntityTypeBuilderConventions.cs`; `PRF-` sequence (`Infrastructure/Repositories/ProfileNumberSequence.cs`). There is no `CurrentVersionId`; `VersionNumber` and `PublishedVersionNumber` are used instead |
| 3.2 A2 ProfileVersion, restore creates a new version | Done | `Domain/Entities/ProfileVersion.cs`, `BusinessLogicServices/Helpers/ProfileVersionRecorder.cs`, `ProfileVersionRestorer.cs`; unique (ProfileId, VersionNumber); test `RestoringAVersionCreatesANewVersionWithTheOldValues` |
| 3.2 B Personal details | Partial | `Domain/Sections/BasicDetails.cs`, `PersonalDetails.cs`; DOB in the past, children conditional on marital status (`Domain/Rules/PersonalDetailRules.cs`); age calculated, not stored. Missing: AboutMe max 3000 is under Lifestyle; MaritalStatus and MotherTongue are enum or text, not lookups |
| 3.2 C4 Family details | Done | `Domain/Sections/FamilyDetails.cs`, `Domain/Rules/FamilyDetailRules.cs` (married ≤ count; test `MarriedBrothersCannotExceedBrothers`) |
| 3.2 C5 ProfileFamilyMember | Missing | Only father and mother name and occupation fields |
| 3.2 D Education (many, one primary) | Done | `Domain/Entities/ProfileEducation.cs`, `Domain/Rules/EducationPrimaryRule.cs`, `EducationRules.cs`, `ProfileEducationLimits.cs`; tests `OnlyOneEducationRecordIsPrimary`, `FinishedEducationCannotEndInTheFuture` |
| 3.2 E7 Career (many records) | Partial | A single `CareerDetails` complex type; no `IsPrimary` or `DisplayOrder` records (PRF-27) |
| 3.2 E8 Income (type, currency, min ≤ max, not disclosed) | Done | `CareerDetails` income fields, `Domain/Rules/IncomeRules.cs`; tests `IncomeMaximumMustBeAtLeastTheMinimum`, `NotDisclosedIncomeClearsTheAmounts` |
| 3.2 F Religion and community | Partial | `LifestyleDetails` Religion, Community, SubCommunity, Caste, Gotra, ReligiousPractice (text). Missing: SubCaste, ReligiousBelief, the dependent lookup hierarchy (PRF-37) |
| 3.2 G Lifestyle | Partial | Diet, smoking, drinking, fitness, hobbies and interests as free text. Missing: `LanguagesKnown` relation, hobby records from master data (PRF-28) |
| 3.2 H ProfileLocation (CURRENT, NATIVE, BIRTH, WORK) | Missing | Country, state and city in `PersonalDetails`; `NativePlace` text in Family; `WorkCity` in Career; no postal code and no per-location visibility (PRF-29) |
| 3.2 I Horoscope | Partial | `Domain/Sections/HoroscopeDetails.cs` (availability, birth time, accuracy, place, rashi, pada 1-4, manglik, notes); uncertainty flag `IsBirthTimeUncertain`. Missing: separate BirthDate with authorised correction, `HoroscopeDocumentId` link, Nakshatra is `lifestyle.birthStar` |
| 3.2 J Media and documents with moderation | Done | `Domain/Entities/ProfileMedia.cs`, `ProfileDocument.cs`, `Domain/Rules/FileSignatures.cs`, `ProfileMediaRules.cs` (10 photos 5 MB, 20 documents 10 MB), `PhotoPrimaryRule.cs`, `PhotoOrderRule.cs`; `BusinessLogicServices/Services/ProfileMediaService.cs`, `ProfileDocumentService.cs`; content streamed after an access check (`BusinessLogicServices/Helpers/ProfileAccessResolver.cs`); tests in `tests/Matrimony.Profile.Tests/FileUploadRuleTests.cs` |
| 3.2 K15-16 Field definition and configuration | Partial | Code catalogue of 72 fields (`Domain/Rules/ProfileFieldCatalogue.cs`), overrides `Domain/Entities/ProfileFieldSetting.cs` (label, help, placeholder, order, visible, editable, required, public, searchable, min/max value and length, pattern). Missing: `IsFilterable`, `OptionsSource`, `ControlType`, `EffectiveFrom/To`, `IsActive`, conditional rules; the (Scope, ScopeId, FieldCode) index is not unique |
| 3.2 K17 Custom field values | Missing | PRF-18 |
| 4.1 Creation (draft, initial version, conflict on second profile, `ProfileCreated` after commit) | Partial | `BusinessLogicServices/Helpers/ProfileRegistrar.cs` (`EnsureAbsentAsync`), `ProfileCreator.cs`, outbox. There is no check that a Member exists, and profiles are created lazily on any section save or upload (`ProfileLoader.FindOrCreateAsync`) |
| 4.2 Update pipeline (config, validation, If-Match, partial section, metrics, version, outbox) | Partial | `BusinessLogicServices/Helpers/ProfileSectionEditor.cs`, `ProfileEditValidator.cs`, `Domain/Rules/ProfileFieldValidation.cs`; 409 `profile.concurrent_change`. The edit channel is not recorded. `If-Match` is optional and the portals never send it for sections (see P0-6) |
| 4.3 Lifecycle | Partial | `MemberProfile.Submit/Approve/Reject/Publish/Unpublish/Archive/Restore`, `Domain/Rules/ProfileLifecycle.cs`, `ProfileReviewRules.cs`, `ProfileSubmissionRules.cs` (mandatory fields, minimum age 21/18); tests in `tests/Matrimony.Profile.Tests/ProfileLifecycleTests.cs`. `Suspended` exists but no operation sets it (P0-3) |
| 4.4 Weighted completion | Done | `Domain/Rules/ProfileCompletion.cs` (optional fields never lower it, hidden fields ignored, rejected photos do not count); tests in `ProfileCompletionTests.cs`. Weights are not configurable (PRF-33) |
| 4.5 Quality score separate from completion | Partial | `Domain/Rules/ProfileQuality.cs`, `ProfileConsistency.cs`. No duplicate or suspicious-content flags and no verification signals (PRF-36) |
| 4.6 Duplicates and high-impact changes | Partial | Second profile → conflict; DOB, gender and marital-status change after publication sends the profile back to review (`MemberProfile.ApplyBasic`; tests `ChangingDateOfBirthAfterPublicationSendsTheProfileBackToReview`). Duplicate detection across members (FR-03-12) is missing |
| 4.7 Cross-brick reactions | Partial | Search subscriber (`Bricks/05.Search/.../SearchProfileEventSubscriber.cs`), Onboarding subscriber, `ISearchCandidateSource`, `IMatchProfileSource`. Profile does not react to member deactivation or deletion; there is no Matching or Verification subscriber |
| 4.8 Domain events via outbox | Partial | `SharedKernel/Profiles/ProfileEventTypes.cs`, `BusinessLogicServices/Helpers/ProfileEventWriter.cs`, `Services/ProfileOutboxDispatcher.cs`. Missing: `ProfileUpdated`, `ProfileVisibilityChanged`, a correlation id, events for photo delete, reorder and primary |
| 5 Frontend (member) | Partial | Public: 9-step `apps/public-portal/src/app/profile-wizard.tsx`, `profile.tsx` with `packages/ui/src/components/profiles/ProfileManagementPanel.tsx` (overview with completion, missing fields and quality, education, photos, documents, versions, preview, lifecycle actions), `profile-view/[profileId].tsx`. Missing: forms driven by configuration, family-member, location and language editors, drag-and-drop ordering, a document rejection reason in the documents panel, an unsaved-change warning in Public |
| 5.6 Matchmaker and admin | Partial | Data Entry: `apps/data-entry-portal/src/components/editor/EditorBody.tsx` (management panel per member), `verification.tsx` (profile, photo and document queues), `history.tsx` (field audit and revert), `profiles.tsx` (staff search). Missing: an assigned-member filter, profile unpublish or suspend for moderation |
| 6 Configuration hierarchy and guardrails | Partial | `Domain/Rules/ProfileFieldConfigurationRules.cs`, `ProfileFieldGuardrails.cs`, `ProfileConfigurationValidator.cs` (lower levels only tighten, private never public, safe regex, ranges); scope authority `BusinessLogicServices/Helpers/ProfileConfigurationAuthority.cs`; UI `apps/metadata-portal/src/app/profile-settings.tsx`; tests in `ProfileConfigurationTests.cs`. Missing: versions, publish, effective dates, preview, compare and reset endpoints, conditional rules, cache (PRF-34) |
| 7 API | Partial | `Api/Endpoints/*`. Missing: `/overview`, GET per section, career and location collections, `PUT /media/{id}` metadata, `/configuration/sections`, `/versions`, `/publish`, `/reset`, `POST /configuration/fields`; no pagination on `GET /api/profiles` and review queues |
| 8 Permissions | Partial | 22 `PROFILE.*` codes; `PermissionOrMemberAccess(PROFILE.UPDATE, Profile)` on `/members/{id}`; `StaffScopeGuard` for views and file access. Granular codes (PUBLISH, UNPUBLISH, ARCHIVE, VERSION.RESTORE, HISTORY.VIEW, MEDIA.UPLOAD, DOCUMENT.UPLOAD, CREATE) are not enforced (P0-2) |
| 9.1 Privacy | Partial | `BusinessLogicServices/Mappers/ProfileViewMapper.cs` with field `PubliclyVisible` and `PROFILE.FIELD.SENSITIVE.VIEW`; documents are private. Missing: EXIF/GPS removal, malware scan, signed URLs, logging of sensitive reads, tenant isolation on staff endpoints |
| 9.2 Performance | Partial | Indexes on owner, number, status and media order; no load tests and no configuration cache |
| MCP tools | Partial | `Mcp/Tools/ProfileTools.cs`: 7 read-only tools (`profile_list`, `profile_find`, `profile_review_queue`, `profile_search`, `profile_calculate_statistics`, `profile_list_versions`, `profile_list_effective_fields`); no write tools |
| Unit tests | Partial | 43 domain tests in `tests/Matrimony.Profile.Tests` (completion, configuration, lifecycle, section rules, file rules). No API, authorization or tenant tests |

## Acceptance criteria coverage

| ID | Status | Evidence or gap |
|----|--------|-----------------|
| PF-001 | Done | `NewProfileStartsAsDraftAtVersionOne` |
| PF-002 | Done (untested) | `MemberProfileRepositoryExtensions.EnsureAbsentAsync`, unique index; there is no test |
| PF-003 | Partial | The member-access policy covers this; staff review and moderation endpoints are not scoped (P0-1). No test |
| PF-004, PF-005 | Done | `SavingOneSectionCreatesAVersionAndKeepsOtherSections` |
| PF-006 | Done | `FutureDateOfBirthIsRejected` |
| PF-007, PF-008 | Done | `SubmittingAnIncompleteProfileIsRefused` (missing labels in `details`) |
| PF-009 | Done | `ApprovedProfileIsPublishedAndDiscoverable` (publication goes through review) |
| PF-010 | Done | `UnpublishedProfileLeavesDiscoveryAndCanBePublishedAgain` |
| PF-011, PF-012 | Done | `PdfIsNotAcceptedAsAPhoto`, `UnknownContentIsNotDetected`; photos start Pending |
| PF-013 | Done (untested) | `ProfilePhotoModerator`; there is no test |
| PF-014 | Done (untested) | `ProfileAccessResolver.EnsureCanViewDocumentAsync`; there is no test |
| PF-015 | Done | Versions plus `FieldChangeInterceptor` (`IChangeTracked`) |
| PF-016 | Contradicted | Staff bypass the editable flag (`ProfileEditValidator` `canEditLockedFields = IsStaff`), and there is no check that the member is assigned to the matchmaker |
| PF-017 | Done | `TenantLabelReplacesThePlatformLabel` (API); the member forms ignore labels (PRF-39) |
| PF-018 | Done | `BranchCannotMakeAFieldEditableThatTheTenantLocked`, `PrivateFieldsCannotBeShownToOtherMembers` |
| PF-019 | Done | `HidingAFieldKeepsItsStoredValueAndLeavesCompletionAlone` |
| PF-020 | Partial | `StaleVersionIsRefusedAsAConcurrentChange`; `If-Match` is optional and not sent by `useSaveSection` or `staffMembersApi` |
| PF-021 | Partial | The Search subscriber is built; Matching only reads snapshots, with no profile-event subscriber |
| PF-022 | Done (untested) | `ProfileViewService.ViewAsync`, `PreviewAsync` |
| PF-023 | Done | `RestoringAVersionCreatesANewVersionWithTheOldValues` |
| PF-024 | Done | `AgeIsCalculatedFromTheSavedDateOfBirth` |
| PF-025 | Missing | `MemberProfile` is not `ITenantScoped`; staff list, search, card, statistics and review queues return every tenant |
| PF-026 | Done | `ArchivedProfileIsLockedAndRestoresToUnpublished`; `IsDiscoverable` only when Published |

## Gaps

### P0

| # | Gap | Spec / acceptance | Story |
|---|-----|-------------------|-------|
| P0-1 | Tenant and branch isolation for staff endpoints. `GET /api/profiles`, `POST /staff-search`, `GET /api/profiles/{id}` (staff path), `/review-queue`, `/{id}/approve|reject`, `/photos/review-queue`, `/photos/{id}/approve|reject` and the document equivalents check only the permission, never `StaffScopeGuard`, so staff of bureau A can list, approve or reject bureau B profiles and media (`ProfileLifecycleService`, `ProfileMediaService`, `ProfileDocumentService`, `MemberProfileService`) | 8, 9.1.1, PF-003, PF-025 | PRF-38 (new task) |
| P0-2 | Granular permissions are not enforced. On `/members/{id}` any delegate or staff member with `PROFILE.UPDATE` can publish, unpublish, archive, restore versions, read history and upload; `PROFILE.PUBLISH/UNPUBLISH/ARCHIVE/VERSION.RESTORE/HISTORY.VIEW/MEDIA.UPLOAD/DOCUMENT.UPLOAD/CREATE` are only declared. `GET /api/profiles/statistics` has no authorization at all | 8, 4.1 | PRF-19 follow-up |
| P0-3 | The suspend path is missing. `Suspended` is in the enum, the lock rules and the statistics, but no domain method, endpoint or UI sets or lifts it; admin moderation unpublish uses the member unpublish | 4.3, US-03-04, BR-03-10 | PRF-14 follow-up |
| P0-4 | Matchmaker field restrictions are inverted. Staff edits skip the effective `Editable` flag, and matchmaker access is branch-wide, not assignment-based | PF-016, 8 | PRF-22 follow-up |
| P0-5 | A published profile shows unreviewed edits. Member edits to a Published profile (other than DOB, gender and marital status) go live at once; Search, Matching and View read live fields, not the published snapshot | 3.2 A2 "draft edit must not overwrite published snapshot" | PRF-32 |
| P0-6 | Concurrency is opt-in. `If-Match` is optional on the server, and `useSaveSection`, `staffMembersApi`, education, lifecycle and media calls never send it. The row version catches only overlapping commits | 4.2, PF-020 | PRF-21 follow-up |
| P0-7 | Upload hardening: no EXIF/GPS removal, resizing, thumbnails or malware scan; files are streamed through the API instead of short-lived signed URLs | 5.5, 9.1.7-8 | PRF-30, PRF-31 |
| P0-8 | No API, authorization, tenant or privacy integration tests (only 43 domain unit tests) | PF-25, PF-003/014/022/025, 13 | PRF-38 |
| P0-9 | No Member-existence check on creation. Any signed-in login (including staff) gets a profile created lazily by the first `/me` section save or upload | 4.1 | PRF-01 follow-up |

### P1

| # | Gap | Spec / acceptance | Story |
|---|-----|-------------------|-------|
| P1-1 | `ProfileFamilyMember` records with per-person visibility | 3.2 C5 | PRF-26 |
| P1-2 | Multiple career records (primary, order) | 3.2 E7, 7.2 | PRF-27 |
| P1-3 | Languages known and hobbies as records from master data | 3.2 G | PRF-28 |
| P1-4 | Typed `ProfileLocation` records with postal code and visibility | 3.2 H | PRF-29 |
| P1-5 | Lookup ids from master data (marital status, education level, religion → community → sub-community, locations); values are stored as text today | 3.2 B-H | PRF-37 |
| P1-6 | Profile events not consumed by Matching or Verification; verification signals not in quality; no reaction to Member deactivation or deletion (`IMemberEventSubscriber`) | 4.5, 4.7, PF-021 | PRF-36 |
| P1-7 | Missing events: `ProfileUpdated`, `ProfileVisibilityChanged` (photo visibility change, unpublish), events for photo delete, reorder and primary; no correlation id in the payload; photo rejection reason text is copied into the outbox payload | 4.8 | PRF-36 |
| P1-8 | Configuration versions, publish, effective dates, reset, compare with platform, member form preview, audit; `ProfileFieldSetting` is not `IChangeTracked` and its index is not unique; no `ICacheStore` cache | 6.5, 6.6, 7.4, 9.2 | PRF-34 |
| P1-9 | Configuration-driven member and staff forms (labels, hidden fields, required markers, order) | 5.4, PF-017 | PRF-39 |
| P1-10 | Tenant-configurable completion weights and "approval required" policy | 4.4, decision 3 | PRF-33 |
| P1-11 | Photo visibility Matches and OnRequest are now applied (PRF-40, PRF-41); still no per-field member privacy choices | 3.2 J, 9.1 | PRF-35 |
| P1-12 | `GET /api/profiles/{id}` card returns religion and community to any signed-in member without the field `PubliclyVisible` check used by `/view` | 9.1.2, 7.5 | PRF-15 follow-up |
| P1-13 | Duplicate-profile detection across members (name, DOB, phone, email) with an authorised override | 4.6, FR-03-12, US-03-05 | PRF-13 follow-up |
| P1-14 | Missing endpoints: `/overview`, GET per section, `/locations`, `/career` collection, `PUT /media/{id}`, pagination on `GET /api/profiles` and review queues | 7.1-7.5 | PRF-21 follow-up |
| P1-15 | Logging of sensitive-field reads and the edit channel (portal, MCP, import) on versions | 4.2, 9.1.9 | PRF-38 |
| P1-16 | Data Entry: an assigned-member list for matchmakers and moderation actions (suspend, unpublish with reason) | 5.6 | PRF-22, PRF-23 |

### P2

| # | Gap | Spec / acceptance | Story |
|---|-----|-------------------|-------|
| P2-1 | Tenant-defined custom fields (`ProfileCustomFieldValue`, `POST /configuration/fields`) | 3.2 K17 | PRF-18 |
| P2-2 | Conditional field rules configurable (only the children rule is hard-coded) | 5.4, 6.2 | PRF-34 |
| P2-3 | `IsFilterable`, `ControlType`, `OptionsSource` on field configuration | 3.2 K16, 6.2 | PRF-34 |
| P2-4 | Religion: SubCaste, ReligiousBelief; horoscope: separate BirthDate with authorised correction and a horoscope document link | 3.2 F, I | PRF-09 follow-up |
| P2-5 | Database check constraints (counts, ranges, pada, income) | 11 | PRF-01 follow-up |
| P2-6 | Change types do not separate matchmaker from admin, and there is no Import type | 3.2 A2 | PRF-11 follow-up |
| P2-7 | Frontend: drag-and-drop photo order, a document rejection reason in `ProfileDocumentsPanel`, an unsaved-change warning in Public sections | 5.4, 5.5 | PRF-21 |
| P2-8 | MCP write tools (section save, submit, review) | CLAUDE.md brick layout | — |
| P2-9 | Load tests against the P95 targets | 9.2 | PRF-38 |

## Cycle 1 (2026-12-12)

Stories from lifecycle step 3, cycle 1 ([cycle-1.md](../process/cycles/cycle-1.md)); details in `jira/plan/backlog/07-profile.json`.

| Gap | Status | Story |
|-----|--------|-------|
| Photos set to `Matches` were never shown to anyone except the owner, delegates and staff. Now `Domain/Rules/ProfilePhotoVisibilityRules` and `ProfilePhotoExposureRules`, read through `BusinessLogicServices/Helpers/PhotoViewerRelationReader` (`IInterestConnectionReader`, live) and `ProfilePhotoExposer`, decide the view and the `/content` stream; the view reports `photoAccess` and `hiddenPhotoCount`. Tests: `ProfilePhotoVisibilityRulesTests`. | Done | PRF-40 |
| Photo requests: `Domain/Entities/PhotoAccessRequest`, `Rules/PhotoAccessRequestLifecycle`, `PhotoAccessRequestPolicy` (30-day cooldown, 10 a day), migration `AddPhotoAccessRequests`, `Services/PhotoAccessRequestService`, controllers `PhotoAccessRequestController` and `PhotoRequestWorkspace{Mine,Member}Controller`, `PhotoAccess*` outbox events, `PhotoAccessNotificationSubscriber`, `ProfilePrivacySafetySubscriber` (`MemberBlocked`), MCP `profile_list_photo_requests` and `profile_decide_photo_request`. Tests: `PhotoAccessRequestTests`, `PhotoAccessSubscriberTests`. Request lists are batched (review 2026-12-13): `PhotoRequestResponseBuilder` loads every counterpart with one `IMemberProfileRepository.ListByOwnersAsync`, and `ProfileViewBatchResolver` decides visibility from one `ListWithheldSubjectsAsync` read and one staff-permission read (`ProfileViewerContextReader`, fails closed; rule `ProfileViewRules`), calling the delegate check (`IMemberAccessReader`) and the staff scope check only for counterparts the public rule hides (tests `ProfileViewRulesTests`, `ProfileViewBatchResolverTests`, `PhotoRequestResponseBuilderTests`). Two simultaneous requests from the same requester no longer return 409: when the filtered unique index `UX_PhotoAccessRequests_OpenPair` rejects the second insert (`profile.conflict`), `PhotoRequestCreator` discards the pending changes (`IProfileUnitOfWork.DiscardChanges`) and returns the open request the other call saved, as the PRF-41 idempotency rule asks (tests `PhotoRequestCreatorTests`). Still missing: a batched `IMemberAccessReader` contract (Member brick), so a list of hidden counterparts still costs one delegate check each. Still missing: requests are not deleted on `MemberDeletionRequested` (Profile has no deletion flow yet), and a block-closed request starts the 30-day cooldown after an unblock. | Done | PRF-41 |
| Photo states and inbox: `packages/ui` `ProfilePhotoAccessNotice` (in `ProfileViewCard`, state text from `mappers/photoAccessMapper`, Request photo through `hooks/useRequestPhoto`), `PhotoRequestInbox` and `PhotoRequestRow` (`hooks/usePhotoRequestInbox`, `mappers/photoRequestMapper`, revoke asks for confirmation), shown in the Photos tab of `ProfileManagementPanel` (Public profile and Data Entry editor), as a "Photo requests" tab in `MemberWorkspace`, and on the Public Portal `/photo-requests` screen. Still missing: a navigation entry for `/photo-requests` (owned by `navigationItems.ts`), the Photo requests screen in `design/tokens/screens.json`, the `portal-ui` flag for the Request photo button, and a TypeScript unit test for `photoAccessMapper` (no frontend test runner yet; the `Record<PhotoAccessState, …>` type makes the mapping exhaustive). | Done | PRF-42 |
| PrivacySafety `PhotoVisibility` is not applied inside Profile; only per-photo `MediaVisibility` applies. | Missing (follow-up, not cycle 1) | — |
