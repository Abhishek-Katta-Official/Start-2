# Member - Requirements

**Brick:** 02.Member (Identity & Member)
**Status:** Draft v2. Built from the Confluence planning pages; needs business review and sign-off.
**Database schema:** `member`
**MVP:** Member business record with immutable member number, lifecycle state machine and status history, self, family-managed and bureau-assisted registration, linked users and delegated access, one primary bureau with branch history, consents, tags, relationships, closure/deletion requests, merge, outbox events and field configuration.
**Last updated:** 2026-12-02

## 1. Purpose

The Member brick manages the person registered as a customer of the platform: business identity (member number, type, status), membership lifecycle, account ownership and delegated management, bureau and branch association, registration source and channel. Login lives in Identity and biodata in Profile; Member only references them by user id.

## 2. Actors

| Actor | Responsibility |
|----|----|
| Candidate | The person looking for a partner; owns the membership (SELF) |
| Parent / guardian / representative | Registers and manages a membership with explicitly granted access |
| Branch staff / matchmaker | Registers walk-ins for their bureau and branch |
| Branch / tenant admin | Suspends, transfers, closes and tags members of their scope |
| Platform admin | Merges duplicates, reviews deletion, configures numbers and fields |

## 3. Portal usage

| Portal | Usage |
|----|----|
| Public Portal | My memberships dashboard, family-managed registration, member workspace (linked users, access grants, consents, requests, history), accept invitation, consent at profile start |
| Data Entry Portal | Memberships list (server-side filters, sorting, paging), member workspace with lifecycle actions, bureau and branch transfer, relationships, tags, merge; walk-in registration creates a bureau-assisted member |
| Metadata Portal | Member settings: registration sources, tags, number sequences, field configuration (platform, tenant, branch), closure and deletion reviews |

## 4. User stories

| ID | Story | Priority |
|----|----|----|
| US-02-01 | As a person, I want to register my own membership with the required consents so that I can start my profile. | P0 |
| US-02-02 | As a parent, I want to create a membership for my daughter and choose exactly what I may do for her. | P0 |
| US-02-03 | As branch staff, I want to register a walk-in for my bureau and branch with a branch member number. | P0 |
| US-02-04 | As a member manager, I want to invite family members and grant expiring access, and revoke it at any time. | P0 |
| US-02-05 | As an administrator, I want member status to change only through approved transitions with a recorded reason. | P0 |
| US-02-06 | As a member, I want to request closure or deletion and have it reviewed. | P0 |
| US-02-07 | As a platform admin, I want to merge a confirmed duplicate without deleting the source record. | P1 |

## 5. Acceptance criteria

**MEM-05 Family-managed registration**

- **Given** a signed-in parent registers a membership for a daughter **when** the registration completes **then** a FamilyManaged member with its own member key and number is created and the parent is the primary PARENT manager with only the access chosen.
- **Given** the parent was not given profile access **when** the parent edits the daughter's profile **then** the request is refused with 403.

**MEM-02 Member numbers**

- **Given** ten walk-ins are registered at the same time **when** numbers are issued **then** every number is unique (e.g. BLR-MBR-000001 to BLR-MBR-000010).

**MEM-11 Lifecycle**

- **Given** a member is Suspended **when** staff suspend again **then** the request is rejected as an invalid transition and no history is written.

**MEM-09 Tenant isolation**

- **Given** a Hyderabad matchmaker searches members **when** results load **then** only members of their bureau or branch appear and other members return 403.

## 6. Functional requirements

