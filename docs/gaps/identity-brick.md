# Identity brick — gap analysis

Compares the detailed spec `docs/specs/01-identity.md` (Brick 01 — Identity, sections 1–33, stories ID-01..ID-22, tests ID-T001..ID-T020) with the code in `src/Bricks/01.Identity`, `tests/Matrimony.Identity.Tests`, `packages/api-client`, `packages/ui` and the three portals. Re-verified in code on 2026-12-06; earlier versions of this file overstated a few items (see "Corrections to the previous version").

**Overall coverage:** about 60 %. Authentication, sessions, recovery, contacts and the role/permission catalogue are done. Scope (tenant/branch) enforcement, delegated administration, rate limiting, audit/events, MFA, external login and committed integration tests are missing or partial. Several authorization paths are **unscoped** (see P0).

**Decisions frozen for the first release (spec section 33):** email + phone registration plus phone OTP; separate token delivery (web: HTTP-only `matrimony_refresh` cookie, native: secure storage); one shared User for members and staff; MFA mandatory for platform/tenant admins later (ID-19); custom roles allowed with scope restrictions.

**Decisions taken (spec vs CLAUDE.md, CLAUDE.md wins):** routes `/api/identity/...` (no `/v1`); .NET 10, SQL Server schema `identity`, PascalCase table names (`UserAccounts`, `UserRoles`, …) instead of `identity.users` snake_case; entity names `UserAccount`, `AccessRole`, `AccessPermission`, `UserRoleAssignment`, `UserPermissionOverride` (entity names may not equal the brick name and must avoid framework clashes); timestamps named `…On`; Expo Router + `useFormState` instead of React Router, React Hook Form and Zod; errors are `BusinessRuleException` codes `identity.<reason>`. Phone OTP sign-in creates an Active account on first verified code (Path A quick start), which is an addition to the spec's registration workflow. Role/permission PATCH/POST/DELETE endpoints were built as PUT-replace endpoints.

## 1. What is done (verified)

