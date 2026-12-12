# Identity - Requirements

**Brick:** 01.Identity (Identity & Member)
**Status:** Draft v2. Built from the Confluence planning pages; needs business review and sign-off.
**Database schema:** `identity`
**MVP:** Registration, phone OTP, login, JWT + refresh, password reset, roles. MFA, social login and device management in V1.
**Last updated:** 2026-12-12

## 1. Purpose

Answer "who is this person and how are they allowed to access the platform?". Identity owns users, credentials, sessions, roles and permissions. A User is not a Member: one user can act as a Member, Matchmaker, Branch Admin or System Admin.

## 2. Actors

| Actor | Responsibility |
|----|----|
| Guest | Registers and verifies phone/email |
| Member / Premium Member | Signs in, manages sessions and devices |
| Matchmaker, Branch Admin, Support Agent, Finance | Staff sign-in with tenant-scoped roles |
| Super Admin | Manages roles and permissions |

## 3. Portal usage

| Portal | Usage |
|----|----|
| Public Portal | Register, sign in, OTP, reset password, manage devices |
| Data Entry Portal | Staff sign in |
| Metadata Portal | Roles, permissions and permission matrix |

## 4. User stories

| ID | Story | Priority |
|----|----|----|
| US-01-01 | As a guest, I want to register with my mobile number so that I can create a profile. | P0 |
| US-01-02 | As a member, I want to sign in with a password or OTP so that I can use the platform on any device. | P0 |
| US-01-03 | As a member, I want to reset my password through OTP so that I can recover my account. | P1 |
| US-01-04 | As a member, I want to see and sign out of my active devices so that my account stays secure. | P2 |
| US-01-05 | As a super admin, I want to assign roles and permissions so that staff only reach the features their role allows. | P1 |
| US-01-06 | As a bureau administrator, I want walk-in registration to create member logins only and to refuse staff roles and placement it would ignore (ID-24). | P0 |
| US-01-07 | As the platform, I want each account's last activity shared with other bricks through IMemberActivityReader so that search can show recently active members (ID-23). | P1 |

## 5. Acceptance criteria

**US-01-01 Register with mobile number**

- **Given** a guest enters a valid mobile number **when** they request an OTP **then** a 6-digit OTP is sent and expires after 5 minutes.
- **Given** a guest enters the correct OTP **when** they submit it **then** the user is created with a verified phone and signed in.
- **Given** a mobile number already has an account **when** a guest tries to register with it **then** registration is refused and sign-in is offered.

**US-01-02 Sign in**

- **Given** a user enters wrong credentials 5 times **when** they try again **then** the account is locked for 15 minutes and the attempt is logged.

**ID-24 Walk-in registration**

- **Given** a matchmaker posts /api/identity/users with roleCode PLATFORM_ADMIN **when** it is validated **then** identity.walk_in_role_not_allowed is returned and no account is created.

## 6. Functional requirements

| ID | Requirement |
|----|----|
| FR-01-01 | Register with mobile number (primary) or email; verify by OTP. |
| FR-01-02 | Sign in with password or OTP; Google and Apple sign-in in V1. |
| FR-01-03 | Issue short-lived JWT access tokens and rotating refresh tokens; revoke on sign-out and password change. |
| FR-01-04 | MFA (TOTP or OTP) for staff roles; optional for members. |
| FR-01-05 | Session and device management: list, rename and revoke sessions. |
| FR-01-06 | Roles: Guest, Member, Premium Member, Matchmaker, Branch Admin, Super Admin, Support Agent, Finance. |
| FR-01-07 | RBAC plus policy-based and resource-ownership authorization; permissions grouped in a permission matrix. |
| FR-01-08 | Record every sign-in attempt (success and failure) with IP and device. |

## 7. Business rules

