# Cycle 1: scope and implementation plan

Lifecycle step 3 ([DELIVERY-LIFECYCLE.md](../DELIVERY-LIFECYCLE.md)), written 2026-12-12. Inputs:

- the "Cycle 1 candidates" in [gaps.md](../../market/gaps.md) (CY1-1 to CY1-5);
- two defects found in the code (CY1-6, CY1-7).

The stories, with acceptance criteria, requirements per layer (UX, UI, Frontend, Backend, Database, Docker image, Deployment, Publish, Traffic controller, Resource controller; the `layers` object in the JSON), rule codes, permissions, privacy notes, events, error codes, contracts, migrations and tests, are in:

- `jira/plan/backlog/05-identity.json`
- `jira/plan/backlog/07-profile.json`
- `jira/plan/backlog/11-search.json`
- `jira/plan/backlog/12-interest.json` (new)
- `jira/plan/backlog/13-privacy-safety.json` (new)

The Markdown is generated into `docs/backlog/` by `npm run jira:backlog`. Rules are also added to each brick's spec under "Project additions: cycle 1", and to each brick's gap file under "Cycle 1".

## 1. Scope

| Item | Stories | Owning brick | Implemented by | Contracts and other bricks touched |
|------|---------|--------------|----------------|------------------------------------|
| CY1-1 Photo reveal after connection, photo requests | PRF-40, PRF-41, PRF-42 | 03 Profile | `profile-brick` | Uses the existing `IInterestConnectionReader` (07 Interest) and `IPrivacyPolicyDecider` (17). Implements `IPrivacySafetyEventSubscriber` (`MemberBlocked`). Adds the `PhotoAccess*` constants to `ProfileEventTypes`. In-app notices go through the existing `INotificationDispatcher`. |
| CY1-2 Member privacy centre | PS-15 (part 1), ID-25 | 17 PrivacySafety | `privacy-safety-brick` (PS-15), `identity-brick` (ID-25) | New `IUserDisplayNameReader` (implemented by 01 Identity). New `privacySafetyApi` in `@matrimony/api-client`. Public Portal `/privacy`. |
| CY1-3 Recently active signal and filter | SRCH-35, ID-23, PS-18 | 05 Search | `search-brick` (SRCH-35), `identity-brick` (ID-23), `privacy-safety-brick` (PS-18) | New `IMemberActivityReader` (01 Identity) and `IActivityVisibilityReader` + `ActivityAudience` (17 PrivacySafety). New `PrivacySafetyEventTypes.PrivacyPreferencesChanged`. Uses the existing `IInterestConnectionReader` (07). |
| CY1-4 Polite replies, nudge, `availableActions` | INT-40, INT-41, INT-42 | 07 Interest | `interest-brick` | None across bricks. The Metadata Portal Engagement screen shows the two new policy fields. |
| CY1-5 Hide already-contacted profiles | SRCH-36, INT-43 | 05 Search | `search-brick` (SRCH-36), `interest-brick` (INT-43) | New `IInterestHistoryReader` (implemented by 07 Interest). |
| CY1-6 Opposite-gender default (defect) | SRCH-34 | 05 Search | `search-brick` | None. The member's gender already comes through `ISearchCandidateSource`. |
| CY1-7 Walk-in role and placement ignored (defect) | ID-24 | 01 Identity | `identity-brick` | None. Staff are created through the existing `POST /api/identity/users/{userId}/roles`. |

15 stories, 48 points *(estimate)*. CY1-3 grew from S to M: a filter that pages correctly needs the activity in the projection (Search migration), not a query-time read of the page as `gaps.md` suggested.

### Decisions taken in this step

- **CY1-6, gender.** [05-search.md](../../specs/05-search.md) §2.2 lists Gender as an ordinary basic filter, and Preferences' `GENDER` criterion is off by default ("usually taken from your own profile"). Decision:
  - Every search with a member context gets `GENDER = opposite of the member's published gender`, in every mode and in saved-search alerts. Member contexts are Member, Delegate, Matchmaker for a member, and System.
  - Members, delegates and matchmakers searching for a member cannot override it. A different value returns `search.gender_locked`.
  - Staff tenant searches have no default.
  - A member with no Male or Female gender gets `search.gender_required`, so the search never falls back to everyone.
  - Whether to allow an override later is owner decision R-17.