| Area | Evidence |
|------|----------|
| User, contact, credential, session, refresh token, role, permission, role-permission, user-role, user-permission, login attempt, verification challenge, tenant access entities | `Matrimony.Identity.Domain/Entities/*.cs`, one configuration each in `Matrimony.Identity.Infrastructure/Persistence/Configurations/`, migrations `InitialCreate` … `AddInterestPermissions` |
| Unique indexes: `PublicId`, `(ContactType, NormalizedValue)` filtered on active, role code, permission code, `(RoleId, PermissionId)`, credential `UserId`, refresh `TokenHash` | `UserAccountMappingExtensions.cs`, `UserContactConfiguration.cs`, `AccessRoleConfiguration.cs`, `AccessPermissionConfiguration.cs`, `RolePermissionConfiguration.cs`, `UserCredentialConfiguration.cs`, `RefreshTokenConfiguration.cs` |
| RowVersion on every entity (shadow `rowversion` concurrency token) | `DataLayer/Conventions/EntityTypeBuilderConventions.cs` |
| Registration (email or phone + password, terms, pending status, verification challenge, MEMBER role) | `Services/RegistrationService.cs`, `Helpers/AccountRegistrar.cs`, `Domain/Rules/RegistrationRules.cs` |
| Verification challenges: hashed code, expiry, 5 attempts, single use, superseded on resend, 5 per hour per user | `Entities/VerificationChallenge.cs`, `Helpers/ChallengeThrottle.cs`, `Helpers/ChallengeVerifier.cs` |
| Phone OTP sign-in (hashed code, 5 failed attempts, 5-minute expiry) | `Services/OtpSignInService.cs`, `Entities/OtpChallenge.cs`, `Helpers/OtpChallengeGuard.cs` |
| Password login, identical error for unknown identifier and wrong password, lockout after 5 failures for 15 minutes, login attempts recorded | `Helpers/PasswordSignInGuard.cs`, `Helpers/LoginAttemptRecorder.cs`, `Entities/UserAccount.cs` (`RecordFailedSignIn`) |
| ASP.NET Core Identity hasher, password policy (12 characters, variety, no identifier) | `Helpers/PasswordHashing.cs`, `Helpers/PasswordPolicy.cs`, `Options/IdentityPolicyOptions.cs` |
| 15-minute JWT (`sub`, `role`, `phone_number`, `sid`), hashed rotating refresh token, reuse revokes the session, session limit 5 | `Helpers/TokenDescriptorFactory.cs`, `Helpers/RefreshTokenRotator.cs`, `Helpers/SessionLimiter.cs` |
| Session re-checked on every request (sign-out, suspension, lockout apply immediately) | `Services/SessionValidator.cs`, `Api/Authorization/SessionTokenValidation.cs` |
| Logout, logout-all, password reset (revokes all sessions, notice through dispatcher), password change (revokes other sessions) | `Api/Endpoints/RecoveryEndpoints.cs`, `Helpers/CredentialWriter.cs`, `Helpers/PasswordChangedNotice.cs` |
| Recovery does not reveal accounts (decoy challenge) | `PasswordAuthenticationService.ForgotAsync`, `Helpers/RecoveryDecoy.cs` |
| My account, contacts (add, verify, make primary only when verified, remove keeps one verified login contact), own sessions (current marked, revoke) | `Api/Endpoints/MyAccountEndpoints.cs`, `Helpers/ContactManager.cs`, `packages/ui/src/components/account/*Tab.tsx`, `AccountCenter.tsx` |
| Account status state machine, reason required for restricting actions, sessions revoked on restrict, no self-change | `Domain/Rules/AccountStatusRules.cs`, `Helpers/AccountStatusChanger.cs`, `UserAccount.EnsureNotSelf` |
| Role and permission catalogue (`MODULE.RESOURCE.ACTION`), 7 seed roles with scopes, custom roles, role update keeps code, inactive roles can't be assigned, super admin role locked | `Domain/Catalogue/*`, `Services/RoleService.cs`, `Helpers/RolePermissionWriter.cs`, `Entities/AccessRole.cs` |
| Effective permissions (expired/inactive assignments ignored, deny wins), `/effective-permissions`, `/me/permissions` | `Helpers/EffectiveAccessResolver.cs`, `Helpers/EffectiveAccessCalculator.cs` |
| Permission policies for Identity admin endpoints | `Api/Authorization/PermissionPolicyProvider.cs`, `PermissionAuthorizationHandler.cs`, `Api/Endpoints/UserAdministrationEndpoints.cs`, `RoleEndpoints.cs`, `UserAccessEndpoints.cs` |
| Staff scope contract for other bricks | `Services/StaffScopeReader.cs` (`IStaffScopeReader`), `Api/Authorization/StaffMemberScope.cs` |
| Change history of `UserAccount` (status, role) through Admin history | `UserAccount : IChangeTracked` |
| Portals: sign-in (OTP + password), register, forgot password, account center; Metadata Portal users (search, paging, status tabs), user details (Overview, Roles, Access, Sessions, sign-in History), roles editor and permission matrix | `apps/*/src/app/sign-in.tsx`, `register.tsx`, `forgot-password.tsx`, `account.tsx`; `apps/metadata-portal/src/app/users.tsx`, `roles.tsx`, `permissions.tsx`, `components/users/*` |
| API client and session handling (memory access token, refresh once on 401, sign out on failed refresh) | `packages/api-client/src/apis/identityApi.ts`, `accountApi.ts`, `identityAdminApi.ts`, `request/sendWithRefresh.ts`, `session/refreshSession.ts` |

## 2. Gaps by priority

### P0 — security and correctness