| ID | Requirement |
|----|----|
| FR-02-01 | Register members through three kinds: Self, FamilyManaged (dependent account created by the manager in Identity) and BureauAssisted (staff; tenant and branch derived from the staff scope). Idempotent with an idempotency key. |
| FR-02-02 | Issue unique member numbers from branch, tenant or platform sequences (atomic UPDATE ... OUTPUT; optional yearly reset). |
| FR-02-03 | Record the registration source and channel (MemberRegistration, MemberSource) and the consents captured (MemberConsent, append-only). |
| FR-02-04 | Lifecycle: Pending, Incomplete, Active, Inactive, Suspended, ClosureRequested, DeletionRequested, Closed, Merged; every change writes MemberStatusHistory in the same transaction. |
| FR-02-05 | Link several Identity users to a member (MemberUser) with relationship, primary flag and explicit access flags; invitations by code; revoked links stay in history; at least one primary manager. |
| FR-02-06 | Delegate expiring access (MemberAccessGrant: Membership, Profile, Communication, FullManagement); a user can't grant access they don't hold; Profile and Preferences enforce it through IMemberAccessReader. |
| FR-02-07 | Associate members with bureaus (MemberTenant, one active primary) and branches (MemberBranchHistory); transfers close the old record and create a new one. |
| FR-02-08 | Relate member records (MemberRelationship), tag members (MemberTag, MemberTagAssignment), request closure/deletion (MemberDeletionRequest) and merge duplicates (MemberMergeHistory). |
| FR-02-09 | Publish 15 member events through a transactional outbox (MemberOutboxMessage) to IMemberEventSubscriber implementations. |
| FR-02-10 | Configure member fields per platform, tenant and branch (MemberFieldSetting) without loosening higher-level restrictions. |

## 7. Business rules

| ID | Rule |
|----|----|
| BR-02-01 | Member number, public id, status and registration date are system-managed and never editable. |
| BR-02-02 | A relationship type never grants access by itself; access comes only from link flags or grants. |
| BR-02-03 | Staff see a member only through an active tenant association or current branch in their scope (IStaffScopeReader); platform-wide roles see all. |
| BR-02-04 | A branch must belong to the member's tenant; moving to another bureau is a tenant transfer. |
| BR-02-05 | Only one open closure or deletion request per member; deletion is completed by the privacy workflow, financial records are retained. |
| BR-02-06 | Merging never deletes the source member; it becomes Merged and resolves to the retained member for reads. |

## 8. Domain model

**Aggregate root:** Member

| Entity | Table |
|----|----|
| MemberAccount (spec Member) | member.MemberAccounts |
| MemberNumberSequence | member.MemberNumberSequences |
| MemberUser | member.MemberUsers |
| MemberTenant | member.MemberTenants |
| MemberBranchHistory | member.MemberBranchHistory |
| MemberStatusHistory | member.MemberStatusHistory |
| MemberRegistration | member.MemberRegistrations |
| MemberSource | member.MemberSources |
| MemberRelationship | member.MemberRelationships |
| MemberAccessGrant | member.MemberAccessGrants |
| MemberConsent | member.MemberConsents |
| MemberTag | member.MemberTags |
| MemberTagAssignment | member.MemberTagAssignments |
| MemberMergeHistory | member.MemberMergeHistory |
| MemberDeletionRequest | member.MemberDeletionRequests |
| MemberOutboxMessage | member.MemberOutboxMessages |
| MemberFieldSetting | member.MemberFieldSettings |

### State machine

```
Pending -> Incomplete -> Active <-> Inactive; Active <-> Suspended; Active/Inactive -> ClosureRequested | DeletionRequested -> Closed (or back to Active when rejected); open member -> Merged
```

## 9. Domain events

| Direction | Events |
|----|----|
| Publishes | MemberCreated, MemberActivated, MemberSuspended, MemberReactivated, MemberInactivated, MemberClosed, MemberUserLinked, MemberUserUnlinked, MemberTenantAssociated, MemberTenantTransferred, MemberBranchTransferred, MemberAccessGranted, MemberAccessRevoked, MemberMerged, MemberDeletionRequested |
| Consumes | None |

## 10. Non-functional requirements

