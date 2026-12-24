# Member brick — gap analysis

Compares the full Brick 02 Member Management specification ([docs/specs/02-member.md](../specs/02-member.md), with the project adaptations in [00-platform-baseline.md](../specs/00-platform-baseline.md)) against the code in `src/Bricks/02.Member`, `tests/Matrimony.Member.Tests`, `packages/api-client`, `packages/ui` (shared `MemberWorkspace` and `components/members/*`) and the three portals. Every status below was checked in code on 2026-12-06; earlier entries were not carried over without verification. Stories MEM-01 to MEM-26 (plus follow-ups MEM-27 to MEM-33) are under SCRUM-9 (EPIC-11) in `jira/plan/backlog/06-member.json`. When a gap is closed, set its story to Done there, run `npm run jira:backlog` and `npm run jira:backlog-sync -- --apply`, and remove the row here.

**Overall coverage estimate:** about 80 % of the spec. The entities, lifecycle, linking, grants, tenant/branch history, closure, merge, outbox and most screens are built. The main gaps are some authorization holes, no client-visible concurrency control, no integration or security tests, cross-brick consumers of member events, and parts of the list and configuration UI.

**Decisions taken for spec section 16:** one primary bureau with historical and secondary associations; members are created by themselves, a parent/guardian/representative or bureau staff; one login can manage many members and many logins can manage one member through explicit flags and grants; bureau transfers with history; one active branch per bureau; configurable platform, tenant and branch number sequences; staff register walk-ins as accounts without passwords (Identity `POST /api/identity/users`) and parents create unclaimed dependent accounts (`POST /api/identity/dependents`).

**Deliberate differences from the spec (CLAUDE.md wins):**
- The entity is `MemberAccount`, because an entity may not share its brick's name.
- Routes are `/api/members/...` with no `/v1`.
- SQL Server schema `member` is used instead of PostgreSQL. `RowVersion` is a SQL `rowversion` shadow column instead of a `BIGINT`.
- Enum values are PascalCase strings (`FamilyManaged`, not `FAMILY_MANAGED`).
- Date properties end in `On` (`RegisteredOn`, `ActivatedOn`).
- Business-rule failures return 400 with a `member.*` code instead of 422. `member.forbidden` returns 403, `member.not_found` 404 and `member.conflict` 409.
- `MemberUser.IdentityUserId` is nullable while an invitation is pending.
- The domain enforces the "one primary manager", "one primary bureau" and "one current branch" rules. Filtered unique indexes are used only for the open deletion request.
- `GET /me` returns the caller's own account. The spec's "records accessible to me" is `GET /me/memberships`.
- The frontend is Expo Router with `@matrimony/ui` instead of React web.
- MCP exposes read-only tools only (`member_list`, `member_find`, `member_find_by_number`, `member_search`, `member_list_status_history`, `member_list_assigned`, `member_calculate_statistics`).

## 1. What is done (verified in code)