- **CY1-7, walk-in roles.** Decision: **reject**, don't honour. The endpoint's permission is `MEMBER.RECORD.REGISTER`, which matchmakers and branch staff hold. Honouring `roleCode` would let them create staff accounts. It would also add a second role-grant path with its own copy of the scope and self-grant checks, which would drift from `AssignmentGuard`. Rejecting closes the escalation path and leaves one way to grant roles: `POST /api/identity/users/{userId}/roles` with `ROLE.ASSIGN`. Walk-in placement already comes from the staff scope in the Member brick (`POST /api/members`, `BureauAssisted`), so a client-sent `tenantId` or `branchId` is refused as well. The new codes are `identity.walk_in_role_not_allowed` and `identity.walk_in_placement_not_allowed`. Analysing this item also found that `AssignmentGuard` does not check that a tenant admin assigns roles only inside their own tenant. That is recorded as a follow-up gap in [identity-brick.md](../../gaps/identity-brick.md) and is outside cycle 1.
- **PS-15.** The spec already has a "member privacy centre" story, PS-15, so CY1-2 uses that ID as part 1: visibility, blocks and consents. Part 2 (report actions on cards, my restrictions and appeals, data requests) stays open.

### Owner decisions opened (defaults let work continue)

These are in [OWNER-REQUESTS.md](../../requests/OWNER-REQUESTS.md).

| # | Decision | Default used |
|---|----------|--------------|
| R-17 | Same-gender search or a gender override | Opposite gender only, no override for members |
| R-18 | Who sees the "Active this week" band by default | It follows last seen, whose default is Connections |
| R-19 | Wording of the decline reasons and the sender's kind message | The five reasons and the message in INT-40 |
| R-20 | Reply-nudge threshold | 10 interests waiting more than 3 days; matchmakers bypass |
| R-21 | Photo-request limits | 10 a day; 30 days before asking again |

## 2. SharedKernel contracts

All of these are new files, one type per file, except the two constant classes marked "edit".

| Contract | File (under `src/BuildingBlocks/Matrimony.SharedKernel/`) | Signature | Implemented by | Used by |
|----------|------|-----------|----------------|---------|
| `IMemberActivityReader` | `Activity/IMemberActivityReader.cs` | `Task<IReadOnlyDictionary<Guid, DateTimeOffset>> ListLastActiveAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken)`; `Task<IReadOnlyList<Guid>> ListActiveSinceAsync(DateTimeOffset since, CancellationToken cancellationToken)` | 01 Identity (ID-23) | 05 Search |
| `IActivityVisibilityReader` | `Safety/IActivityVisibilityReader.cs` | `Task<IReadOnlyDictionary<Guid, ActivityAudience>> ListAudiencesAsync(IReadOnlyCollection<Guid> subjectUserIds, CancellationToken cancellationToken)` | 17 PrivacySafety (PS-18) | 05 Search |
| `ActivityAudience` | `Safety/ActivityAudience.cs` | enum `Everyone, Members, Connections, Nobody` | (shared enum) | 05, 17 |
| `IInterestHistoryReader` | `Interests/IInterestHistoryReader.cs` | `Task<IReadOnlyList<Guid>> ListContactedCounterpartsAsync(Guid memberUserId, CancellationToken cancellationToken)` | 07 Interest (INT-43) | 05 Search |
| `IUserDisplayNameReader` | `Directory/IUserDisplayNameReader.cs` | `Task<IReadOnlyDictionary<Guid, string>> ListDisplayNamesAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken)` | 01 Identity (ID-25) | 17 PrivacySafety |
| `PrivacySafetyEventTypes` (edit) | `Safety/PrivacySafetyEventTypes.cs` | add `PrivacyPreferencesChanged` | 17 publishes | 05 subscribes |
| `ProfileEventTypes` (edit) | `Profiles/ProfileEventTypes.cs` | add `PhotoAccessRequested`, `PhotoAccessApproved`, `PhotoAccessDeclined`, `PhotoAccessRevoked`, `PhotoAccessWithdrawn` | 03 publishes | none yet |
| `IInterestConnectionReader` | `Interests/IInterestConnectionReader.cs` | adds `ListConnectedAmongAsync` (code review, batched activity band) | 07 (existing) | 03 and 05 (new consumers) |
| `IPrivacySafetyEventSubscriber` | `Safety/IPrivacySafetyEventSubscriber.cs` | unchanged | 03 (new `ProfilePrivacySafetySubscriber`), 05 (new `SearchPrivacySafetySubscriber`) | 17 dispatches |

## 3. Migrations

