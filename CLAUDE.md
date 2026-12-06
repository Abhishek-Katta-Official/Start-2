# CLAUDE.md

Project instructions for Claude Code. Claude reads this file automatically at the start of every session in this repository.

## Project Overview

Premium Matrimony + Marriage Bureau Platform. It supports two matchmaking paths: digital self-service matrimony (Path A) and assisted local marriage bureaus with matchmakers (Path B). See [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md).

## Tech Stack

- Backend: .NET 10 (ASP.NET Core minimal APIs), modular monolith
- Data access: Entity Framework Core 10 on SQL Server (LocalDB `(localdb)\MSSQLLocalDB`, database `Matrimony`, in development); version set once as `EfCoreVersion` in `Directory.Build.props`
- AI access: MCP server using the official MCP C# SDK (version set once as `McpSdkVersion` in `Directory.Build.props`)
- Frontend: Expo SDK 58 (React 19, React Native 0.88, Expo Router, react-native-web), TypeScript, TanStack React Query, npm workspaces. Each portal runs on web (laptop, tablet, phone browsers), Android and iOS from one codebase.
- Data: SQL Server, Redis
- Supporting: SignalR, Hangfire, Azure Blob Storage, Razorpay / Stripe, Email / SMS / WhatsApp (behind integration sockets; development adapters until each provider is plugged in)

## Project Structure

- `Matrimony.sln`: single solution file
- `src/BuildingBlocks/Matrimony.SharedKernel/`: `Entity`, `AuditableEntity`, `IDomainEvent`, `ITenantScoped`, `IAuditable`, `ISoftDeletable`, `ITenantContext`, `IUserContext`
- `src/BuildingBlocks/Matrimony.DataLayer/`: EF Core building blocks shared by every brick (base `MatrimonyDbContext`, `AuditingInterceptor`, soft-delete and tenant query filters, `AddBrickDbContext`, `ApplyMigrationsAsync`, design-time factory base)
- `src/BuildingBlocks/Matrimony.SharedKernel/Extensions/`: shared extensions (`TextExtensions`, `DateExtensions`, `RequiredFields`)
- `src/BuildingBlocks/Matrimony.Endpoints/`: endpoint result extensions (`ToOkAsync`, `ToOkOrNotFoundAsync`) used by every brick's `.Api`
- `src/BuildingBlocks/Matrimony.Integrations.Abstractions/`: socket interfaces for external systems (see "Integration sockets")
- `src/BuildingBlocks/Matrimony.Integrations/`: development adapters behind those sockets and `AddIntegrationSockets(configuration)`
- `scripts/database.ps1`: add, update, list, script, remove and drop migrations for every brick
- `scripts/checkCodeRules.mjs`: checks the method-size rule in C# and TypeScript (`npm run check:rules`)
- `src/Systems/NN.<System>/`: the **System layer** above the bricks (see [docs/systems/README.md](docs/systems/README.md)). A system orchestrates a business process across bricks through their service interfaces and SharedKernel contracts, owns only its workflow records (own schema), never opens a brick DbContext, and bricks never reference systems. Projects: Domain, DTOs, BusinessLogicServices, Infrastructure, Api. `01.MemberOnboarding` (schema `onboarding`, routes `/api/onboarding`, permissions `ONBOARDING.CASE.*`) tracks one `OnboardingCase` per member from registration to publication, evaluated from Member, Profile, Preferences, consent (`IMemberConsentReader`) and plan, refreshed by profile and member event subscribers; approval goes through `IProfileLifecycleService` only when every required step is done or overridden. System 02 Matchmaking is planned (EPIC-28).
- `src/Host/Matrimony.Api/`: REST host, references every brick's `.Api` project; `Composition/` registers bricks, platform services and the pipeline, so `Program.cs` stays a few lines
- `src/Host/Matrimony.Mcp/`: MCP host (Streamable HTTP at `/mcp`), references every brick's `.Mcp` project; `Composition/` registers bricks and tools
- `src/Bricks/NN.<Brick>/`: one folder per product brick (20 total), each containing 7 projects, a `README.md` and a `REQUIREMENTS.md`:

| Project | Folders | References |
|---------|---------|------------|
| `Matrimony.<Brick>.Domain` | `Entities/`, `Enums/`, `Repositories/` (interfaces) | SharedKernel |
| `Matrimony.<Brick>.Models` | `ValueObjects/` | none |
| `Matrimony.<Brick>.DTOs` | `Responses/`, `Requests/` | none |
| `Matrimony.<Brick>.BusinessLogicServices` | `Interfaces/`, `Services/`, `Mappers/` | Domain, Models, DTOs |
| `Matrimony.<Brick>.Infrastructure` | `Persistence/` (`<Brick>DbContext`, `Configurations/`, `Migrations/`, design-time factory), `Repositories/` (EF Core) | Domain, DataLayer |
| `Matrimony.<Brick>.Api` | `Endpoints/` | BusinessLogicServices, DTOs, Infrastructure |
| `Matrimony.<Brick>.Mcp` | `Tools/` | BusinessLogicServices, DTOs, Infrastructure |

The Api and Mcp projects both call the same BusinessLogicServices interfaces. Business logic lives only in BusinessLogicServices and Domain, never in endpoints or tools.

`REQUIREMENTS.md` in each brick folder is the source of truth for what the brick must do. Read it before changing a brick, and update it when requirements change.