| Area | Spec | Status | Evidence |
|------|------|--------|----------|
| Member entity (PublicId, unique MemberNumber, MemberType, status, lifecycle dates, closure reason, IsTestRecord, merge pointer) | 4.3 | Done | `Domain/Entities/MemberAccount.cs`, `Infrastructure/Persistence/Configurations/MemberAccountConfiguration.cs` (unique `UserId`, `PublicId`, `MemberNumber`) |
| Number sequences: global, tenant and branch; prefix; length 1-12; yearly reset; atomic `UPDATE … OUTPUT` | 4.4, MEM-NFR-001 | Done | `Helpers/MemberNumberIssuer.cs`, `Repositories/MemberNumberSequenceRepository.cs`, `Rules/MemberNumberFormatter.cs` |
| MemberUser: relationship, explicit flags, Pending/Active/Revoked, revocation kept, invitation codes hashed with 14-day expiry, single primary, last-primary protection | 4.5, 5.3 | Done | `Entities/MemberUser.cs`, `Rules/MemberLinkRules.cs`, `Helpers/MemberLinkManager.cs` |
| MemberTenant and MemberBranchHistory: one primary tenant, unique external reference per tenant, branch must belong to the tenant, transfers close the previous row | 4.6, 4.7, 5.4 | Done | `Helpers/MemberBureauWriter.cs`, `Helpers/MemberTransferWriter.cs`, `Helpers/TenantScopeGuard.cs` |
| Status history written in the same save; no update or delete API | 4.8 | Done | `Entities/MemberStatusHistory.cs`, `MemberAccount.Apply` |
| Registration record: source, channel, reference, referral, metadata, idempotency key | 4.9, MEM-REG-008/012 | Done | `Entities/MemberRegistration.cs`, `Services/MemberRegistrationService.cs` |
| Sources and tags (seeded, system-protected, managed by permission) | 4.10, 4.14, 4.15 | Done | `Persistence/Seeds/MemberReferenceSeed.cs`, `Endpoints/MemberAdministrationEndpoints.cs` |
| Member relationships: not with self, reciprocal reading, verification is a separate flag | 4.11 | Done | `Rules/RelationshipRules.cs`, tests `MemberRecordTests` |
| Access grants: scope, expiry, revocation, "not beyond own access" | 4.12, 5.5 | Done (but see P0-2) | `Entities/MemberAccessGrant.cs`, `Helpers/MemberGrantWriter.cs` |
| Consents: append-only, withdrawal keeps evidence, Terms and Privacy required for online registration | 4.13 | Done | `Entities/MemberConsent.cs`, `Rules/RegistrationPolicy.cs`, test `WithdrawingMarketingConsentKeepsTheOriginalEvidence` |
| Merge: preview, confirmation, history, source marked Merged and not deleted, links and records moved, reads resolve to the target | 4.16, 5.7 | Done (reversal missing) | `Services/MemberMergeService.cs`, `Helpers/MemberMerge*.cs`, `MemberLookup.ResolveForReadAsync` |
| Closure and deletion requests: one open request per member (filtered unique index), review approve/reject/cancel, close | 4.17, 5.6 | Done (see P1-4) | `Helpers/MemberClosureWorkflow.cs`, `Rules/DeletionRequestRules.cs`, `MemberDeletionRequestIndexExtensions.cs` |
| Three creation channels; tenant and branch taken from the staff scope for bureau registrations; family subject must be a dependent created by the actor | 5.1, 6.5, MEM-REG-001..011 | Done | `Helpers/RegistrationPlanner.cs`, `RegistrationSubjectResolver.cs`, `RegistrationBureauResolver.cs` |
| Duplicate warnings by linked user, member number and bureau reference; details hidden without view access; never auto-merged | 5.1 | Done (no profile similarity) | `Helpers/MemberDuplicateChecker.cs` |
| Lifecycle state machine covering MEM-LIFE-001..011, with available actions returned to the UI | 5.2 | Done | `Rules/MemberLifecycle.cs`, `MemberLifecycleTests` |
| All 15 spec events raised and written to `MemberOutboxMessages` in the same save, then dispatched after commit with a retry limit of 10 | 5.8, MEM-REG-013 | Done (delivery partial, P1-1) | `Persistence/MemberOutboxCollector.cs`, `Services/MemberOutboxDispatcher.cs`, `Rules/MemberStatusEvents.cs` |
| APIs 6.1-6.4 (all listed routes, plus access grants, relationships, consents, tags, merge preview, configuration) | 6 | Done | `Api/Endpoints/*.cs` |
| Permission catalogue with the 26 `MEMBER.*` codes; every service checks access through `MemberAccessGuard` (staff need the permission and the member inside their scope; managers need a link or grant scope) | 10 | Done (holes in P0-1) | `Rules/MemberPermissions.cs`, `Rules/MemberOperationPolicy.cs`, `Helpers/MemberAccessResolver.cs`, `MemberStaffScopeChecker.cs` |
| Server-side member search: pagination, sorting, every spec filter (number/text, type, status, date range, channel, source, tenant, branch, primary manager, tag), scope-limited | 7.4, MEM-NFR-006 | Done | `DTOs/Requests/MemberSearchRequest.cs`, `Repositories/Querying/MemberSearchQueryExtensions.cs` |
| Field configuration: catalogue, Platform → Tenant → Branch overrides, protected fields cannot be made editable, lower levels only tighten | 7.8 | Done backend (frontend partial, P1-5) | `Rules/MemberFieldCatalogue.cs`, `Rules/FieldConfigurationRules.cs`, `Helpers/MemberFieldConfigurationResolver.cs` |
| `IMemberAccessReader`, `IMemberStatusReader`, `IMemberPlacementReader`, `IMemberConsentReader` contracts for other bricks | 1.1, 5.3 | Done | `BusinessLogicServices/Services/Member*Reader.cs` |
| api-client: typed APIs and `memberKeys` (all, lists, list, details, linkedUsers, tenantAssociations, branchHistory, statusHistory, plus grants, records, administration) | 8 | Done | `packages/api-client/src/memberKeys.ts`, `apis/membersApi.ts`, `memberManagementApi.ts`, `memberAdministrationApi.ts` |
| Unit tests for domain rules (40 tests: lifecycle, links, access, grants, numbers, configuration, records) | 13 | Done (domain only) | `tests/Matrimony.Member.Tests/*.cs` |

