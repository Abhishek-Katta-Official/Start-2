# 02 - Member

**Group:** Identity & Member
**Main entity:** `MemberAccount` (the specification's `Member`; entities may not share the brick name)
**REST route:** `/api/members`
**MCP tool prefix:** `member_`
**Specification:** Confluence "Member Management" (Brick 02, page 15499265), Jira stories MEM-01 to MEM-26 under SCRUM-9

## Responsibility

The member's business identity: member number, member type, lifecycle status and history, registration source and channel, the logins that may manage the membership (linked users and delegated access grants), bureau and branch association, relationships between members, consents, tags, closure/deletion requests and duplicate merges. Login and security live in Identity; biodata lives in Profile. Other bricks key on the member's user id (`MemberAccount.UserId`).

Detailed requirements: [REQUIREMENTS.md](REQUIREMENTS.md). What is still missing: [docs/gaps/member-brick.md](../../../docs/gaps/member-brick.md).

## Entities (schema `member`)

| Entity | Table | Notes |
|--------|-------|-------|
| `MemberAccount` | `MemberAccounts` | `PublicId`, immutable `MemberNumber`, `MemberType` (Individual, FamilyManaged, BureauCreated), `Status`, registration/activation/suspension/closure dates, `IsTestRecord`, `MergedIntoMemberId`; row version |
| `MemberNumberSequence` | `MemberNumberSequences` | Platform (`MBR`), tenant and branch (`HYD-MBR`, `KRM-MBR`, `BLR-MBR`) sequences; atomic `UPDATE … OUTPUT` increment |
| `MemberUser` | `MemberUsers` | Linked login: relationship, primary flag, access flags, Pending (invitation code) / Active / Revoked |
| `MemberAccessGrant` | `MemberAccessGrants` | Delegated, expiring access: Membership, Profile, Communication, FullManagement |
| `MemberTenant` / `MemberBranchHistory` | `MemberTenants`, `MemberBranchHistory` | One active primary bureau; branch assignments and transfers kept as history |
| `MemberStatusHistory` | `MemberStatusHistory` | Append-only lifecycle history with reason, actor and correlation id |
| `MemberRegistration` / `MemberSource` | `MemberRegistrations`, `MemberSources` | One registration per member; seeded sources (WEBSITE … PARTNER_BUREAU) |
| `MemberRelationship` | `MemberRelationships` | Between two member records; reciprocal reading; never grants access |
| `MemberConsent` | `MemberConsents` | Append-only consent evidence with policy version and channel |
| `MemberTag` / `MemberTagAssignment` | `MemberTags`, `MemberTagAssignments` | Seeded service tags; removal history |
| `MemberMergeHistory` | `MemberMergeHistory` | Merge plan and reference; the source stays as `Merged` |
| `MemberDeletionRequest` | `MemberDeletionRequests` | Close / Delete / Anonymize with review; one open request per member |
| `MemberOutboxMessage` | `MemberOutboxMessages` | Transactional outbox for the 15 member events |
| `MemberFieldSetting` | `MemberFieldSettings` | Field label/help/order/visibility overrides per platform, tenant, branch |

## Rules

- Lifecycle (`Domain/Rules/MemberLifecycle`): Pending → Active / Incomplete; Incomplete → Active; Active ↔ Suspended; Active ↔ Inactive; Active/Inactive → ClosureRequested / DeletionRequested → Closed (or back to Active when rejected); open → Merged. Invalid transitions return `member.invalid_transition`.
- Access (`MemberAccess`, `MemberOperationPolicy`): staff need the `MEMBER.*` permission **and** the member inside their scope (`IStaffScopeReader` from Identity: tenant ids, branch ids, platform-wide); managers need the access scope from their link flags or an effective grant. A manager can't lift a staff suspension.
- Cross-brick contracts (SharedKernel): `IMemberAccessReader` (Profile and Preferences member endpoints accept delegated managers through `AuthorizationPolicies.PermissionOrMemberAccess`), `IMemberEventSubscriber`, `IStaffScopeReader` (Identity), `IUserDirectory` (Identity), `IBranchDirectory` (Branch), `ITenantDirectory` (Tenant).
- Errors: `member.forbidden` → 403, `member.not_found` → 404, `member.conflict` / `member.concurrent_change` / `member.already_registered` → 409, other business rules → 400.

## REST endpoints (all under `/api/members`)

| Area | Routes |
|------|--------|
| Own account (legacy) | `GET/PUT /me`, `PUT /me/path`, `PUT /me/bureau`, `GET /me/memberships` |
| Registration | `POST /` (= `POST /registrations`), `POST /duplicates/check`, `GET /registrations/{id}`, `GET /{memberId}/registration`, `POST /invitations/accept` |
| Member | `GET /{memberId}`, `PATCH /{memberId}`, `GET /by-number/{number}`, `GET /search` (`MEMBER.VIEW`), `GET /options`, `GET /statistics`, `GET /` and `GET /assigned` (staff, legacy) |
| Lifecycle | `POST /{memberId}/activate`, `/suspend`, `/reactivate`, `/inactivate`, `/mark-incomplete`, `/close`; `GET /{memberId}/status-history` |
| Linked users and grants | `GET/POST /{memberId}/users`, `PATCH/DELETE /{memberId}/users/{linkId}`, `POST /{memberId}/users/{linkId}/resend-invitation`, `GET/POST /{memberId}/access-grants`, `DELETE /{memberId}/access-grants/{grantId}` |
| Bureau and branch | `GET/POST /{memberId}/tenants`, `POST /{memberId}/tenants/{membershipId}/transfer`, `GET /{memberId}/branches/history`, `POST /{memberId}/branches`, `POST /{memberId}/branches/transfer` |
| Records | `GET/POST /{memberId}/relationships`, `PATCH /{memberId}/relationships/{id}`, `GET/POST /{memberId}/consents`, `GET/POST /{memberId}/tags`, `DELETE /{memberId}/tags/{assignmentId}` |
| Closure and merge | `GET/POST /{memberId}/deletion-requests`, `POST /{memberId}/deletion-requests/{id}/review`, `GET /deletion-requests` (`MEMBER.DELETE.REVIEW`), `GET /{memberId}/merge/preview`, `POST /{memberId}/merge`, `GET /{memberId}/merges` |
| Administration | `GET/POST /sources`, `PATCH /sources/{id}`, `GET/POST /tags`, `PATCH /tags/{id}`, `GET/POST/PUT /configuration/number-sequences`, `GET /configuration/fields`, `GET/PUT /configuration/field-settings` |
| Staff legacy editor | `GET/PUT /users/{userId}`, `PUT /users/{userId}/bureau`, `PUT /users/{userId}/status` |

## MCP tools

`member_list`, `member_find`, `member_find_by_number`, `member_search`, `member_list_status_history`, `member_list_assigned`, `member_calculate_statistics` (all read-only, system actor).

## Events and outbox

Entities raise `MemberDomainEvent`s; `MemberUnitOfWork` writes them to `MemberOutboxMessages` in the same `SaveChanges`. After commit `MemberChangeCommitter` enqueues `MemberOutboxDispatcher` (also run at startup and daily at 00:30 UTC), which delivers each message to every `IMemberEventSubscriber` and retries failures up to 10 times. `MemberNotificationSubscriber` sends in-app notifications for created, linked, unlinked, granted, revoked and status events.

## Projects

| Project | Contains | References |
|---------|----------|------------|
| `Matrimony.Member.Domain` | `Entities/`, `Enums/`, `Events/`, `Queries/`, `Repositories/`, `Rules/`, `Values/` | SharedKernel |
| `Matrimony.Member.Models` | `ValueObjects/` | none |
| `Matrimony.Member.DTOs` | `Requests/`, `Responses/` | none |
| `Matrimony.Member.BusinessLogicServices` | `Interfaces/`, `Services/`, `Helpers/`, `Mappers/` | Domain, Models, DTOs, Integrations.Abstractions |
| `Matrimony.Member.Infrastructure` | `Persistence/` (`MemberDbContext`, `Configurations/`, `Migrations/`, `Seeds/`, outbox collector), `Repositories/` | Domain, DataLayer |
| `Matrimony.Member.Api` | `Endpoints/` | BusinessLogicServices, DTOs, Infrastructure |
| `Matrimony.Member.Mcp` | `Tools/` | BusinessLogicServices, DTOs, Infrastructure |

Unit tests: `tests/Matrimony.Member.Tests` (lifecycle, access, links, records, numbers and field configuration).