| ID | Requirement |
|----|----|
| NFR-02-01 | Member numbers unique under concurrent registration (atomic sequence + unique index). |
| NFR-02-02 | Tenant isolation enforced server-side. |
| NFR-02-03 | Optimistic concurrency (rowversion) returns 409. |
| NFR-02-04 | Server-side paging, sorting and filtering for member search. |
| NFR-02-05 | Events published reliably after commit through the outbox. |
| NFR-02-06 | Availability 99.9% or better. |
| NFR-02-07 | API P95 under 500 ms for normal operations; search P95 under 1 s. |
| NFR-02-08 | Encryption in transit and at rest. |
| NFR-02-09 | Tenant isolation is mandatory: tenant context comes from the authenticated identity, never from a client-supplied tenantId. |
| NFR-02-10 | Every administrative and matchmaker action is audited (actor, tenant, action, entity, old and new value, IP, user agent, correlation id). |
| NFR-02-11 | Privacy is member-controlled and enforced on the server. |
| NFR-02-12 | DPDP Act (India) and applicable privacy obligations; soft delete is not legal erasure, so a separate anonymization workflow is required. |
| NFR-02-13 | WCAG-oriented accessibility; OWASP-oriented security. |
| NFR-02-14 | Logs, metrics and traces through OpenTelemetry. |
| NFR-02-15 | Works on phone, tablet and laptop, in browsers and as Android / iOS apps. |

## 11. Jira traceability

- SDLC epic: [SCRUM-9 Profile Creation](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-9) (Idea)
- Journey phases: [Phase 1 Onboarding](../../../docs/requirements/phase-1-onboarding.md), [Phase 2 Matchmaking Path](../../../docs/requirements/phase-2-matchmaking-path.md), [Phase 6 Outcome](../../../docs/requirements/phase-6-outcome.md)
- Existing Jira epic: [SCRUM-9 Profile Creation](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-9) with 172 stories.
- Related Profile stories (profile for, deactivation): [SCRUM-16](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-16)
- Deactivation: [SCRUM-82](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-82)
- Member Management (Brick 02 specification): [SCRUM-353](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-353), [SCRUM-354](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-354), [SCRUM-355](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-355), [SCRUM-356](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-356), [SCRUM-357](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-357), [SCRUM-358](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-358), [SCRUM-359](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-359), [SCRUM-360](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-360), [SCRUM-361](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-361), [SCRUM-362](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-362), [SCRUM-363](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-363), [SCRUM-364](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-364), [SCRUM-365](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-365), [SCRUM-366](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-366), [SCRUM-367](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-367), [SCRUM-368](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-368), [SCRUM-369](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-369), [SCRUM-370](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-370), [SCRUM-371](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-371), [SCRUM-372](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-372), [SCRUM-373](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-373), [SCRUM-374](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-374), [SCRUM-375](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-375), [SCRUM-376](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-376), [SCRUM-377](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-377), [SCRUM-378](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-378), [SCRUM-379](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-379), [SCRUM-380](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-380), [SCRUM-381](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-381), [SCRUM-382](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-382), [SCRUM-383](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-383), [SCRUM-384](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-384), [SCRUM-385](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-385)

## 12. Open questions

- [ ] Decided: one primary bureau with historical and secondary associations.
- [ ] Decided: self, parent/guardian and bureau staff can create members.
- [ ] Decided: one login can manage many members, and many logins can manage one member with delegated permissions.
- [ ] Decided: transfers between bureaus with approval and history; one active branch per bureau.
- [ ] Decided: configurable global, tenant and branch member number sequences.
- [ ] Open: claiming an unclaimed family-managed account by the candidate's own login (currently linked through an invitation).

## 13. Sources

- [Planning Business Model flow PHASE: 1](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/1278137) (local copy: `jira/confluence/1278137-planning-business-model-flow-phase-1.md`)
- [Planning Business Model flow PHASE: 2](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/1278162) (local copy: `jira/confluence/1278162-planning-business-model-flow-phase-2.md`)
- [Profile Creation Requirements](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/2588673) (local copy: `jira/confluence/2588673-profile-creation-requirements.md`)
- [Member Management](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/15499265) (local copy: `jira/confluence/15499265-member-management.md`)