### Screens

| Portal | Screen | Route | Status |
|--------|--------|-------|--------|
| Public | My memberships (dashboard: number, status, date, primary manager, bureau, branch, linked users, profile link, recent history) | `/memberships` | Done |
| Public | Register a family member (step-based) | `/memberships/new` | Done |
| Public | Manage membership (shared `MemberWorkspace` tabs, filtered by `allowedOperations`) | `/memberships/[memberId]` | Done |
| Public | Accept an invitation | `/invitation` | Done |
| Public | Profile start with consent (self-registration) | `/profile` | Partial (MEM-33: consent is not enforced on the server for this path) |
| Data Entry | Memberships list (server-side search, filters, sort, paging) | `/memberships` | Partial (P1-6) |
| Data Entry | Membership details: Overview, Linked users, Access grants, Bureau (tenants, branch history and transfer), Relationships, Consents, Tags, History, Requests, Merge | `/memberships/[memberId]` | Done (no Audit History tab; see P2-3) |
| Data Entry | Register walk-in (bureau-assisted, duplicate check, configured fields) | `/register` | Done (no draft, P2-1) |
| Metadata | Member settings: sources, tags, number sequences, field configuration, closure reviews | `/member-settings` | Done |

## 2. Gaps

### P0

| # | Gap | Spec / test | Story | Evidence |
|---|-----|-------------|-------|----------|
| P0-1 | **Done in cycle 3 (MEM-34), kept for history.** **Authorization holes on older endpoints.** (a) `GET /api/members/statistics` has no `RequireAuthorization`, and the host has no fallback policy, so anyone can read the platform-wide counts without signing in. (b) `GET /api/members/assigned?matchmakerId=` lets any staff member list any matchmaker's members in any tenant, with no scope check. (c) `GET /api/members/users/{userId}` needs only `MEMBER.PROFILE.UPDATE` and calls `FindMineAsync(userId)` with no staff-scope check, so it crosses tenants. (d) `GET /api/members` lists everything in scope but needs only the `Staff` role, not `MEMBER.VIEW`. | 6 ("every API must enforce … tenant scope"), 10, MEM-NFR-002/004, MEM-T019 | MEM-19, MEM-26 | `Api/Endpoints/MemberEndpoints.cs` (`MapStaffEndpoints`), `StaffMemberEndpoints.cs`, `Services/MemberAccountService.cs` (`ListAssignedAsync`, `CalculateStatisticsAsync`) |
| P0-2 | **Done in cycle 3 (MEM-34), kept for history.** **Delegates can escalate their own access through link flags.** `PATCH /{memberId}/users/{linkId}` (`MemberLinkManager.UpdateAsync`) and invitations (`Invite`) need only `LinkUser`, which the Membership scope gives. Nothing checks that the actor holds the flags being set. A parent with only `CanManageMembership` can therefore set `CanEditProfile`/`IsPrimary` on their own link, or invite a second login with Profile access. That breaks "a user must not grant access they do not possess" and "relationship never grants access". The same path also lets a non-self manager revoke or demote the member's own SELF link, and flag changes record no reason or event. | 4.5, 4.12, 5.3, MEM-T010, MEM-T021 | MEM-07, MEM-08 | `Helpers/MemberLinkManager.cs`, `Services/MemberUserService.cs` (`UpdateAsync`, `LinkAsync`); compare `MemberGrantWriter.EnsureGrantableAsync` |
| P0-3 | **No client-visible optimistic concurrency.** `MemberAccount` has only the shadow `rowversion` column, and `MemberUnitOfWork` maps `DbUpdateConcurrencyException` to 409. But `PATCH /{memberId}`, lifecycle, link and transfer requests carry no version or `If-Match`, so a stale screen silently overwrites a newer change. Only two saves overlapping inside the same request window are caught. | 4.3 RowVersion, 4.18, MEM-NFR-005, MEM-T016 | MEM-01, MEM-19 | `DTOs/Requests/UpdateMemberRequest.cs`, `LifecycleRequest.cs`, `Repositories/MemberUnitOfWork.cs`; `MemberAccountResponse` exposes no version |
| P0-4 | **No integration, authorization, concurrency or outbox tests in `tests/`.** There are only 40 domain unit tests. MEM-T003, T004, T006, T009, T011, T013, T016, T017, T019, T021 and T022 run nowhere as automated tests against the API and SQL Server. The 37-check smoke run mentioned earlier is not committed. | 13, 15 (DoD 13-15), MEM-NFR-001/002 | MEM-26 | `tests/Matrimony.Member.Tests` holds only `*Tests.cs` over `Domain` types |
| P0-5 | **Matching and Chat done (cycle 3 MAT-26, cycle 2 CHAT-17); the rest is open.** **Suspended, inactive, closed and merged members still reach Matching, Chat and other bricks.** Only Search (projection refresh plus `IMemberStatusReader`), Interest (`InterestEligibilityGuard`), Preferences, Shortlist (deletion), Onboarding and Notification consume member state. Matching, Chat, Profile, Subscription, CRM and PrivacySafety do not subscribe to `MemberSuspended`/`Closed`/`Merged`/`DeletionRequested`, and none has a merge strategy. | 5.7 (owning-brick merge strategies), 5.8 consumer table | MEM-29 (work in the owning bricks) | `grep IMemberEventSubscriber`: only Search, Shortlist, Onboarding and the Member notification subscriber |