| Brick | Migration | Change | Story |
|-------|-----------|--------|-------|
| 01 Identity | `AddUserLastActiveOn` | `UserAccounts.LastActiveOn`, backfilled from `LastSignInOn`, plus an index | ID-23 |
| 03 Profile | `AddPhotoAccessRequests` | `profile.PhotoAccessRequests`, with a filtered unique index on the open pair | PRF-41 |
| 05 Search | `Cycle1SearchOptions` | `CandidateSearchDocuments.LastActiveOn` and `ActivityAudience` plus an index; `SavedSearches.ExcludeContacted` | SRCH-35, SRCH-36 |
| 07 Interest | `AddReplyNudgePolicy` | `InterestPolicies` settings columns `ReplyNudgeThreshold` (10) and `ReplyNudgeAfterDays` (3) | INT-42 |
| 17 PrivacySafety | none | — | — |

Each migration is added with `./scripts/database.ps1 add <Name> -Brick <Brick>` inside the owning agent's worktree. Each brick has its own model snapshot, so the migrations do not conflict.

## 4. Implementation order and file ownership

Agents run in parallel worktrees, and no two agents may edit the same file. The order below guarantees that.

### Wave 0: contracts (main session, one commit on `System_update` before any worktree is created)

1. Add the five new SharedKernel files and the two constant edits from section 2.
2. Add the new non-400 codes to `src/Host/Matrimony.Api/Errors/BusinessRuleStatusCodes.cs`. Unknown codes already default to 400.
   - `profile.photo_request_unavailable` 404
   - `profile.photo_request_not_found` 404
   - `profile.photo_request_cooldown` 409
   - `profile.photo_request_limit` 429
   - `profile.photo_request_invalid_transition` 409
   - `interest.reply_pending` 409
3. Check with `dotnet build Matrimony.sln` (0 warnings). Interfaces with no implementation still build. Commit and push, then create the worktrees from this commit.

### Wave 1: five agents in parallel

| Agent | Stories (in this order) | Owns these paths | Must not touch |
|-------|-------------------------|------------------|----------------|
| `identity-brick` | ID-24, ID-23, ID-25 | `src/Bricks/01.Identity/**`, `tests/Matrimony.Identity.Tests/**` | anything outside Identity (the api-client already sends only the phone number for walk-ins) |
| `interest-brick` | INT-43, INT-40, INT-42, INT-41 | `src/Bricks/07.Interest/**`, `tests/Matrimony.Interest.Tests/**`, `packages/ui/src/components/InterestCard.tsx` and its props, mapper and helper files, `packages/api-client/src/apis/interestsApi.ts`, `interestPolicyApi.ts` and interest types, `apps/public-portal/src/app/interests.tsx` and its `components/interests/*` and hooks, the Metadata Portal Engagement screen | `CandidateSearchPanel`, `ProfileViewCard` |
| `privacy-safety-brick` | PS-18, PS-15 | `src/Bricks/17.PrivacySafety/**`, `tests/Matrimony.PrivacySafety.Tests/**`, new `packages/api-client/src/apis/privacySafetyApi.ts`, `privacySafetyKeys.ts` and privacy types, `apps/public-portal/src/app/privacy.tsx`, `components/privacy/*`, privacy hooks, `apps/public-portal/src/constants/navigationItems.ts`, `apps/public-portal/src/app/profile.tsx` (Privacy link only) | `packages/ui` |
| `profile-brick` | PRF-40, PRF-41, PRF-42 | `src/Bricks/03.Profile/**`, `tests/Matrimony.Profile.Tests/**`, `packages/api-client/src/apis/profilesApi.ts`, `createProfileWorkspaceApi.ts`, new `profilePhotoRequestsApi.ts` and photo types, `packages/ui/src/components/profiles/*` (`ProfileViewCard`, `ProfileManagementPanel`, new `PhotoRequestInbox`), `packages/ui/src/components/members/MemberWorkspace.tsx`, `apps/public-portal/src/app/photo-requests.tsx`, `apps/public-portal/src/app/profile-view/**` | `apps/public-portal/src/app/profile.tsx`, `navigationItems.ts` |
| `search-brick` | SRCH-34, SRCH-36, SRCH-35 | `src/Bricks/05.Search/**`, `tests/Matrimony.Search.Tests/**`, `packages/ui/src/components/search/*` (`CandidateSearchPanel`), `packages/api-client/src/apis/searchApi.ts`, `createSearchWorkspaceApi.ts`, `searchConfigurationApi.ts` and search types, `apps/public-portal/src/app/search.tsx` | Identity, Interest and PrivacySafety implementations: Search codes against the wave 0 interfaces and fakes them in unit tests |