| # | Gap | Evidence | Spec / test | Story |
|---|-----|----------|-------------|-------|
| P0-1 | **Permission checks ignore scope.** `PermissionAuthorizationHandler` calls `HasPermissionAsync(userId, code)`; a permission from a branch- or tenant-scoped role is honoured platform-wide. `BRANCH_ADMIN` and `TENANT_ADMIN` hold `IDENTITY.USER.VIEW`, `ROLE.ASSIGN`, `USER.SUSPEND`/`UNLOCK`, `SESSION.REVOKE_ANY`, so they can search, view, suspend, unlock and sign out **any** user in any tenant, including platform admins. Only Member/Profile/Preferences/Search services add `IStaffScopeReader` checks. | `EffectiveAccessResolver.HasPermissionAsync`, `UserAdministrationService` (no target-scope check), `RoleCatalogue.cs` | 10, 13 step 3/6, 21.8, ID-SEC-007/008, ID-T016 | ID-14, ID-15 |
| P0-2 | **Delegated administration not enforced.** `AssignmentGuard` only blocks self-grants and platform-scoped grants by non-platform admins. A branch admin can assign `TENANT_ADMIN` for any tenant, or a branch role in another tenant; tenant/branch IDs are not checked against the actor's scope nor validated through `ITenantDirectory` / `IBranchDirectory`; a branch access row is not checked to belong to its tenant. | `Helpers/AssignmentGuard.cs`, `Helpers/AccessChanges.cs`, `Values/AccessScope.cs`, `Entities/UserTenantAccess.cs` | 11, 18, 21.7, ID-T015 | ID-13 |
| P0-3 | **Legacy `role` claim outlives the assignment.** `UserAccount.Role` (the JWT `role` claim, used by 24 `Staff`/`PlatformAdmin`/`Supervisor` endpoints and by `RequirePlatformAdmin` in the portal) is recomputed only on explicit revoke (`PrimaryRoleSynchronizer`), not when an assignment expires or a role is deactivated. `TENANT_ADMIN` maps to `BranchAdmin`, which passes `Supervisor` (cross-tenant history revert). | `Helpers/RoleGranter.cs`, `Helpers/PrimaryRoleSynchronizer.cs`, `Catalogue/LegacyRoleMapping.cs`, `TokenDescriptorFactory.cs` | 11 ("expired assignments cannot authorize"), 25 ("no decisions on stored roles"), ID-T018 | ID-14 |
| P0-4 | **No rate limiting.** No ASP.NET rate limiter in the host. `POST /otp/request` has no throttle at all (any number of SMS per phone or IP) and creates accounts on verify; `/login`, `/password/forgot`, `/register` and `/register/resend` rely only on per-account lockout and the per-user challenge count. | `Services/OtpSignInService.RequestAsync`, `src/Host/Matrimony.Api/Composition/` (no `AddRateLimiter`) | 14, 22 ID-SEC-005, 23.1 "rate-limited" | ID-07, BL-09-02 |
| P0-5 | **Unauthenticated or over-broad reads.** `GET /api/identity/statistics` has no authorization; `GET /api/identity` (all users with phone numbers) only needs the role-based `Staff` policy; MCP `identity_list` returns every phone number (MCP host has no authentication). | `UserAdministrationEndpoints.cs`, `Mcp/Tools/IdentityTools.cs` | 20.5, ID-SEC-007 | ID-14 |
| P0-6 | **No domain events / outbox.** None of `UserRegistered`, `UserActivated`, `UserSuspended`, `UserDeactivated`, `UserContactVerified`, `UserPasswordChanged`, `UserRoleAssigned`, `UserRoleRevoked`, `UserTenantAccessGranted`/`Revoked`, `UserSessionRevoked` are published; no `IdentityOutboxMessages`. Suspension is not propagated to Chat/Member other than through session checks. | no outbox in `Matrimony.Identity.*` | 28, ID-REG-009 | ID-21, BL-04-05 |
| P0-7 | **Security audit incomplete.** Role, override, tenant-access and role-permission changes keep `AssignedBy`/`GrantedBy` only; revocation records no actor, reason or time; no logout events; contact-change history missing; no audit view. Login attempts lack `CorrelationId`. | `Entities/UserRoleAssignment.Revoke`, `UserPermissionOverride`, `LoginAttempt.cs` | 5.3, 11, 14, 21.3, 21.7, 21.9, ID-SEC-009 | ID-21 |
| P0-8 | **Concurrency failures surface as 500.** Concurrent duplicate registration hits the unique contact index; concurrent refresh of one token hits the rowversion. Both throw unhandled `DbUpdateException`/`DbUpdateConcurrencyException` (no handling in `IdentityUnitOfWork`, unlike Member/Profile). Double rotation is prevented, but the second caller gets 500 instead of `identity.session_expired` and reuse detection is skipped. | `Repositories/IdentityUnitOfWork.cs`, `Helpers/RefreshTokenRotator.cs` | 21.1 ID-REG-010, 21.4 | ID-04, ID-08 |
| P0-9 | **Committed test suite thin.** 12 unit tests (`AccessControlTests`, `AccountStatusTests`, `SessionTokenTests`); no endpoint/integration, authorization, tenant-scope, brute-force or concurrency tests. Earlier "40 scenario checks" were never committed. | `tests/Matrimony.Identity.Tests/*.cs` | 29, 30 | ID-22 |
| P0-10 | Production secrets and transport: HS256 key in `appsettings.Development.json`, no asymmetric/rotated keys; OTP code is written by the logging notification channel and returned when `ExposeCodeInResponse` is on (both must be off in production; no startup guard). | `Options/JwtOptionsExtensions.cs`, `Integrations` `SmsOtpDelivery` → `LoggingNotificationChannel` | ID-SEC-003/004/006 | BL-09-03 |

