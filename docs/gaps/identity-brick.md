# Identity brick — gap analysis

Compares the Identity requirement specification 01.01 (Confluence "Identity brick") with the code in `src/Bricks/01.Identity`, `packages/api-client`, `packages/ui` and the three portals.

**Decisions frozen for the first release (spec section 33):** phone OTP plus email/phone and password; separate token delivery (web: HTTP-only refresh cookie, native: secure storage); one shared User for members and staff; MFA mandatory for administrators later (ID-19); custom roles allowed with scope restrictions. Built in the first pass: the core (ID-01 to ID-18 except MFA and external login).

**Deliberate differences from the spec:** routes are `/api/identity/...` (no `/v1`), the backend is .NET 10 (not .NET 8) in the brick layout from `CLAUDE.md`, and the frontend is Expo Router with the shared `useFormState` hooks instead of React Router, React Hook Form and Zod.

## 1. Summary of missing parts

| # | Missing part | Spec section | Story |
|---|--------------|--------------|-------|
| 1 | Multi-factor authentication (methods, enrolment, recovery codes, mandatory for admins) | 16, 21.2, 22 ID-SEC-010 | ID-19 |
| 2 | External login providers (Google, Apple) | 17 | ID-20 |
| 3 | Tenant and branch scope enforced on every request | 18, 21.8, 22 ID-SEC-008 | ID-15 (needs JP7-06) |
| 4 | Delegated administration: tenant admins only inside their tenant, branch admins only inside their branch | 11, 21.7 | ID-13 |
| 5 | Remaining role-based endpoints moved to permission policies; resource ownership checks | 10, 21.8 | ID-14 |
| 6 | IP and global rate limiting for login, OTP and recovery endpoints | 14, 22 ID-SEC-005 | BL-09-02 |
| 7 | Atomic refresh-token rotation (no double rotation under concurrent requests) | 8, 21.4 | ID-08 follow-up |
| 8 | Friendly error for concurrent duplicate registration (unique index violation returns 500) | 21.1 ID-REG-010 | ID-04 follow-up |
| 9 | Identity configuration screen (registration, login, password, verification, MFA, session settings) | 24.7 | ID-16 |
| 10 | Create, invite and edit users from the Metadata Portal | 23.2, 24.4 | ID-16, BL-09-05, BL-09-07 |
| 11 | Property-level field configuration contract (`FieldConfiguration`) and admin-defined presentation settings | 20, 24.6 | new story needed |
| 12 | Permission-aware menus and buttons in the portals | 25 | ID-14 |
| 13 | Domain events (`UserRegistered`, `UserSuspended`, `UserRoleAssigned`, …) published to other bricks | 28 | BL-04-05 (outbox) |
| 14 | Security event stream, suspicious-pattern detection, observability dashboards | 14, 22 ID-SEC-012/014 | ID-21 |
| 15 | Contact change history and notice to the previous contact | 5.3, 21.6 | ID-02 follow-up |
| 16 | Password history, breached-password screening, forced password change flow | 6 | ID-03 follow-up |
| 17 | Account deletion and data-retention workflow behind `PendingDeletion` | 4.2, 21.9 | BL-11-02 |
| 18 | Committed integration, concurrency and brute-force tests | 29, 30 | ID-22 |
| 19 | Signing keys from secret storage and asymmetric signing | 22 ID-SEC-003 | BL-09-03 |

## 2. Entities (spec sections 3–18)