### Files shared across agents (handle with care)

| File | Who adds to it | Rule |
|------|----------------|------|
| `packages/api-client/src/index.ts` | interest (new types), privacy-safety (`privacySafetyApi`, `privacySafetyKeys`), profile (`profilePhotoRequestsApi`), search (new types, if any) | Additive export lines only, each in its alphabetical place. The main session resolves the one-line conflicts when merging. |
| `packages/ui/src/index.ts` | profile (`PhotoRequestInbox`), interest (decline reason sheet, if it is a new component), search (activity chip, if new) | Additive lines only; resolved at merge. |
| `src/BuildingBlocks/Matrimony.SharedKernel/**` | wave 0 only | Agents do not edit it. A missing contract member is reported to the main session, which adds it on `System_update` and asks the agents to rebase. |
| `src/Host/Matrimony.Api/Errors/BusinessRuleStatusCodes.cs` | wave 0 only | Same rule as SharedKernel. |
| `Matrimony.sln` | nobody | Cycle 1 adds no project. |
| Host `Composition/` classes | nobody | Each brick registers its own contract implementations, subscribers and jobs in its own `*Registration` classes. |
| `design/tokens/screens.json` | nobody in wave 1 | The main session adds the Privacy centre and Photo requests screens after the merge, then runs `npm run design:build`. |
| `jira/plan/**` and generated `REQUIREMENTS.md` | main session only | Set story `status` to Done after each merge, then run `npm run jira:requirements` and `npm run jira:backlog`. |
| `demo/**` | nobody in step 5 | Playwright scenarios are written in step 6 by `e2e-tester`. |

### Merge order

1. **Implementers first:** `identity-brick`, `interest-brick`, `privacy-safety-brick` and `profile-brick`, in any order.
2. **`search-brick` last.** Search consumes `IMemberActivityReader`, `IActivityVisibilityReader` and `IInterestHistoryReader`. If it merged before their implementations, the API host would fail to start: dependency injection cannot resolve them, although the build passes.
3. After each merge, the main session runs `dotnet build Matrimony.sln` (0 warnings), `dotnet test Matrimony.sln`, `npm run typecheck`, `npm run check:rules` (0) and `./scripts/database.ps1 update`. Then `code-quality-reviewer` checks the merged brick.

## 5. Step 4 (integrations)

**No new socket is needed.** Checked story by story:

| Need | Socket | Status |
|------|--------|--------|
| In-app notices for photo requests (`profile.photo_request`, `profile.photo_request_approved`) | `INotificationDispatcher` / `INotificationChannel` | Exists (logging adapter); notices are in-app |
| Hourly activity refresh (`SearchActivityRefresher`) | `IBackgroundJobScheduler` | Exists (in-process adapter) |
| Streaming revealed photos | `IFileStorage` | Exists (local disk adapter) |
| Last-active data, audiences, interest history, display names | SharedKernel contracts between bricks | Not vendors, so they are not sockets |

No story calls an external vendor. Step 4 can be skipped for cycle 1, and no item was added to `OWNER-REQUESTS.md` for integrations.

## 6. Platform delivery

This sums up layers 6 to 10 of every story. The repository has no Dockerfiles, Kubernetes manifests or gateway yet. They arrive with EPIC-20 (gateway) and EPIC-23 (DevOps), so the items below describe what those must allow. None of them blocks cycle 1.