### P1 — required features

| # | Gap | Evidence | Spec | Story |
|---|-----|----------|------|-------|
| P1-1 | MFA: no `MfaMethod` entity, `IsMfaEnabled`, enrolment, challenge step at login (`requiresMfa`), recovery codes, mandatory for admins | none | 16, 21.2 ID-LOG-008, ID-SEC-010, 24.1 Mfa | ID-19 |
| P1-2 | Tenant context per request: no requested-tenant resolution, `UserTenantAccess` not checked on requests, no default-context switch, revoking access doesn't refresh sessions | `PlatformTenantContext` placeholder; `StaffScopeReader` only used by some bricks | 18, 21.8, ID-T016 | ID-15 (JP7-06) |
| P1-3 | Admin user create/edit: `POST /users` only registers a walk-in by phone with `MEMBER.RECORD.REGISTER` (not `IDENTITY.USER.CREATE`, no initial staff role by channel); no `PATCH /users/{id}`; no Create/Edit user screen | `UserAdministrationEndpoints.cs` | 21.1 ID-REG-008, 23.2, 24.4 | ID-16 |
| P1-4 | Missing endpoints: `GET /roles/{id}`, `GET /users/{id}/roles`, `GET /users/{id}/sessions` (only inside user details), `PATCH /users/me/contacts/{id}` (login-enabled flag) | endpoint files | 23.2, 23.3 | ID-16, ID-17 |
| P1-5 | Remaining role-based policies across bricks (24 `Staff`/`PlatformAdmin`/`Supervisor` usages) still to be moved to permission policies with resource checks | `grep AuthorizationPolicies.Staff` | 10, 21.8 | ID-14 |
| P1-6 | Permission-aware menus, buttons and route guards: portals guard on `session.user.role` (`RequirePlatformAdmin`, `RequireStaff`); navigation shows every item; `/me/permissions` not used for UI | `apps/metadata-portal/src/components/RequirePlatformAdmin.tsx`, `constants/navigationItems.ts` | 25 | ID-14, ID-16 |
| P1-7 | User list: no MFA/verification/tenant/branch filters, sorting or export; details lack Contacts tab, Audit history tab, confirmation step for sensitive actions; overrides added at platform scope without expiry; role expiry not settable in UI | `users.tsx`, `UserSearchRequest.cs`, `components/users/*` | 24.4 | ID-16 |
| P1-8 | Identity configuration screen (registration, login, password, verification, MFA, session settings); settings live in `appsettings` (`Identity:Policy`, `Identity:Otp`, `Jwt`) | none | 24.7 | ID-16 |
| P1-9 | Suspicious-pattern detection across IPs/accounts and observable auth metrics | none | 14, ID-SEC-012/014 | ID-21 |
| P1-10 | Contact change notice to the previous contact; contact security history | `ContactManager.cs` | 5.3, 21.6 | ID-02 |
| P1-11 | Unverified-registration squatting: a `Registered` account holds the contact indefinitely, so anyone can block a victim's email/phone; no expiry or takeover by verified owner. A `Registered` user signing in with a password gets the generic error rather than "verify first" | `AccountRegistrar.EnsureAvailableAsync`, `PasswordSignInGuard` | 5.3, 21.1 | ID-04 |
| P1-12 | Account deletion workflow behind `PendingDeletion` (transition exists, no endpoint or retention process) | `AccountStatusRules.cs` | 4.2, 21.9 | BL-11-02 |
| P1-13 | Role/permission rules: role permissions not limited by role scope; permissions can't be activated/deactivated; no audit view of role edits ("who changed the role and when"); no high-privilege warning | `RolePermissionWriter.cs`, `roles.tsx` | 9, 10, 20.4, 24.5 | ID-17 |
| P1-14 | Status history shown only through Admin history, not on the Users screen; transitions record reason and actor (audit columns) but not previous state per transition in Identity | `UserAccount.Apply` | 21.9 | ID-16 |