### P1

**Cycle 4 (MEM-35):** staff can no longer give Communication or FullManagement access, name someone as the member, or give access to themselves or a colleague. **Still open:** staff receive the code of an invitation they create, so they could accept it with a private account. The code should go to the invited person's phone. The member is notified when a link is added.

| # | Gap | Spec / test | Story | Evidence |
|---|-----|-------------|-------|----------|
| P1-1 | **Outbox delivery is not reliably per-consumer.** (a) `MemberOutboxDispatcher` calls every subscriber with `Task.WhenAll`, so if one fails the whole message is retried and the others receive it again. There is no inbox or deduplication, and no per-subscriber status. (b) The sweep runs once a day (`30 0 * * *`), plus right after each commit, so a failed message can wait up to 24 hours. (c) The after-commit dispatch and the sweep can run at the same time with no claim or lock. (d) The envelope has no `SchemaVersion`, `CorrelationId`, `CausationId` or `TenantId` (baseline common event envelope). | 5.8, MEM-NFR-008, baseline 0 | MEM-25, BL-20-02 | `Services/MemberOutboxDispatcher.cs`, `MemberOutboxSchedule.cs`, `SharedKernel/Members/MemberEventEnvelope` |
| P1-2 | **Deletion and anonymisation are not handed to PrivacySafety.** An approved Delete or Anonymize request closes the member, but the request then stays `Approved` forever. The only way to complete it is a reviewer sending `Decision=Complete` by hand; no PrivacySafety callback or contract confirms that erasure happened. `UnderReview` is never set. | 4.17, 5.6, acceptance "deletion requests are coordinated with Privacy/Safety" | MEM-18 | `Helpers/MemberClosureWorkflow.cs`, `Rules/DeletionRequestRules.cs` |
| P1-3 | **A rejected or cancelled closure always restores Active.** `RestoreActive` goes to `Active` even when the member was `Inactive` before the request. `StatusBeforeRequest` is stored but never read. | 5.2, 4.17 | MEM-18 | `MemberClosureWorkflow.Review`, `Entities/MemberDeletionRequest.cs` |
| P1-4 | **Status reasons are free text, the trace ID is not the request's, and the system actor is null.** `ReasonCode` is required but not checked against a controlled list. `CorrelationId` is a new GUID per change, not the HTTP trace ID. System changes store `ChangedByUserId = null` instead of an explicit system actor. | 4.8, 5.2 ("required reason"), MEM-NFR-003/013 | MEM-12 | `Values/StatusReason.cs`, `Helpers/MemberClock.cs` |
| P1-5 | **The backend does not apply field configuration when validating.** The effective configuration is served (`GET /configuration/fields`), but registration and update do not enforce tenant or branch `required`/`visible`/`editable`. The frontend uses the configuration only on the walk-in form (`useWalkInRegistration`); the family registration, edit and list screens still use fixed labels. | 7.8 ("backend must use the same effective configuration"), MEM-T023 | MEM-24 | `Helpers/MemberFieldConfigurationResolver.cs` (read only), `apps/data-entry-portal/src/hooks/useWalkInRegistration.ts` |
| P1-6 | **The member list has no column visibility, export, bulk actions or full columns.** It shows Number, Type, Source, Branch, Registered and Status. Tenant, primary manager and the row actions (Edit/Transfer/Suspend) are missing, as are debounced search and column settings. MEM-NFR-011 also needs the permission-controlled export. | 7.4, MEM-NFR-011 | MEM-21 | `apps/data-entry-portal/src/mappers/membershipSearchMapper.ts` (`membershipColumns`) |
| P1-7 | **Tenant transfer has no approval step.** One actor who covers both tenants transfers immediately. Decision Q5 says "with approval and transfer history". Branch transfers that cross a tenant are rejected (`BranchOutsideTenant`), which is correct. | 5.4, 7.7, MEM-T013 | MEM-09 | `Services/MemberTenantService.TransferTenantAsync`, `Helpers/MemberTransferWriter.cs` |
| P1-8 | **Duplicate detection ignores profile similarity, and the duplicate check can enumerate members.** No name or date-of-birth similarity is checked through a Profile contract. `POST /duplicates/check` is open to any signed-in user, who can learn whether a member number or user ID has a membership without needing `MEMBER.CREATE`. | 5.1 | MEM-16, MEM-30 | `Helpers/MemberDuplicateChecker.cs`, `Endpoints/MemberRegistrationEndpoints.cs` |
| P1-9 | **Delegated managers cannot edit a family member's profile from the Public Portal.** The wizard edits only the signed-in user's own profile, although `/api/profiles/members/{userId}` already accepts delegates. | 5.3, 7.3 | MEM-27 | `apps/public-portal` profile wizard |
| P1-10 | **The account-owned "profile for my daughter" start path does not require consent on the server.** `PUT /api/members/me` goes through `LegacyRegistrationPlanner` and registers with an empty consent list. The separate family registration (`POST /api/members`) does enforce consent. | 4.13 | MEM-33 | `Helpers/LegacyRegistrationPlanner.cs` |