| # | Entity | Status | Table | What is missing |
|---|--------|--------|-------|-----------------|
| 1 | User | Done | `identity.UserAccounts` | Username login (not enabled by decision). Deletion workflow for `PendingDeletion`. |
| 2 | UserContact | Done | `identity.UserContacts` | History of contact changes; notice to the previous contact; country-code selector (phones assume +91). |
| 3 | UserCredential | Done | `identity.UserCredentials` | Password history, breached-password screening, `MustChangePassword` flow. |
| 4 | UserSession | Done | `identity.UserSessions` | Device name is taken from the first user-agent token; no browser/OS parsing. |
| 5 | RefreshToken | Partial | `identity.RefreshTokens` | Rotation is not atomic under concurrent refreshes of the same token. |
| 6 | Role | Done | `identity.Roles` | — |
| 7 | Permission | Done | `identity.Permissions` | Permissions can't be activated/deactivated from the UI (catalogue is seeded). |
| 8 | UserRole | Partial | `identity.UserRoles` | Tenant and branch IDs are not validated against the Tenant and Branch bricks; tenant/branch admins are not limited to their own scope; expiry can't be set from the UI. |
| 9 | RolePermission | Done | `identity.RolePermissions` | — |
| 10 | UserPermission | Partial | `identity.UserPermissions` | The Users screen adds overrides at platform scope only and without an expiry. |
| 11 | LoginAttempt | Done | `identity.LoginAttempts` | Suspicious-pattern detection across IPs and accounts. |
| 12 | VerificationChallenge | Done | `identity.VerificationChallenges` | — |
| 13 | MfaMethod | Missing | — | Whole entity and workflow (ID-19). |
| 14 | ExternalLogin | Missing | — | Whole entity and workflow (ID-20). |
| 15 | UserTenantAccess | Partial | `identity.UserTenantAccess` | Stored and managed, but not checked on requests; no default-context switching. |

## 3. Workflows (spec section 21)

| Workflow | Status | What is missing |
|----------|--------|-----------------|
| 21.1 Registration | Partial | ID-REG-008: the initial role is always `MEMBER` (no channel-specific roles). ID-REG-009: no dedicated registration audit event. ID-REG-010: concurrent duplicates fail with 500 instead of a safe message. A registered but unverified user who signs in with a password gets the generic error instead of a "verify first" prompt. |
| 21.2 Login | Partial | MFA step; IP rate limiting; "remember device". |
| 21.3 Logout | Done | — |
| 21.4 Refresh token | Partial | Atomic rotation. |
| 21.5 Password reset | Done | Security notice is sent through the development logging channel until a real email/SMS provider is plugged in. |
| 21.6 Contact update | Partial | Notice to the previous contact; contact change history. |
| 21.7 Role and permission management | Partial | Role expiry in the UI; tenant/branch delegation limits; audit history of role and permission changes shown in the UI. |
| 21.8 Authorization evaluation | Partial | Tenant context and resource ownership steps; many bricks still use role policies. |
| 21.9 Account status lifecycle | Done | Status history is recorded in the change history (`/api/admin/history`) but not shown on the Users screen. |

## 4. Security and non-functional requirements (spec section 22)

| ID | Requirement | Status | Note |
|----|-------------|--------|------|
| ID-SEC-001 | Secure password hashing | Done | ASP.NET Core Identity hasher |
| ID-SEC-002 | Refresh tokens stored as hashes | Done | SHA-256 |
| ID-SEC-003 | Signed access tokens with approved algorithms | Partial | HS256 with a development key; production needs secret storage (BL-09-03) |
| ID-SEC-004 | HTTPS for authentication endpoints | Partial | Development runs on HTTP; cookies become `Secure` automatically on HTTPS |
| ID-SEC-005 | Rate limiting on login and OTP | Partial | Account lockout and per-user code limits; no IP/global rate limiting |
| ID-SEC-006 | No sensitive values in logs | Partial | Development returns OTPs in responses (`Identity:Otp:ExposeCodeInResponse`) and the logging channel writes message values; both are development-only |
| ID-SEC-007 | Backend authorization | Partial | Permission policies on Identity administration, member editing and revert; other endpoints are role-based |
| ID-SEC-008 | Tenant and branch scope server-side | Missing | Needs tenant resolution (JP7-06) |
| ID-SEC-009 | Auditable security changes | Partial | Login attempts, status changes, session revocation reasons; no role-change audit view |
| ID-SEC-010 | MFA | Missing | ID-19 |
| ID-SEC-011 | View and revoke own sessions | Done | Account › Sessions |
| ID-SEC-012 | Suspicious login detection | Missing | ID-21 |
| ID-SEC-013 | Safe error messages | Done | Unknown identifier and wrong password return the same error; recovery responses are identical |
| ID-SEC-014 | Observable auth events | Missing | ID-21 |