### P2 — later or nice to have

| # | Gap | Spec | Story |
|---|-----|------|-------|
| P2-1 | External login providers (`ExternalLogin` entity, Google/Apple, linking with proof of ownership) | 17 | ID-20 |
| P2-2 | Property-level `FieldConfiguration` contract and admin presentation settings for Identity forms (Member has its own `MemberFieldConfiguration`) | 20, 24.6 | new story |
| P2-3 | Username login; "remember device"; country-code selector (phones assume +91; `CountryCode` column unused) | 4.1, 24.2 | ID-02, ID-18 |
| P2-4 | Password history, breached-password screening, `MustChangePassword` flow (column exists, never set) | 6 | ID-03 |
| P2-5 | Timing difference: unknown identifiers skip the hash verification | 14 | ID-07 |
| P2-6 | Device name taken from the first user-agent token; no browser/OS parsing | 7, 24.3 | ID-09 |
| P2-7 | `UserRoles` has no unique `(UserId, RoleId, ScopeType, TenantId, BranchId)` index; the same role can be assigned twice in one scope | 19 | ID-13 |
| P2-8 | `phone_number` claim puts PII in every access token | 21.2 ID-LOG-011 | ID-08 |

## 3. Entities (spec sections 4–18)

| # | Entity | Status | Table | What is missing |
|---|--------|--------|-------|-----------------|
| 1 | User | Partial | `identity.UserAccounts` | `IsMfaEnabled`, `Username`; deletion workflow; legacy `Role` column drives the role claim (P0-3) |
| 2 | UserContact | Done | `identity.UserContacts` | Contact history, previous-contact notice, country code |
| 3 | UserCredential | Done | `identity.UserCredentials` | Password history, `MustChangePassword` flow |
| 4 | UserSession | Done | `identity.UserSessions` | Browser/OS parsing |
| 5 | RefreshToken | Partial | `identity.RefreshTokens` | Concurrent rotation returns 500 (P0-8) |
| 6 | Role | Done | `identity.Roles` | Scope limit on granted permissions |
| 7 | Permission | Partial | `identity.Permissions` | No activate/deactivate; seeded only |
| 8 | UserRole | Partial | `identity.UserRoles` | Scope authority and tenant/branch validation (P0-2); unique scope index; revoke audit |
| 9 | RolePermission | Done | `identity.RolePermissions` | — |
| 10 | UserPermission | Partial | `identity.UserPermissions` | ALLOW overrides apply outside their scope (P0-1) |
| 11 | LoginAttempt | Partial | `identity.LoginAttempts` | `CorrelationId`; pattern detection |
| 12 | VerificationChallenge | Done | `identity.VerificationChallenges` (plus `OtpChallenges` for sign-in OTP) | — |
| 13 | MfaMethod | Missing | — | ID-19 |
| 14 | ExternalLogin | Missing | — | ID-20 |
| 15 | UserTenantAccess | Partial | `identity.UserTenantAccess` | Not checked on requests; branch-belongs-to-tenant check; `Pending`/`Suspended` never used |

## 4. Workflows (spec section 21)