`docs/gaps/` lists what the specifications ask for that the code does not do yet (Identity brick, Member brick, Profile brick, Preferences brick, Search brick, System layer, Data Entry and Metadata portals); update it when a gap is closed.

`docs/specs/` holds the requirements baseline for bricks 09 to 20 ("Start Project System Requirements Baseline — Modules 09 to 20", v1.0): `00-platform-baseline.md` (common rules, authority matrix, cross-module rules, event catalogue, project adaptations) plus one file per brick (`09-chat.md` … `20-reporting.md`). Where a spec differs from this file (.NET 8, PostgreSQL, `/api/v1`), this file wins.

`.claude/agents/` has one subagent per brick (`identity-brick` … `reporting-brick`), each pointed at its brick folder, spec, gaps file and these rules. Use the matching agent for brick work; when several run at once, give each its own worktree, because they share `Matrimony.sln`, SharedKernel and the api-client index.

`docs/requirements/` holds the requirements by **journey phase** (1 Onboarding, 2 Matchmaking Path, 3 Match Engine, 4 Engagement, 5 Connection, 6 Outcome, 7 Cross-cutting), generated from `jira/plan/journeyPhases.json` by `npm run jira:phases`. Each story has an ID (`JP<phase>-<nn>`), a Jira issue under its SDLC epic with label `phase-<n>`, and an `implemented` flag. Phases 1, 2, 3 and 4 are implemented end to end (portal -> API -> SQL Server).

### Authentication, roles and cross-brick rules