## 5. APIs (spec section 23)

| Spec endpoint | Built as | Status |
|---------------|----------|--------|
| POST `/register` | POST `/api/identity/register` | Done |
| POST `/verify-email`, `/verify-phone` | POST `/api/identity/register/verify` (one endpoint for both) | Done |
| POST `/resend-verification` | POST `/api/identity/register/resend` | Done |
| POST `/login`, `/refresh`, `/logout`, `/logout-all` | same under `/api/identity` | Done |
| POST `/forgot-password`, `/reset-password`, `/change-password` | `/api/identity/password/forgot`, `/reset`, `/change` | Done |
| POST `/change-contact`, `/verify-new-contact` | POST `/api/identity/me/contacts`, `/me/contacts/verify` | Done |
| GET/PATCH `/users/me` | GET/PATCH `/api/identity/me` | Done |
| `/users/me/contacts` (list, add, update, deactivate) | `/api/identity/me/contacts`, `PUT …/{id}/primary`, `DELETE …/{id}` | Done |
| `/users/me/sessions` (list, revoke) | `/api/identity/me/sessions` | Done |
| GET `/users`, GET `/users/{id}` | same under `/api/identity` | Done |
| POST `/users` (admin create) | Walk-in registration by phone only | Partial |
| PATCH `/users/{id}` (admin edit) | — | Missing |
| POST `/users/{id}/suspend`, `/reactivate`, `/unlock` | same, plus `/deactivate` | Done |
| GET/DELETE `/users/{id}/sessions` | Sessions in the user details; DELETE one or all | Done |
| `/roles` list, create, update | GET, POST, PUT `/api/identity/roles` | Done |
| GET `/roles/{id}` | Included in the list | Partial |
| POST/DELETE `/roles/{id}/permissions` | PUT `/roles/{id}/permissions` (replace in one save) | Done |
| GET `/permissions` | same | Done |
| `/users/{id}/roles` list, assign, revoke | Roles in the user details; POST, DELETE | Done |
| GET `/users/{id}/effective-permissions` | same | Done |
| Per-API unit and integration tests | Unit tests for rules; scenario checks not committed | Partial |

## 6. Frontend (spec sections 24–25)

| Area | Status | What is missing |
|------|--------|-----------------|
| Registration | Done | Country-code selector; terms text is a placeholder |
| Login | Partial | "Remember device"; external login buttons |
| Verification | Done | Change destination |
| Password recovery | Done | — |
| MFA screens | Missing | ID-19 |
| My account, Contacts, Security, Sessions | Done | MFA settings |
| User list | Partial | Public ID column, verification and MFA filters, sorting, tenant/branch filter, export |
| User details | Partial | Contacts tab, audit history tab, confirmation dialogs for sensitive actions, edit user |
| Create user | Missing | ID-16 |
| Role list and editor | Done | "System role" column; role code is fixed after creation |
| Permission list | Done | Shown as the role-by-permission matrix |
| Property-level field configuration (24.6) | Missing | `FieldConfiguration` contract and admin presentation settings |
| Identity configuration screen (24.7) | Missing | Settings are in `appsettings` (`Identity:Policy`, `Identity:Otp`, `Jwt`) |
| Protected routes | Done | `RequireSession`, `RequireStaff`, `RequirePlatformAdmin` wait for session restore |
| Permission-aware menus and buttons | Missing | Menus show every item; screens check the role |
| Session expiry handling | Done | Refresh once on 401, then sign out |

## 7. Domain events (spec section 28)