| Workflow | Status | Missing |
|----------|--------|---------|
| 21.1 Registration | Partial | ID-REG-008 channel roles, ID-REG-009 events, ID-REG-010 concurrent duplicates (500), squatting (P1-11) |
| 21.2 Login | Partial | ID-LOG-007 rate limits, ID-LOG-008 MFA |
| 21.3 Logout | Partial | Logout events not recorded |
| 21.4 Refresh | Partial | Concurrent rotation error path |
| 21.5 Password reset | Done | Notice goes through the logging channel until a provider is plugged in |
| 21.6 Contact update | Partial | Previous-contact notice, history |
| 21.7 Role and permission management | Partial | Delegation limits (P0-2), expiry in UI, audit history |
| 21.8 Authorization evaluation | Partial | Tenant context, scoped permission checks (P0-1), role-claim drift (P0-3) |
| 21.9 Account status lifecycle | Partial | Deletion workflow; target-scope check on who may change whom |

## 5. Security requirements (spec section 22)

| ID | Status | Note |
|----|--------|------|
| ID-SEC-001 | Done | ASP.NET Core Identity hasher |
| ID-SEC-002 | Done | SHA-256 refresh hashes |
| ID-SEC-003 | Partial | HS256 development key (P0-10) |
| ID-SEC-004 | Partial | `UseHttpsRedirection`; development is HTTP |
| ID-SEC-005 | Missing | No rate limiter; OTP request unthrottled (P0-4) |
| ID-SEC-006 | Partial | OTP logged by development channel (P0-10) |
| ID-SEC-007 | Partial | Permission policies exist but are unscoped; anonymous statistics (P0-1, P0-5) |
| ID-SEC-008 | Missing | P0-1, P0-2, P1-2 |
| ID-SEC-009 | Partial | P0-7 |
| ID-SEC-010 | Missing | P1-1 |
| ID-SEC-011 | Done | Account › Sessions |
| ID-SEC-012 | Missing | P1-9 |
| ID-SEC-013 | Done | Generic credential errors, recovery decoy |
| ID-SEC-014 | Missing | P1-9 |

## 6. APIs (spec section 23)

| Spec endpoint | Built as | Status |
|---------------|----------|--------|
| POST `/register`, `/verify-email`, `/verify-phone`, `/resend-verification` | `/api/identity/register`, `/register/verify` (both types), `/register/resend` | Done (no rate limit) |
| POST `/login`, `/refresh`, `/logout`, `/logout-all` | same | Done (no rate limit) |
| POST `/forgot-password`, `/reset-password`, `/change-password` | `/password/forgot`, `/reset`, `/change` | Done |
| POST `/change-contact`, `/verify-new-contact` | `/me/contacts`, `/me/contacts/verify` | Done |
| GET/PATCH `/users/me` | `/me` | Done |
| `/users/me/contacts` list, add, deactivate | `/me/contacts`, `PUT …/{id}/primary`, `DELETE …/{id}` | Done |
| PATCH `/users/me/contacts/{id}` | — | Missing |
| `/users/me/sessions` list, revoke | `/me/sessions` | Done |
| GET `/users`, `/users/{id}` | same, `IDENTITY.USER.VIEW` | Partial (unscoped) |
| POST `/users` | walk-in phone registration, `MEMBER.RECORD.REGISTER` | Partial |
| PATCH `/users/{id}` | — | Missing |
| POST `/users/{id}/suspend`, `/reactivate`, `/unlock` (+ `/deactivate`) | same | Partial (unscoped) |
| GET `/users/{id}/sessions` | inside user details | Partial |
| DELETE `/users/{id}/sessions/{sessionId}` (+ all) | same | Partial (unscoped) |
| `/roles` list, create; GET `/roles/{id}`; PATCH `/roles/{id}` | GET, POST, PUT; no GET by id | Partial |
| POST/DELETE `/roles/{id}/permissions` | PUT replace | Done |
| GET `/permissions` | same | Done |
| `/users/{id}/roles` list, assign, revoke | list inside details; POST, DELETE | Partial |
| GET `/users/{id}/effective-permissions` | same | Done |
| Extra (not in spec) | `/otp/request`, `/otp/verify`, `/dependents`, `/me/permissions`, `/users/{id}/permissions`, `/tenant-access`, `/statistics` (anonymous), `GET /api/identity` (`Staff`) | — |
| Unit + integration tests per API, OpenAPI | Swagger yes; integration tests none | Partial |