### P2

| # | Gap | Spec / test | Story | Evidence |
|---|-----|-------------|-------|----------|
| P2-1 | **Bureau registration cannot be saved as a draft.** `RegistrationStatus.Initiated`/`Abandoned` exist but are never used. | 4.9, 7.2 Screen 03 | MEM-32 | `Enums/RegistrationStatus.cs` |
| P2-2 | **Merge cannot be reversed.** `ReversalReference` is stored, but there is no recovery procedure. Merge is also allowed from `Pending`/`Incomplete`/`Inactive`/`Suspended`, while the spec lists only Active → Merged. | 4.16, MEM-LIFE-012 | MEM-31 | `Rules/MemberLifecycle.CanMerge` |
| P2-3 | **The member details screen has no Audit History tab.** Field changes are stored by Admin (`IChangeTracked`), but the workspace does not show them. Registration details appear only in the Overview. | 7.5 | MEM-21 | `packages/ui/src/components/members/MemberTabContent.tsx` |
| P2-4 | **An unclaimed family-managed account cannot be claimed by the candidate's own login.** The candidate is linked by invitation instead, and the profile stays keyed to the dependent account. | 1.1, 16 Q8 | MEM-28 | `Helpers/MemberLinkManager.AcceptAsync` |
| P2-5 | **Pending → Incomplete is a manual staff action.** The `mark-incomplete` endpoint exists, but no system or onboarding trigger moves members automatically. | MEM-LIFE-002 | MEM-11 | `Api/Endpoints/MemberLifecycleEndpoints.cs` |
| P2-6 | **The MCP server has no authentication, and its tools run as the system actor with platform-wide scope.** Keep it on localhost (CLAUDE.md note). | 10 | — | `Mcp/Tools/MemberTools.cs` |
| P2-7 | **`GET /configuration/fields?tenantId=` lets any signed-in user read any tenant's field configuration.** The data is low-sensitivity, but no scope is checked. | 7.8 | MEM-24 | `Endpoints/MemberAdministrationEndpoints.MapFieldEndpoints` |