- Identity (spec: Confluence "Identity brick", stories ID-01..ID-22): sign-in by phone OTP (`/api/identity/otp/request` + `/verify`) or email/phone + password (`/login`), registration with contact verification (`/register`, `/register/verify`), password recovery (`/password/forgot`, `/reset`, `/change`). Every sign-in creates a `UserSession` and issues a 15-minute JWT (`sub`, `role`, `phone_number`, `sid`) plus a rotating, hashed refresh token (`/refresh`; reuse revokes the session). Web portals keep the refresh token only in the HTTP-only `matrimony_refresh` cookie and the access token in memory; native apps send `X-Client-Platform: native` and keep the refresh token in `expo-secure-store` (`configurePortalSession`). Every request re-checks the session (`ISessionValidator`), so sign-out, suspension and lockout apply immediately. Accounts have contacts (`UserContact`), passwords (`UserCredential`, ASP.NET Core Identity hasher), lockout after 5 failures (`Identity:Policy`), and `LoginAttempt` history.
- Authorization: roles and permissions live in Identity (`Roles`, `Permissions` `MODULE.RESOURCE.ACTION`, `RolePermissions`, scoped `UserRoles`, allow/deny `UserPermissions`, `UserTenantAccess`), seeded from `Domain/Catalogue`. Protect endpoints with `.RequireAuthorization(AuthorizationPolicies.Permission("MEMBER.PROFILE.UPDATE"))`; `IPermissionReader` (SharedKernel) resolves effective permissions (deny wins). The `role` claim (`Member`, `Matchmaker`, `BranchAdmin`, `PlatformAdmin`, `MatrimonyRoles`) is derived from the highest assigned role for the older role policies. Seeded staff and existing members got contacts and roles in migration `AddIdentityAccessControl`.
- The API host denies anonymous requests by default (fallback policy in `IdentityAuthenticationRegistration`). Public endpoints opt out with `.AllowAnonymous()`: sign-in, OTP, registration, refresh, forgot/reset password, `/api/subscriptions/plans`, `/api/admin/portal-ui/{portal}` and `/api/profiles/statistics`. Every other `/statistics` route and the not-yet-built bricks (Chat, CRM, Payment, Verification, Notification, Admin audit, Reporting) are staff-only until implemented.
- Endpoints use `.RequireAuthorization(AuthorizationPolicies.SignedIn)`, `AuthorizationPolicies.Staff` or `AuthorizationPolicies.PlatformAdmin`. Read the caller with `ClaimsPrincipal.ReadUserId()` / `IsStaff()` (`ClaimsPrincipalReader`) and pass the id into the service; services never read HTTP context.
- The **user id is the shared key** between bricks (`OwnerUserId`, `UserId`). Bricks never reference each other; when one brick needs another's decision, define a contract in SharedKernel (e.g. `IFeatureGate`, implemented by the Subscription brick and used by Search). The frontend orchestrates multi-brick flows (e.g. subscribe bureau service, then assign the member).
- The match engine (Matching brick) reads other bricks only through `SharedKernel/Matching` contracts: `IMatchProfileSource` (Profile brick, published profile snapshots) and `IMatchPreferenceSource` (Preferences brick: only active, in-effect sets built from the published version, with `MustHaves`, `Exclusions` and `PassWhenUnknown`). Scoring rules live in `Matching.Domain/Rules` (`MustHaveFilter`, `CompatibilityScorer`, `DimensionChecks`, `HoroscopeCompatibility`) and are unit-tested in `tests/Matrimony.Matching.Tests`. The detailed-spec engine (algorithm `1.0.0`, stories MAT-01..MAT-34 in `jira/plan/backlog/10-matching.json`, gaps in `docs/gaps/matching-brick.md`) lives in `Matching.Domain/Evaluation`: `MatchPairEvaluator` runs `DirectionalEvaluator` both ways over `MatchCriterion`s (SharedKernel, published by Preferences with mode, operator, weight and `MatchUnknownPolicy`) through `CriterionEvaluatorRegistry`, giving eight criterion outcomes, eligibility separate from score, coverage and a geometric-mean mutual score; recommendations still use the older dimension scorer until MAT-23. Recommendations are recalculated nightly (`DailyRecalculationSchedule`, 02:00 UTC), on demand when the member's profile, preferences or the scoring weights changed since today's run, and after every matchmaker override.
- Engagement (Interest and Shortlist bricks): `InterestRequest` moves Sent -> Accepted / Declined / Withdrawn / Expired (rules in `Interest.Domain/Rules`, unit-tested in `tests/Matrimony.Interest.Tests`); unanswered interests expire through `InterestExpirySchedule` (01:00 UTC) and on read. Daily interest limits and shortlist sizes depend on `IMembershipTierReader` (SharedKernel, implemented by Subscription: any active plan except FREE is paid). Staff act for assisted members through `/api/interests/members/{memberUserId}` and `/api/shortlists/members/{memberUserId}`; the actor is recorded (`SentByUserId`, `AddedByUserId`).
- Shortlist (spec: "08. Shortlist — Detailed System Requirements", stories SH-01..SH-40, gaps in `docs/gaps/shortlist-brick.md`): named private lists (`MemberShortlist`, one default) of `ShortlistEntry` items with priority, review status and order, private `ShortlistNote`s, system and custom `ShortlistTag`s, `ShortlistReminder`s (five-minute job, in-app `shortlist.reminder`) and comparison of 2-4 items (income and horoscope only when connected, through `IInterestConnectionReader`). Routes under `/api/shortlists/lists`; the flat `/api/shortlists` contract still uses the default list. Every change writes `ShortlistActivity` plus `ShortlistOutboxMessages` → `IShortlistEventSubscriber`; `MemberDeletionRequested` clears the member's data. Limits and feature switches live in `ShortlistSettings` (Metadata Portal Engagement). Public Portal screens `/shortlists` and `/shortlists/[shortlistId]`; api-client `shortlistListsApi`, `shortlistKeys`. Unit tests: `tests/Matrimony.Shortlist.Tests`.
- Member (spec: Confluence "Member Management", stories MEM-01..MEM-26): `MemberAccount` is the business record (immutable `MemberNumber` from `MemberNumberSequence` — branch, then tenant, then platform `MBR`; `MemberType`; lifecycle in `Member.Domain/Rules/MemberLifecycle` with `MemberStatusHistory`). Register with `POST /api/members` (`RegistrationKind` Self, FamilyManaged — dependent account from `POST /api/identity/dependents` — or BureauAssisted, tenant and branch from the staff scope). Logins manage a member through `MemberUser` links (relationship plus explicit flags, invitation codes) and expiring `MemberAccessGrant`s; a relationship never grants access. Services check access with `MemberAccessGuard`: staff need the `MEMBER.*` permission and the member inside their scope (`IStaffScopeReader`, implemented by Identity); managers need the scope from their link or grant. Profile and Preferences `/members/{memberUserId}` endpoints use `AuthorizationPolicies.PermissionOrMemberAccess(..., MemberAccessArea.Profile)` backed by `IMemberAccessReader`. Branch/tenant checks go through `IBranchDirectory` / `ITenantDirectory`, user checks through `IUserDirectory` (SharedKernel `Directory/`). Member events go to `MemberOutboxMessages` in the same save and are dispatched to `IMemberEventSubscriber`s after commit. `member.forbidden` returns 403, `member.not_found` 404, `member.conflict` 409. Unit tests: `tests/Matrimony.Member.Tests`.
- Profile (spec: Confluence "Brick 03 — Profile", stories PRF-01..PRF-39 in `jira/plan/backlog/07-profile.json`): `MemberProfile` has a `ProfileNumber` (`PRF-` + `profile.ProfileNumbers` sequence), `ProfileFor`, `ManagedBy`, lifecycle Draft/Submitted/Published/Rejected/Suspended/Unpublished/Archived, `VersionNumber` (send `If-Match`; stale → 409 `profile.concurrent_change`), stored `CompletionPercent` and `QualityScore`. Sections are complex types (Basic, Personal, Family, Career, Lifestyle, Horoscope, Contact) plus `ProfileEducation` records; every accepted change writes a `ProfileVersion` snapshot (restore = new version). `ProfileFieldCatalogue` (Domain/Rules) defines field codes `<section>.<property>`; `ProfileFieldSetting` overrides per Platform/Tenant/Branch resolve through `ProfileFieldConfigurationRules` and `ProfileFieldGuardrails` (lower levels only tighten; private fields never public); `ProfileFieldValidation` enforces editability and limits on save (staff may edit locked fields). Member tenant/branch come from `IMemberPlacementReader` (SharedKernel, implemented by Member). Other members see `/api/profiles/{id}/view` (privacy projection); photos and documents go through `IFileStorage` (signature-checked, moderated, streamed by `/content` endpoints after an access check). Same workspace routes under `/api/profiles/me` and `/api/profiles/members/{memberUserId}`; permissions `PROFILE.*`. Events go to `ProfileOutboxMessages` → `IProfileEventSubscriber`. The member-access policy now also checks the staff scope (`StaffMemberScope`). Shared UI: `ProfileManagementPanel`, `ProfileViewCard` in `@matrimony/ui`. Unit tests: `tests/Matrimony.Profile.Tests`.
- Preferences (spec: Confluence "Brick 04 — Preferences", stories PREF-01..PREF-27 in `jira/plan/backlog/09-preferences.json`): `PartnerPreference` is the spec's PreferenceSet (one per member, `PREF-` number, Draft/Active/Paused/Expired/Archived, `Revision` for If-Match, stale → 409 `preferences.concurrent_change`). Criteria (`PreferenceCriterion`: field code, mode MustHave/Preferred/Acceptable/Excluded/Informational, operator, values or range, weight, priority, negotiable, no-preference) are edited in a draft; `POST .../activate` validates, detects conflicts, asks for `confirmExclusions` when exclusions grow and publishes an immutable `PreferenceVersion`. Saving never activates. `PreferenceFieldCatalogue` (52 fields) plus `PreferenceFieldSetting` overrides resolve Platform → Tenant → Branch (`PreferenceFieldGuardrails`: narrow only). Access: member, delegate (profile access) or staff with `PREFERENCE.*` inside their scope; staff cannot change non-negotiable criteria; sensitive criteria need `PREFERENCE.SENSITIVE.VIEW`. Events go to `PreferenceOutboxMessages` → `IPreferenceEventSubscriber` (Onboarding subscribes). The flat `GET/PUT /api/preferences/me` contract still works and writes the draft. Shared UI: `PreferenceManagementPanel`. Unit tests: `tests/Matrimony.Preferences.Tests`.
- Search (spec: "05. Search — Detailed Functional & Technical Requirements", stories SRCH-01..SRCH-33 in `jira/plan/backlog/11-search.json`, gaps in `docs/gaps/search-brick.md`): modes Basic/Advanced/Preference/Combined over the `CandidateSearchDocument` projection (schema `search`), refreshed only through SharedKernel contracts (`ISearchCandidateSource` from Profile, `IMemberStatusReader`/`IMemberPlacementReader` from Member) by `SearchProfileEventSubscriber`/`SearchMemberEventSubscriber` background jobs, rebuilt at startup and reconciled nightly (`SearchSchedule`). `SearchFieldCatalogue` (35 fields) plus `SearchFieldSetting` overrides resolve Platform → Tenant → Branch (`SearchFieldGuardrails`: narrow only). Filters become expression-tree predicates (`CandidatePredicates`: AND across filters, OR within one, optional unknown values); Preference mode reads the active version through `IMatchPreferenceSource`; blocks in both directions come from `IMemberBlockReader` (PrivacySafety `MemberBlock`, `/api/privacy-safety/blocks`); compatibility from `IMatchScoreReader` (Matching), optional. Workspaces `/api/search/me`, `/api/search/members/{memberUserId}` (`SEARCH.MATCHMAKER.EXECUTE` or member access), `/api/search/staff` (`SEARCH.TENANT.EXECUTE`) with `/filters`, `/validate`, `/execute`, `/saved`, `/history`; configuration and index under `/api/search/configuration` and `/api/search/index`; permissions `SEARCH.*`. Saved searches (20 max) get daily/weekly in-app alerts (`search.new_matches`); history kept 90 days. The member search endpoint left the Profile brick (Profile keeps `staff-search`). Shared UI: `CandidateSearchPanel` in `@matrimony/ui`. Unit tests: `tests/Matrimony.Search.Tests`.
- Tenant (spec: `docs/specs/10-tenant.md`, stories TEN-01..TEN-15, gaps in `docs/gaps/tenant-brick.md`): `BureauTenant` has an immutable unique `Code`, legal/display name, `TenantType`, lifecycle Provisioning/Active/Suspended/ClosurePending/Closed (`Tenant.Domain/Rules/TenantLifecycle`, reason required except activation, `expectedVersion` = row version), `TenantStatusHistory` and `TenantAuditEntry`. `POST /api/tenants` (`TENANT.CREATE`, platform scope) provisions idempotently (`idempotencyKey`, `TenantProvisioningJob` steps: hashed owner `TenantInvitation`, default branch through `IBranchProvisioner` implemented by Branch, readiness; `provisioning/resume` after a failure); `activate` needs readiness, then `suspend`, `reactivate`, `close`, `closure/complete`. Accepting an invitation (`POST /api/tenants/invitations/accept`) grants `TENANT_ADMIN` through `ITenantAccessGranter` (Identity). Staff of a suspended or closed tenant are refused at sign-in, refresh and every request (`ITenantStatusReader` used by Identity's `TenantSuspensionGuard`, `identity.tenant_suspended`). Request tenant resolution: `ITenantContextResolver` (see Notes). Events go to `TenantOutboxMessages` → `ITenantEventSubscriber` (SharedKernel `Tenancy/`). Permissions `TENANT.*`. Metadata Portal `/tenants`; api-client `tenantsApi`, `tenantKeys`. Unit tests: `tests/Matrimony.Tenant.Tests`.
- PrivacySafety (spec: `docs/specs/17-privacy-safety.md`, stories PS-01..PS-17, gaps in `docs/gaps/privacy-safety-brick.md`): the authority for blocks (`MemberBlock` Active/Revoked, staff revoke with reason), consent (`ConsentPurpose` catalogue seeded with versioned `ConsentText` wording, `ConsentRecord` grant/deny/withdraw/expire, `IConsentReader`), privacy preferences (discoverability, photo/contact/online/last-seen audience), safety reports grouped into `ModerationCase`s (triaged by type, every evidence view audited), `SafetyRestriction`s (suspensions need a second moderator, one appeal decided by someone other than the issuer, hourly expiry job) and `DataSubjectRequest`s. Other bricks ask `IPrivacyPolicyDecider` (SharedKernel `Safety/`; use `DecideOrDenyAsync`, which fails closed, or `ListWithheldSubjectsAsync` for lists) whether an actor may `profile.view`, `search.discover`, `interest.send` or `chat.send`; denials use the neutral `privacy_safety.unavailable`. Member routes under `/api/privacy-safety` use `SignedIn`; staff routes (`/admin/*`, `/members/{memberUserId}/consents`) use `PRIVACY.*` / `SAFETY.*` permissions and are scoped to the staff tenant by `ModerationScope`. Changes write `PrivacyAuditEntry` (codes and ids only) and `PrivacySafetyOutboxMessages` → `IPrivacySafetyEventSubscriber`. Unit tests: `tests/Matrimony.PrivacySafety.Tests`.
- Change history: entities implementing `IChangeTracked` (`MemberProfile`, `MemberAccount`; Preferences keeps its own `PreferenceChangeAudit`) have every modified field captured by `FieldChangeInterceptor` (DataLayer `History/`) and stored by the Admin brick (`FieldChangeRecord`, `GET /api/admin/history`). `POST /api/admin/history/{id}/revert` (policy `AuthorizationPolicies.Supervisor`: BranchAdmin or PlatformAdmin) writes the old value back through the owning brick's DbContext (`FieldChangeReverter`), and the revert is itself recorded. Staff edit any member through `/api/profiles/members/{userId}/<section>`, `/api/members/users/{userId}` and `/api/preferences/members/{userId}`; walk-ins are registered with `POST /api/identity/users`.
- Configuration: the Admin brick stores versioned JSON documents (`ConfigurationDocument`, areas `portal-ui`, `permissions`, `preference-profiles`, `preference-allocations`) as draft, publish and discard under `/api/admin/configuration/{area}/{key}` (PlatformAdmin). Every portal reads its published `portal-ui` settings anonymously from `/api/admin/portal-ui/{portal}` (`usePortalUi`, `applyPortalUi`, `PortalNotice`) to hide tabs, show a maintenance notice and the Discover banner. Back-office cases live in `/api/admin/back-office`. User roles and lock/unlock: `PUT /api/identity/users/{id}/role|status` (PlatformAdmin, never on yourself).
- Business-rule failures throw `BusinessRuleException(code, message, details)`; the API host turns them into 400 problem details with `code` and `details`, and `@matrimony/api-client` turns those into `ApiError`.
- Development only: `Jwt:SigningKey` is in `appsettings.Development.json` and `Identity:Otp:ExposeCodeInResponse` returns the OTP so the portals can show it. Production must set the key through environment or secret storage and send OTPs by SMS.
- Seeded data (`SeedIdentifiers`): tenant Sri Lakshmi Marriage Bureau; branches Hyderabad, Karimnagar, Bengaluru; staff phones 9000000000 (PlatformAdmin), 9000000001 Lakshmi P., 9000000002 Kiran V., 9000000003 Anitha R. (Matchmakers); plans FREE, BASIC, PREMIUM, ELITE, LUXURY, ULTRA_LUXURY, BUREAU_SERVICE.

### Frontend (npm workspaces at the repo root)

- `apps/public-portal/`: members and guests (discover, matches, interests, chat, profile)
- `apps/data-entry-portal/`: brokers, matchmakers and bureau staff enter member information manually and can change any member data within their permission scope; every change is recorded and can be reverted (design: Bureau Workbench)
- `apps/metadata-portal/`: platform admins control the whole application UI, the preference settings allocated to users, user management and permissions, master data, plans and the back office (design: Control Center)
- `packages/config/` (`@matrimony/config`): colors, breakpoints, spacing, layout tokens
- `packages/ui/` (`@matrimony/ui`): responsive shared components (`NavigationShell`, `ScreenContainer`, `ResponsiveGrid`, `InfoCard`, `BrickStatisticsCard`, `TextField`, `ChoiceChips`, `StepIndicator`, `FormCard`, `Notice`, `ProfileSummaryCard`, `OtpSignInPanel`, `MemberWorkspace` — the shared member management tabs used by the Public and Data Entry portals) and `useDeviceClass`
- `packages/api-client/` (`@matrimony/api-client`): `configureApiBaseUrl`, in-memory session store (`sessionStore`, `useSession`, `useSessionRestoring`, `restoreSession`, `refreshSession`), `requestJson` (adds the bearer token, sends cookies, refreshes once on 401, throws `ApiError`), `identityApi`, `accountApi`, `identityAdminApi`, typed APIs (`identityApi`, `membersApi`, `memberManagementApi`, `memberAdministrationApi`, React Query keys `memberKeys`, `profilesApi`, `preferencesApi`, `subscriptionsApi`, `bureauApi`, `matchingApi`) and `nullWhenNotFound`
- Public Portal screens: Discover, Sign in, Profile (with profile management panel), Profile view, Shortlists (lists, list detail, compare), Profile wizard (9 steps; saving preferences also activates them), Preferences (`PreferenceManagementPanel`), Choose path, Plans, Search (`CandidateSearchPanel`: Search, Saved and History tabs), Matches (daily recommendations with score, Why? and Not interested), Bureau, My memberships, Register a family member, Manage membership, Accept invitation. Data Entry Portal (Figma Bureau Workbench): Sign in, Workspace, Members (all records), Edit member (`/members/[userId]`, every section with Edited markers and change history, plus Preferences & versions and Search for member), Register walk-in, Memberships (server-side search) and Membership details, Verification (profiles, photos, documents), History (revert), Curate, Interests. Metadata Portal (Figma Control Center): Sign in, Overview, Users, Permissions, Portal UI, Preferences, Back office, Master Data, Member settings, Profile fields, Preference fields, Search filters, Plans, Matching, Engagement, Tenants. Screens that need a session wrap their content in `RequireSession` / `RequireStaff` / `RequirePlatformAdmin`.

Each app: `src/app/` holds Expo Router screens (`_layout.tsx` wraps them in `NavigationShell`), `src/constants/` holds the API base URL, navigation items and query client. Packages ship TypeScript source (`"main": "src/index.ts"`); Metro and `tsc` consume it directly.

Responsive rule: `useDeviceClass()` returns `mobile` (< 768 px, bottom tab bar), `tablet` (768-1023 px, top links) or `laptop` (>= 1024 px, sidebar). Never hard-code widths in screens; use the shared components.

### Integration sockets (`Matrimony.Integrations.*`)

External systems are plug-in sockets: bricks depend only on the interfaces in `Matrimony.Integrations.Abstractions`, never on a vendor SDK. The hosts call `AddIntegrationSockets(configuration)`, which picks one adapter per socket from the `Integrations` section of `appsettings.json`.

| Socket | Interface | Development adapter (`Integrations:*` value) | Real provider later |
|--------|-----------|-----------------------------------------------|---------------------|
| Payment gateway | `IPaymentGateway` | `SimulatedPaymentGateway` (`Payment: Simulated`) | Razorpay, Stripe |
| Notifications | `INotificationChannel`, `INotificationDispatcher` | `LoggingNotificationChannel` (`Notifications: Log`) | Email, SMS, WhatsApp, push |
| OTP delivery | `IOtpDelivery` | `SmsOtpDelivery` through the dispatcher | SMS gateway |
| File storage | `IFileStorage` | `LocalDiskFileStorage` (`FileStorage: LocalDisk`, `LocalFileRoot`) | Azure Blob Storage |
| ID verification | `IIdentityDocumentVerifier` | `ManualReviewDocumentVerifier` (`IdentityVerification: ManualReview`) | KYC / DigiLocker provider |
| Cache | `ICacheStore` | `MemoryCacheStore` (`Cache: Memory`) | Redis |
| Background jobs | `IBackgroundJobScheduler` | `InProcessBackgroundJobScheduler` (`BackgroundJobs: InProcess`) | Hangfire |

To plug in a real provider: add an adapter class in its own project (e.g. `Matrimony.Integrations.Razorpay`) implementing the interface, register it for a new provider name in `IntegrationRegistration`, and set the config value. An unknown provider name fails at startup (`ProviderSelection.Require`). Keys for real providers go in environment variables or secret storage, never in `appsettings*.json`. `src/BuildingBlocks/Matrimony.Integrations/README.md` has the step-by-step guide.

### Design system (`design/`)

- `design/tokens/tokens.json` is the single source of truth for the look. The base tokens are the Public Portal's premium look (wine `#3F0C25`/`#6B1A3F`, champagne gold `#B8893B`, ivory `#FBF8F4`; Playfair Display headlines, Inter body). `themes` overrides them per portal: `public` (Matrimony Premium), `dataEntry` (Bureau Workbench: teal and saffron, Inter only, compact, light sidebar) and `metadata` (Control Center: graphite navy, indigo and cyan, Inter only, dark sidebar). `design/tokens/screens.json` describes every designed screen and names each portal's `theme`; `@matrimony/config` exports the resolved themes as `portalThemes`. `npm run design:build` writes the Public theme to `packages/config/src` and one folder per other portal to `packages/config/src/themes/<theme>/`; the Data Entry and Metadata apps' `metro.config.js` resolve `@matrimony/config` to their theme folder, so every shared component and screen picks up that portal's colors, type, spacing, radius, shadows and `portalTheme` (brand label, light or dark navigation) without code changes.
- `npm run design:build` regenerates `packages/config/src/*` (never edit those files by hand) and the Figma plugin bundle `design/figma-plugin/dist/code.js`.
- The Figma file is created by the development plugin in `design/figma-plugin/` (the REST API cannot draw). Free plan: 3 pages per file, so the plugin uses 01 Foundations, 02 Components, 03 Screens with one section per portal.
- `npm run design:pull` exports screen PNGs to `design/figma/exports/` with at most 2 Figma API calls and a 24-hour cache. Don't use `--force` unless the design changed; the free plan has a small monthly API budget.
- UI code uses `typography`, `colors`, `radius`, `shadows` and `gradients` from `@matrimony/config` and the components in `@matrimony/ui` (`HeroBanner`, `PremiumButton`, `StatusBadge`, `InfoCard`, `NavigationShell`). No raw hex values or font names in apps.

### Jira and Confluence (`jira/`)

- Jira project **SCRUM** (team-managed) and Confluence personal space hold the plan. `jira/README.md` explains every command.
- `jira/confluence/` is a local copy of the Confluence planning pages; `jira/snapshots/BOARD.md` is the current board. Refresh them before planning work.
- `REQUIREMENTS.md` files are generated from `jira/plan/brickRequirements.json` by `npm run jira:requirements`. Edit the JSON, not the Markdown.
- `docs/backlog/` is the whole-project backlog (done, to do and missing per SDLC epic), generated by `npm run jira:backlog` from `jira/plan/backlog/*.json` (detailed BL-xx-yy stories), the JP stories and the Jira snapshot. When a BL story is finished, set its `status` to `Done` in the JSON, then run `npm run jira:backlog`, `npm run jira:backlog-sync -- --apply` and `npm run jira:confluence-publish -- --apply`.
- Jira write scripts are dry-run by default. Run with `--apply` only when the user asks for Jira to be changed, and every write is logged in `jira/updates/`.
- Credentials for Jira, Confluence and Figma live only in the git-ignored `appsettings.Secrets.json` at the repo root (template: `appsettings.Secrets.example.json`), read by `scripts/readSecrets.mjs`. Never print, commit or copy the tokens elsewhere, and never put them in the hosts' `appsettings*.json`.
- Stay within the free-plan rate limits: use the throttled client in `jira/scripts/atlassianClient.mjs`, never parallel requests.

## Commands

- Build backend: `dotnet build Matrimony.sln`
- Test backend: `dotnet test Matrimony.sln` (unit tests live in `tests/`, which `npm run check:rules` also checks)
- Run API: `dotnet run --project src/Host/Matrimony.Api` (`http://localhost:5001`, Swagger at `/swagger`; migrates the LocalDB database on startup in Development)
- Database: `./scripts/database.ps1 update | add <Name> [-Brick X] | list | script | remove | drop`
- Run MCP server: `dotnet run --project src/Host/Matrimony.Mcp` (`http://localhost:5002/mcp`)
- Install frontend: `npm install` (repo root)
- Run a portal in the browser: `npm run public`, `npm run data-entry`, `npm run metadata` (repo root)
- Run a portal on a device: `npm run android` / `npm run ios` inside `apps/<portal>`
- Typecheck all portals: `npm run typecheck` (repo root)
- Check the method-size rule: `npm run check:rules` (repo root; must report 0)
- Check Expo health: `npx expo-doctor` inside `apps/<portal>`
- Add a frontend dependency: `npx expo install <package>` inside `apps/<portal>` (never plain `npm install`, so versions match the Expo SDK)

## Coding Rules

- **One type per file.** Every class, interface, enum, record and struct goes in its own file, named after the type.
- **No comments.** No `//`, `/* */` or `///` XML doc comments in code or project files. Names must explain the code. MCP `[Description]` attributes are allowed because they are part of the tool contract, not comments.
- **Naming follows English parts of speech:**
  - Methods are verbs or verb phrases: `CreateAsync`, `FindAsync`, `CalculateStatisticsAsync`, `MapToResponse`, `Activate`.
  - Entities are nouns: `MemberProfile`, `InterestRequest`, `BureauBranch`.
  - Classes are nouns or noun phrases: `MemberProfileService`, `MemberProfileMapper`, `ProfileEndpoints`, `InMemoryMemberProfileRepository`.
  - Interfaces describing a capability are adjectives: `ITenantScoped`, `IVerifiable`. Interfaces for a service or repository use the noun: `IMemberProfileService`, `IMemberProfileRepository`.
  - Enums are nouns; enum values are adjectives or nouns: `MemberProfileStatus.Pending`, `Active`, `Archived`.
  - Booleans read as questions: `IsVerified`, `HasPhoto`, `CanChat`.
- Entity names must not equal the brick name (use `MemberProfile`, not `Profile`), to avoid namespace collisions.
- A brick never references another brick. Cross-brick communication goes through contracts or integration events.
- Each brick owns its own SQL Server schema, DbContext and migrations; never query another brick's tables. Tenant-owned entities implement `ITenantScoped`.

### Method size, helpers, extensions and mappers

- **At most 6 statements per method or function** (C# and TypeScript). A statement is a line of logic: a declaration, assignment, call, `return`, `throw`, or a control keyword (`if`, `for`, `foreach`, `while`, `switch`, `try`). `if (x) return y;` counts as 2. One expression spread over several lines (a fluent chain, an object initializer, a LINQ query, JSX markup) counts as 1, so markup may be long but logic may not.
- **Move logic into helper classes.** When a method grows past 6 statements, extract named steps into a helper class in a `Helpers/` folder (e.g. `OtpChallengeGuard`, `ProfileMatchScorer`, `UserAccountRegistrar`), or into the entity or a domain rule class (`Domain/Rules/`) when it is a business rule. Services orchestrate; they don't compute.
- **Use extension methods for common code.** Repeated code becomes an extension in a `<Subject>Extensions` class: shared ones in `SharedKernel/Extensions` (`TrimToNull`, `CalculateAgeOn`), data-layer conventions in `DataLayer/Conventions`, endpoint results in `Matrimony.Endpoints` (`ToOkAsync`), and per-brick ones in `Helpers/` (`MemberAccountRepositoryExtensions.RequireByUserAsync`, `ProfileSearchQueryExtensions`).
- **Object mapping lives in separate mapper classes only.** Entity ↔ DTO mapping goes in `Mappers/<Entity>Mapper` or `<Entity>MappingExtensions` (`MapToResponse`, `MapToStatistics`); services, endpoints and tools never build DTOs inline.
- Endpoints and MCP tools are one expression each: read the caller, call the service, map the result (`service.FindAsync(id).ToOkOrNotFoundAsync()`).
- Exempt from the size rule: `Persistence/Migrations/`, generated `packages/config/src`, the Figma plugin and the tooling scripts in `jira/`, `design/` and `scripts/`.

### Data layer rules

- Entities derive from `AuditableEntity` and never set audit, soft-delete or `TenantId` fields themselves; `AuditingInterceptor` does it.
- Map entities with an `IEntityTypeConfiguration<T>` class in `Persistence/Configurations/` (one per entity). Enums are stored as strings.
- Repositories query through the brick's DbContext and rely on the global query filters; use `IgnoreQueryFilters()` only for admin or audit features, and say why in the method name.
- After changing an entity or configuration, add a migration for that brick only: `./scripts/database.ps1 add <Name> -Brick <Brick>`, then `./scripts/database.ps1 update`.
- Files under `Persistence/Migrations/` are generated by EF Core and are exempt from the one-type-per-file and no-comments rules. Never edit an applied migration; add a new one.
- REST routes: `/api/<route>`. MCP tool names: `<brick>_<verb>` in snake_case (e.g. `profile_find`), with `ReadOnly = true` on tools that don't change data.

### Frontend rules

- The same rules apply to TypeScript: one exported component, hook, type or interface per file, no comments, and the same naming parts of speech.
- Components and types are PascalCase nouns (`NavigationShell`, `InfoCardProps`); hooks start with `use` (`useDeviceClass`); functions are camelCase verbs (`createBrickClient`, `requestJson`).
- Component props types live in their own file under `types/` (`<Component>Props.ts`).
- Screens use `@matrimony/ui` components and `@matrimony/config` tokens; no raw colors or breakpoints in app code.
- API calls go through `@matrimony/api-client`; never call `fetch` directly from screens.
- The 6-statement rule applies to every component, hook and function. A component holds hook calls and returns markup; anything else moves out:
  - **Data and state** go in hooks under `hooks/` (`useMatches`, `usePlans`, `useBureauSubscription`, `useReviewQueue`). Shared hooks live in `@matrimony/ui` (`useFormState`, `useAsyncAction`, `useOtpSignIn`).
  - **Object mapping** goes in mapper files under `mappers/` (`<subject>Mapper.ts` with `mapXForm(source)` and `mapXRequest(values)`), never inline in components. Form value shapes are types under `types/forms/`.
  - **Small pure logic** goes in `helpers/` (`toChipSelection`, `toNumberOrNull`) or in `@matrimony/ui` / `@matrimony/api-client` when more than one app needs it (`describeError`, `countLabel`, `humanize`).
  - **Large screens** split into named components under `components/<screen>/`, each with its props type in `types/`. Prefer a ternary chain returning markup over several early `return`s.
- Forms use `useFormState(mapXForm(source))` and bind fields with `form.bind('field')`; saving calls `mutate(mapXRequest(form.values))`.

## Adding a brick

1. Create `src/Bricks/NN.<Brick>/` with the 7 projects above, a `README.md` and a `REQUIREMENTS.md`.
2. Add `<Brick>BusinessLogicRegistration`, `<Brick>InfrastructureRegistration`, `<Brick>ApiRegistration`, `<Brick>Endpoints`, `<Brick>McpRegistration` and `<Brick>Tools`.
3. Reference `.Api` from `Matrimony.Api.csproj` and `.Mcp` from `Matrimony.Mcp.csproj`, then add `Add<Brick>Api()` / `Map<Brick>Endpoints()` and `Add<Brick>Mcp()` / `Add<Brick>Tools()` to the hosts' `Composition/` classes (`BrickServiceRegistration`, `BrickEndpointMapping`, `BrickToolRegistration`).
4. Add all 7 projects to `Matrimony.sln` under `src/Bricks/NN.<Brick>`, and add `README.md` and `REQUIREMENTS.md` as solution items of that folder.
5. Add the route to `BrickRoute` in `packages/api-client`.

## Rules for Claude

- Before saying a change is done, run `dotnet build Matrimony.sln` (0 warnings), `dotnet test Matrimony.sln`, `npm run typecheck` and `npm run check:rules` (0 violations).
- Never call a payment, notification, storage, verification, cache or job vendor directly from a brick; add or use a socket in `Matrimony.Integrations.Abstractions`.
- Keep secrets out of code and of the hosts' `appsettings*.json`.

## Notes

- The API host audits with the signed-in user (`HttpUserContext`); the MCP host and design-time tools use `SystemUserContext`. The API host resolves the tenant per request (`TenantResolutionMiddleware` + `HttpTenantContext`, story JP7-06): staff get their default tenant (or an `X-Tenant-Id` inside their scope, otherwise 403 `tenant.forbidden`), staff without a tenant get `Guid.Empty` (tenant-scoped queries return nothing), members, anonymous callers, platform staff and background jobs get platform scope (`null`). The MCP host and design-time tools still use `PlatformTenantContext`.
- Payments are simulated by `SimulatedPaymentGateway` behind `IPaymentGateway`: subscribing activates a plan immediately. Razorpay plugs into that socket with EPIC-17 (story JP2-12).
- The portals never store tokens in `localStorage`: web restores the session from the refresh cookie on load; native keeps only the refresh token in secure storage.
- The Confluence plan recommended PostgreSQL; the project uses SQL Server by decision.
- The MCP server has no authentication or tenant resolution yet; keep it on localhost.
- In Development the API serves plain HTTP on port 5001 and allows CORS from the Expo web dev servers (`Cors:PortalOrigins` in `appsettings.Development.json`, ports 8081-8083).
- Portals read the API address from `EXPO_PUBLIC_API_URL` (default `http://localhost:5001`). Phones and emulators need the computer's LAN address instead of `localhost`.