Note: CLAUDE.md mentions `PUT /api/identity/users/{id}/role|status`; those endpoints no longer exist (replaced by the role-assignment and action endpoints above).

## 7. Frontend (spec sections 24–25)

| Area | Status | Missing |
|------|--------|---------|
| Registration (`RegisterPanel`) | Done | Country code |
| Login (`SignInPanel`, OTP + password) | Partial | Remember device, external login |
| Verification | Done | Change destination |
| Password recovery (`ForgotPasswordPanel`) | Done | — |
| MFA screens | Missing | P1-1 |
| My account, Contacts, Security, Sessions (`AccountCenter`) | Done | MFA settings, confirmation before logout-all |
| User list | Partial | P1-7 |
| User details (Overview, Roles, Access, Sessions, sign-in History) | Partial | Contacts tab, audit history, confirmations, edit |
| Create / edit user | Missing | P1-3 |
| Role list, editor, permission matrix | Done | System-role column, high-privilege warning, change history |
| Field configuration (24.6) | Missing | P2-2 |
| Identity configuration (24.7) | Missing | P1-8 |
| Protected routes | Partial | Role-based, not permission-based (P1-6) |
| Permission-aware menus and buttons | Missing | P1-6 |
| Session expiry / refresh / logout on invalid refresh; no tokens in local storage | Done | — |

## 8. Acceptance criteria (spec section 29)

| Criterion | Status |
|-----------|--------|
| Register, duplicates rejected, verification | Done (concurrent duplicate → 500) |
| Login, safe rejection, lockout, reset, change | Done |
| MFA | Missing |
| Logout, logout-all, rotation, reuse detection | Done |
| User details, permitted updates, contacts, primary change | Done |
| System-managed properties not editable; status rules | Done |
| Create roles, assign permissions, assign roles | Done |
| Tenant and branch scope enforced | Missing |
| Expired role assignments stop granting access | Partial (permissions yes; legacy role claim no, P0-3) |
| User overrides, effective permissions | Partial (override scope ignored) |
| Unauthorized access rejected by backend | Partial |
| All auth, account, user management, role screens | Partial |
| Field configurations respected | Missing |
| Validation, states, responsive | Done |
| No plain-text passwords/tokens stored | Done |
| No sensitive values in logs | Partial (development OTP logging) |
| Rate limiting | Missing |
| Audit events | Missing/partial |
| Tenant/branch authorization tested; concurrency tested | Missing |
| Unit and integration tests pass; API docs | Partial |

## 9. Test scenarios (spec section 30)

Only unit tests are committed (12 in `tests/Matrimony.Identity.Tests`). "Unit" means a domain rule is covered; "None" means no committed test.

| Test | Status | Test | Status |
|------|--------|------|--------|
| ID-T001 Register new email | None | ID-T011 Reuse old refresh token | Unit (`SessionTokenTests`) |
| ID-T002 Register existing email | None | ID-T012 Logout | Unit (session revoked) |
| ID-T003 Verify valid OTP | Unit (activation on verify) | ID-T013 Logout all | None |
| ID-T004 Verify expired OTP | None | ID-T014 Assign role | None |
| ID-T005 Reuse verified OTP | None | ID-T015 Unauthorized platform role | None (and tenant case fails, P0-2) |
| ID-T006 Valid login | None | ID-T016 Another tenant's resource | Missing feature |
| ID-T007 Wrong password | None | ID-T017 Revoke role | None |
| ID-T008 Suspended account | Unit | ID-T018 Expired role assignment | Unit (permissions only) |
| ID-T009 Lockout threshold | Unit | ID-T019 Disabled account login | Unit (state machine) |
| ID-T010 Refresh valid token | None | ID-T020 PasswordHash not exposed | None (DTOs have no hash, by inspection) |

## 10. Jira stories (spec section 31) — verified status