| Layer | Cycle 1 impact |
|-------|----------------|
| Docker image | **No change** to the API, MCP or portal images. Nothing new to bake in, and no new environment variable, port or asset. |
| Deployment: config and secrets | No new configuration keys and no secrets. |
| Deployment: migration order | 1. Identity `AddUserLastActiveOn` (with backfill). 2. Interest `AddReplyNudgePolicy`. 3. Profile `AddPhotoAccessRequests`. 4. Search `Cycle1SearchOptions`. All are additive. Development applies them on startup; production runs `./scripts/database.ps1 script` output before the API starts. |
| Deployment: API order | Implementers (Identity, Interest, PrivacySafety, Profile) before or together with Search, because Search resolves `IMemberActivityReader`, `IActivityVisibilityReader` and `IInterestHistoryReader` at startup. In a monolith this is one release, so the order matters only for merges and partial rollbacks. |
| Deployment: feature flags | Request photo button and Privacy tab: Admin `portal-ui` settings. Activity filter: Search field configuration (disable per platform, tenant or branch). Reply nudge: `ReplyNudgeThreshold = 0` in the platform interest policy. SRCH-34, ID-24 and PRF-40 are defect fixes with no flag. |
| Deployment: rollback | Every schema change is additive, so rolling back means redeploying the previous build. Roll back consumers first (Search), then implementers. Turn a feature off with its flag instead of rolling back where possible. |
| Publish | Web: the next Public Portal and Data Entry Portal web deploys. Android and iOS: JavaScript only, so an EAS Update (over the air) is enough and no store review is needed. Release notes: one line per story, in the `publish` layer. |
| Traffic controller | No new route prefix, so no ingress or gateway rule. New routes are under `/api/profiles/.../photo-requests`. CORS is unchanged. Authenticated responses must stay `Cache-Control: no-store`; photo content must never be cached by a shared proxy. When the gateway exists, add a per-user limit of about 30 POST a minute on photo requests. No WebSocket. Polling load is unchanged. |
| Resource controller | One new recurring job: `SearchActivityRefresher`, hourly, owned by `IBackgroundJobScheduler` (in-process today, Hangfire later). It is idempotent, so two API pods running it is safe, and it needs **no Kubernetes CronJob**. If the jobs move to a worker deployment, give that deployment its own requests and limits and a PodDisruptionBudget of 1. No change to API requests and limits and no new HPA trigger. Added load per request: one connection lookup per profile view with Matches photos, one interest-history query per member search, and one count per interest send. All are indexed. |

## 7. Test plan summary

- **Unit** (in each brick's `tests/` project):
  - the Profile rules `ProfilePhotoVisibilityRules` and `PhotoAccessRequestLifecycle`;
  - the Search rules `SearchGenderRules`, `ContactedExclusionRules`, `ActivityBandRules` and the activity predicate;
  - the Interest rules `InterestDeclineReasons`, `InterestReplyNudgeRules`, `InterestHistoryRules` and policy narrowing;
  - the Identity rules `WalkInRegistrationRules` and `UserActivityRules`;
  - the PrivacySafety audience mapping and the preference-change outbox message.
- **API** (step 6 or the brick agents): one scenario list per story in the JSON (`tests.api`).
- **Playwright** (step 6, `e2e-tester`): the journeys in each story's `tests.e2e`:
  - photo reveal and request;
  - privacy centre Hidden, then search;
  - Active this week;
  - decline with a reason, then the nudge;
  - contacted profiles hidden;
  - opposite-gender results in every mode;
  - walk-in registration.

## 7. Carried to cycle 2

These came up in steps 5 to 7 of cycle 1. Each needs a new SharedKernel contract, an owner decision, or belongs to the P0 work.

| Item | Source | Owner | Needs |
|------|--------|-------|-------|
| Paged Member contract that lists registration consents with date, channel and denials, so the consent backfill covers every member with the original details | Step 7, QA-20261213-3 | 02 Member, 17 PrivacySafety | `IMemberConsentReader.ListRegistrationConsentsAsync` (SharedKernel) |
| Copy consents recorded after registration (`/api/members/{id}/consents`), move Onboarding to the PrivacySafety store and retire the Member consent route | Step 7, PS-01/PS-02 | 02, 17, System 01 | Story work |
| Batched profile display names, instead of one lookup per blocked member | Step 7, QA-20261213-4 | 03 Profile, 17 | `ListDisplayNamesAsync` contract |
| Shared Member event payload key names | Step 7 | SharedKernel `Members/` | `MemberEventPayloadKeys` |
| Batched delegate check for hidden photo-request counterparts | Step 7, review item | 02 Member, 03 Profile | Batched `IMemberAccessReader` |
| Interest status on search cards (Sent, Received, Declined) instead of "Contacted" | QA-20261213-6 | 05 Search, 07 Interest | Richer `IInterestHistoryReader` |
| May staff send or withdraw photo requests for a member | Review item | Owner | Decision R-28 |
| MCP tools have no caller authentication (now also the photo tools) | Review item | Hosts | P0 work |
| Failed-sign-in fields still write change history (kept on purpose) | Review item | DataLayer | Decision |
| Single photo-request actions use the batched privacy read | Step 7 | 03 Profile | Measure in the cycle 2 review |
| Members cannot block from the Public Portal (no Block on profile view or chat; the demo blocks through the API) | Step 8 demo finding | 17 PrivacySafety, Public Portal | PS-15 part 2 |