| ID | Rule |
|----|----|
| BR-01-01 | One user per verified mobile number. |
| BR-01-02 | User is separate from Member, Matchmaker and Admin records; a user can hold several of these roles. |
| BR-01-03 | Staff roles always carry a tenant and, where relevant, a branch. |
| BR-01-04 | Authorization never relies on role-name checks in code; use permissions and policies. |
| BR-01-05 | Passwords are hashed (ASP.NET Core Identity defaults); OTPs are rate-limited. |
| BR-01-06 | POST /api/identity/users creates Member logins only; a non-member roleCode returns identity.walk_in_role_not_allowed and tenantId/branchId return identity.walk_in_placement_not_allowed (ID-24). |
| BR-01-07 | LastActiveOn changes on sign-in and on refresh, at most once per 15 minutes; only member accounts are exposed through IMemberActivityReader (ID-23). |

## 8. Domain model

**Aggregate root:** User

| Entity | Table |
|----|----|
| User | identity.users |
| UserCredential | identity.user_credentials |
| UserContact | identity.user_contacts |
| UserSession | identity.user_sessions |
| RefreshToken | identity.refresh_tokens |
| Role, Permission | identity.roles, identity.permissions |
| UserRole, RolePermission, UserPermission | identity.user_roles, identity.role_permissions, identity.user_permissions |
| LoginAttempt | identity.login_attempts |
| MfaConfiguration | identity.mfa_configurations |
| VerificationCode | identity.verification_codes |

### State machine

```
Registered -> PhoneVerified -> Active -> Locked / Suspended / Deactivated
```

## 9. Domain events

| Direction | Events |
|----|----|
| Publishes | UserRegistered, UserVerified, UserSignedIn, UserLocked |
| Consumes | None |

## 10. Non-functional requirements

| ID | Requirement |
|----|----|
| NFR-01-01 | OTP valid 5 minutes, max 3 resends per 15 minutes. |
| NFR-01-02 | Access token lifetime 15 minutes; refresh token 30 days with rotation. |
| NFR-01-03 | Availability 99.9% or better. |
| NFR-01-04 | API P95 under 500 ms for normal operations; search P95 under 1 s. |
| NFR-01-05 | Encryption in transit and at rest. |
| NFR-01-06 | Tenant isolation is mandatory: tenant context comes from the authenticated identity, never from a client-supplied tenantId. |
| NFR-01-07 | Every administrative and matchmaker action is audited (actor, tenant, action, entity, old and new value, IP, user agent, correlation id). |
| NFR-01-08 | Privacy is member-controlled and enforced on the server. |
| NFR-01-09 | DPDP Act (India) and applicable privacy obligations; soft delete is not legal erasure, so a separate anonymization workflow is required. |
| NFR-01-10 | WCAG-oriented accessibility; OWASP-oriented security. |
| NFR-01-11 | Logs, metrics and traces through OpenTelemetry. |
| NFR-01-12 | Works on phone, tablet and laptop, in browsers and as Android / iOS apps. |

## 11. Jira traceability

- SDLC epic: [SCRUM-98 EPIC-09: Authentication & Authorization](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-98) (Idea)
- Journey phases: [Phase 1 Onboarding](../../../docs/requirements/phase-1-onboarding.md), [Phase 7 Cross-cutting Platform](../../../docs/requirements/phase-7-cross-cutting-platform.md)
- Related Profile stories (phone/email verification): [SCRUM-69](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-69), [SCRUM-70](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-70), [SCRUM-71](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-71), [SCRUM-72](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-72), [SCRUM-73](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-73), [SCRUM-74](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-74), [SCRUM-75](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-75)

## 12. Open questions

- [ ] Which social sign-in providers at launch?
- [ ] Is MFA mandatory for Matchmaker and Branch Admin roles?
- [ ] Should family members (father, mother, guardian) get their own logins with limited permissions?

## 13. Sources

- [Start Project Master Prompt](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/360449) (local copy: `jira/confluence/360449-start-project-master-prompt.md`)
- [Planning Business Model flow PHASE: 1](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/1278137) (local copy: `jira/confluence/1278137-planning-business-model-flow-phase-1.md`)
- [Planning Business Model flow PHASE: 2](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/1278162) (local copy: `jira/confluence/1278162-planning-business-model-flow-phase-2.md`)
- [ChatGPT Prompt for Epic Creation](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/491521) (local copy: `jira/confluence/491521-chatgpt-prompt-for-epic-creation.md`)