Closed in cycle 5: staff can't move a placed member directly (`member.move_needs_request`); a bureau transfer to the same bureau is refused; a second bureau no longer changes the member's branch; choosing self-service closes the branch history.

Closed since the previous review: tenant and branch scope on Profile and Preferences staff endpoints (ID-15) is now enforced by `Profile/Helpers/StaffScopeGuard.cs` and `Preferences/Helpers/PreferenceStaffScope.cs`.

## 3. Test scenario coverage (spec section 13)

| Test | Status | Where |
|------|--------|-------|
| MEM-T001-T003 registration | Code only, untested | `RegistrationPlanner` |
| MEM-T004 concurrent numbers | Code (atomic UPDATE), untested | P0-4 |
| MEM-T005 duplicate number rejected | Unique index plus `member.conflict` | untested |
| MEM-T006 unauthorized creation → 403 | Code | untested |
| MEM-T007-T009 links | Unit-tested (`MemberLinkTests`, `MemberAccessTests.RevokedLinksGrantNothing`) | — |
| MEM-T010 parent without profile access | Unit-tested, but open to escalation (P0-2) | `MemberAccessTests` |
| MEM-T011-T013 branch and tenant | Code, untested | P1-7 |
| MEM-T014-T015 lifecycle | Unit-tested | `MemberLifecycleTests` |
| MEM-T016 concurrent update | Not met | P0-3 |
| MEM-T017 merge resolves to target | Partly unit-tested | `MergingMarksTheSourceAndPointsToTheTarget` |
| MEM-T018 deletion request | Unit-tested (rules) | `MemberRecordTests` |
| MEM-T019 cross-tenant denied | Guarded services yes; P0-1 endpoints no | `StaffOutsideTheTenantGetNothing` |
| MEM-T020 system-managed property | Met by DTO shape (`UpdateMemberRequest` has only `MemberType` and `IsTestRecord`) | — |
| MEM-T021 revoked grant | Unit-tested | `RevokedGrantsNoLongerAuthorize` |
| MEM-T022 MemberCreated delivered | Code, untested | P1-1 |
| MEM-T023 tenant field configuration | Unit-tested resolver; backend validation missing | P1-5 |
| MEM-T024 marketing withdrawal | Unit-tested | `MemberRecordTests` |

Last reviewed: 2026-12-06.