| Story | Backlog says | Verified |
|-------|--------------|----------|
| ID-01 User | Done | Partial (no `IsMfaEnabled`, username, deletion) |
| ID-02 UserContact | Done | Done (history/notice open) |
| ID-03 Credential | Done | Done |
| ID-04 Registration | Done | Partial (P0-8, P1-11) |
| ID-05/06 Email/phone verification | Done | Done |
| ID-07 Login and lockout | Done | Partial (rate limiting P0-4) |
| ID-08 Tokens | Done | Partial (P0-3, P0-8, P0-10) |
| ID-09 Logout and sessions | Done | Done |
| ID-10 Password reset/change | Done | Done |
| ID-11/12 Roles, permissions, mapping | Done | Done |
| ID-13 Scoped user-role assignment | In Progress | Partial (P0-2) |
| ID-14 Authorization policies | In Progress | Partial (P0-1, P0-3, P0-5, P1-5, P1-6) |
| ID-15 Tenant/branch access | In Progress | Partial (stored, not enforced) |
| ID-16 User admin frontend | In Progress | Partial (P1-3, P1-7, P1-8) |
| ID-17 Role/permission frontend | Done | Mostly done (P1-13) |
| ID-18 Security settings frontend | Done | Done except MFA |
| ID-19 MFA | To Do | Missing |
| ID-20 External login | To Do | Missing |
| ID-21 Audit and monitoring | In Progress | Mostly missing (P0-6, P0-7, P1-9) |
| ID-22 Test suite | In Progress | Partial (P0-9) |

## 11. Definition of Done (spec section 32)

| # | Item | Status |
|---|------|--------|
| 1 | 15 entities implemented or deferred | 13 built; MFA and external login deferred |
| 2 | Constraints and EF configurations | Mostly (missing user-role scope index) |
| 3 | Workflows | Done except MFA, rate limiting, concurrency errors |
| 4 | Tenant and branch access enforced | Missing |
| 5 | Roles and permissions manageable | Done |
| 6 | Property-level configurations | Partial (backend yes, `FieldConfiguration` no) |
| 7 | API contracts documented | Done (Swagger) |
| 8 | Security and audit | Partial |
| 9 | Frontend screens | Partial |
| 10 | Unit, integration, authorization, security tests | Partial (unit only) |
| 11 | Integrates with Member without member fields | Done |

## Corrections to the previous version

- ID-SEC-005 was "Partial"; the OTP request endpoint has no throttle at all, so it is Missing.
- ID-SEC-007 was "Partial" with "permission policies on Identity administration"; those policies are not scope-aware, so tenant and branch admins can act on every user (P0-1, P0-2).
- "Expired role assignments stop granting access" was Done; true for permissions, not for the legacy `role` claim (P0-3).
- Refresh rotation was "not atomic"; rowversion already prevents a double rotation, but the loser gets a 500 (P0-8).
- The unit test count is 12, not 13, and the "40 scenario checks" are not in the repository.
- `GET /api/identity/statistics` is anonymous (not listed before).

## Cycle 1 (2026-12-12)

Stories from lifecycle step 3, cycle 1 ([cycle-1.md](../process/cycles/cycle-1.md)); details in `jira/plan/backlog/05-identity.json`.

| Gap | Status | Story |
|-----|--------|-------|
| Defect: `POST /api/identity/users` (`UserAdministrationController.RegisterAsync` → `UserAccountService.RegisterAsync`) accepts `RoleCode`, `TenantId` and `BranchId` and ignores them, so a walk-in is always a Member while the caller may think otherwise. Decision: reject non-member roles (`identity.walk_in_role_not_allowed`) and placement (`identity.walk_in_placement_not_allowed`). | Missing (defect) | ID-24 |
| `LastSignInOn` changes only on a fresh sign-in, not on refresh; no `LastActiveOn` and no `IMemberActivityReader`. Migration `AddUserLastActiveOn`. | Missing | ID-23 |
| No contract for display names (`IUserDisplayNameReader`), needed by the privacy centre block list. | Missing | ID-25 |
| `AssignmentGuard` checks self-grant and platform scope, but not that a tenant or branch admin assigns roles only inside their own tenant or branch (related to P0-1/P0-2). Found while analysing CY1-7. | Missing (follow-up, not cycle 1) | — |