None of the events are published yet. Bricks coordinate through the portals and SharedKernel contracts today. Needed: `UserRegistered`, `UserActivated`, `UserSuspended`, `UserDeactivated`, `UserContactVerified`, `UserPasswordChanged`, `UserRoleAssigned`, `UserRoleRevoked`, `UserTenantAccessGranted`, `UserTenantAccessRevoked`, `UserSessionRevoked` (with the integration-event outbox, BL-04-05).

## 8. Acceptance criteria (spec section 29)

| Criterion | Status |
|-----------|--------|
| Register with configured identifiers; duplicates rejected; verification works | Done |
| Login; invalid credentials rejected safely; lockout; password reset and change | Done |
| MFA for enabled accounts | Missing |
| Logout, logout-all, refresh rotation, reuse detection | Done |
| User details, permitted updates, add/verify contact, change primary | Done |
| Users can't change system-managed properties; status transitions follow rules | Done |
| Create roles, assign permissions, assign roles | Done |
| Tenant and branch scope enforced | Missing |
| Expired role assignments stop granting access; user overrides; effective permissions | Done |
| Unauthorized access rejected by backend policies | Partial |
| All authentication, account, user management and role screens | Partial (MFA, create user, configuration) |
| Property-level field configurations respected | Missing |
| Validation, loading, empty, error and success states; responsive layouts | Done |
| No plain-text passwords or tokens stored; no sensitive values in production logs | Done |
| Rate limiting | Partial |
| Audit events | Partial |
| Tenant/branch authorization tests; concurrency tests | Missing |
| Unit and integration tests pass; API documentation (Swagger) | Partial (unit tests and Swagger done) |

## 9. Test scenarios (spec section 30)

Scenario checks ran against the live API (40 checks, all passing) but are not committed to the repository. Unit tests are in `tests/Matrimony.Identity.Tests` (13 tests).

| Test | Status | Test | Status |
|------|--------|------|--------|
| ID-T001 Register new email | Pass | ID-T011 Reuse old refresh token | Pass |
| ID-T002 Register existing email | Pass | ID-T012 Logout | Pass |
| ID-T003 Verify valid OTP | Pass | ID-T013 Logout all devices | Pass |
| ID-T004 Verify expired OTP | Unit-tested rule only | ID-T014 Assign role | Pass |
| ID-T005 Reuse verified OTP | Pass | ID-T015 Assign unauthorized platform role | Partial (self-assignment refused; tenant-admin case needs ID-13) |
| ID-T006 Valid login | Pass | ID-T016 Access another tenant's resource | Missing (needs ID-15) |
| ID-T007 Wrong password | Pass | ID-T017 Revoke role | Pass |
| ID-T008 Suspended account login | Pass | ID-T018 Expired role assignment | Unit test |
| ID-T009 Lockout threshold | Pass | ID-T019 Disabled account login | Pass |
| ID-T010 Refresh valid token | Pass | ID-T020 PasswordHash not exposed | Pass |

Still needed: concurrency (registration, refresh), brute force across IPs, MFA recovery, token expiry timing, privilege escalation through overrides.

## 10. Definition of Done (spec section 32)

| # | Item | Status |
|---|------|--------|
| 1 | All 15 entities implemented or formally deferred | 13 built; MFA and external login deferred by decision |
| 2 | Database constraints and EF Core configurations | Done (migration `AddIdentityAccessControl`) |
| 3 | Registration, authentication, recovery, session and authorization workflows | Done except MFA |
| 4 | Tenant and branch access enforced | Missing |
| 5 | Roles and permissions manageable | Done |
| 6 | Property-level backend and frontend configurations | Partial (backend yes, `FieldConfiguration` no) |
| 7 | API contracts documented | Done (Swagger) |
| 8 | Security and audit requirements | Partial |
| 9 | Frontend screens | Partial |
| 10 | Unit, integration, authorization and security tests | Partial |
| 11 | Integrates with Member without member fields in Identity | Done |
