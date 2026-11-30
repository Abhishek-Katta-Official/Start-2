# Member - Requirements

**Brick:** 02.Member (Identity & Member)
**Status:** Draft v2. Built from the Confluence planning pages; needs business review and sign-off.
**Database schema:** `member`
**MVP:** Member record, profile ownership, membership status, single tenant membership. Multi-bureau membership in V1.
**Last updated:** 2026-11-30

## 1. Purpose

The Member is the central business aggregate: the candidate looking for a partner. It links a user to profiles, preferences, verification, subscriptions and bureau memberships, and keeps the member lifecycle.

## 2. Actors

| Actor | Responsibility |
|----|----|
| Candidate | The person looking for a partner |
| Parent / family member | Creates or manages the profile on the candidate's behalf |
| Matchmaker | Creates and manages clients in the assisted path |
| Branch Admin | Manages members of the branch |

## 3. Portal usage

| Portal | Usage |
|----|----|
| Public Portal | Own account, pause, mark as married, delete request |
| Data Entry Portal | Register walk-in clients, change status, assign branch |
| Metadata Portal | Lifecycle reasons, member code format |

## 4. User stories

| ID | Story | Priority |
|----|----|----|
| US-02-01 | As a parent, I want to create a profile for my daughter so that I can search on her behalf. | P0 |
| US-02-02 | As a matchmaker, I want to register a walk-in client at my branch so that I can start assisted matchmaking. | P0 |
| US-02-03 | As a member, I want to pause my account so that I am hidden while I talk to someone. | P2 |
| US-02-04 | As a member, I want to mark myself as married so that my profile leaves search and matching. | P2 |

## 5. Acceptance criteria

**US-02-01 Family creates a profile**

- **Given** a signed-in father chooses Profile For = Daughter **when** he completes basic information **then** a member is created with CreatedBy = father, Candidate = daughter and ProfileCreationMode = Family.
- **Given** a member is created **when** it is saved **then** it receives a public MemberCode such as MBR-HYD-000123 and never exposes its internal id.

## 6. Functional requirements

| ID | Requirement |
|----|----|
| FR-02-01 | Create a member linked to a user, with Profile For (Myself, Son, Daughter, Brother, Sister, Relative, Client, Other). |
| FR-02-02 | Record profile ownership: CreatedBy, OwnedBy, Candidate and ManagedBy (e.g. father creates, candidate owns, matchmaker manages). |
| FR-02-03 | Record ProfileCreationMode: Self, Family, Matchmaker, Admin. |
| FR-02-04 | Generate a public MemberCode per tenant and branch. |
| FR-02-05 | Keep User, Member, Profile, Membership and Verification statuses as separate fields. |
| FR-02-06 | Link a member to tenants through MemberTenant (membership status, source, joined date, branch, assigned matchmaker, visibility). |
| FR-02-07 | Pause, resume, mark as married (optional success story) and request deletion. |
| FR-02-08 | Deletion is a deactivation plus a separate anonymization workflow for legal erasure. |

## 7. Business rules

| ID | Rule |
|----|----|
| BR-02-01 | UNIQUE(UserId) for the candidate's own member record. |
| BR-02-02 | Paused, married, suspended and deleted members are hidden from search, matching and recommendations. |
| BR-02-03 | Only the owner, the manager and staff of the same tenant can change a member's status. |
| BR-02-04 | Never trust a tenantId sent by the client. |

## 8. Domain model

**Aggregate root:** Member

| Entity | Table |
|----|----|
| Member | member.members |
| MemberTenant | member.member_tenants |
| MemberOwnership | member.member_ownerships |

### State machine

```
Registered -> ProfileIncomplete -> ProfileComplete -> VerificationPending -> Verified -> Active -> Suspended / Deactivated / Married
```

## 9. Domain events

| Direction | Events |
|----|----|
| Publishes | MemberRegistered, MemberStatusChanged, MemberMarried |
| Consumes | UserRegistered, VerificationApproved |

## 10. Non-functional requirements

| ID | Requirement |
|----|----|
| NFR-02-01 | Status changes are audited with the reason and actor. |
| NFR-02-02 | Availability 99.9% or better. |
| NFR-02-03 | API P95 under 500 ms for normal operations; search P95 under 1 s. |
| NFR-02-04 | Encryption in transit and at rest. |
| NFR-02-05 | Tenant isolation is mandatory: tenant context comes from the authenticated identity, never from a client-supplied tenantId. |
| NFR-02-06 | Every administrative and matchmaker action is audited (actor, tenant, action, entity, old and new value, IP, user agent, correlation id). |
| NFR-02-07 | Privacy is member-controlled and enforced on the server. |
| NFR-02-08 | DPDP Act (India) and applicable privacy obligations; soft delete is not legal erasure, so a separate anonymization workflow is required. |
| NFR-02-09 | WCAG-oriented accessibility; OWASP-oriented security. |
| NFR-02-10 | Logs, metrics and traces through OpenTelemetry. |
| NFR-02-11 | Works on phone, tablet and laptop, in browsers and as Android / iOS apps. |

## 11. Jira traceability

- SDLC epic: [SCRUM-9 Profile Creation](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-9) (Idea)
- Journey phases: [Phase 1 Onboarding](../../../docs/requirements/phase-1-onboarding.md), [Phase 2 Matchmaking Path](../../../docs/requirements/phase-2-matchmaking-path.md), [Phase 6 Outcome](../../../docs/requirements/phase-6-outcome.md)
- Existing Jira epic: [SCRUM-9 Profile Creation](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-9) with 90 stories.
- Related Profile stories (profile for, deactivation): [SCRUM-16](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-16)
- Deactivation: [SCRUM-82](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-82)

## 12. Open questions

- [ ] Option A (one tenant per member) or Option B (multiple tenant memberships, recommended)?
- [ ] Can a member move from one bureau to another?
- [ ] Can a member use the digital platform and a bureau at the same time?
- [ ] Should a marriage outcome be recorded?

## 13. Sources

- [Planning Business Model flow PHASE: 1](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/1278137) (local copy: `jira/confluence/1278137-planning-business-model-flow-phase-1.md`)
- [Planning Business Model flow PHASE: 2](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/1278162) (local copy: `jira/confluence/1278162-planning-business-model-flow-phase-2.md`)
- [Profile Creation Requirements](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/2588673) (local copy: `jira/confluence/2588673-profile-creation-requirements.md`)
