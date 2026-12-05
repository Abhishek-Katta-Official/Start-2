# 10. TENANT

Source: "Start Project System Requirements Baseline — Modules 09 to 20", version 1.0, 05 December 2026. Read [00-platform-baseline.md](00-platform-baseline.md) first for the common rules and the project adaptations.

```text
10.1 PURPOSE

Tenant represents an independent organization using the platform:
marriage bureau, franchise, agency or enterprise customer. It is the
top-level organizational boundary for tenant-owned data, staff, branding
and permitted configuration.

Tenant is not Branch, Member, Identity, Subscription or Admin. Tenant
owns organization lifecycle and tenant associations; Subscription owns
commercial plan/entitlements.

10.2 TENANCY MODEL

Recommended MVP: shared application and shared PostgreSQL database with
explicit TenantId on tenant-owned data. Every query, cache key,
object-storage access, background job and export must be tenant-scoped.
Separate database/schema can be considered later for enterprise
isolation.

TenantId from a browser request is never trusted. Resolve tenant context
from authenticated claims, verified host/domain, authorized tenant
selection and server-side membership/assignment.

10.3 ENTITIES

Tenant: Id, TenantCode immutable unique, LegalName, DisplayName,
TenantType (BUREAU, FRANCHISE, AGENCY, ENTERPRISE, INTERNAL), Status
(PROVISIONING, ACTIVE, SUSPENDED, CLOSURE_PENDING, CLOSED), CountryCode,
DefaultCurrency, DefaultTimeZone, DefaultCulture, PrimaryContact,
RegistrationReference, CreatedAtUtc, ActivatedAtUtc, SuspendedAtUtc,
ClosedAtUtc, RowVersion.

TenantUser: Id, TenantId, UserId, Status (INVITED, ACTIVE, SUSPENDED,
REMOVED), RoleAssignmentReference, JoinedAtUtc, LastAccessAtUtc. Unique
active tenant/user relationship.

TenantDomain: Id, TenantId, DomainName, DomainType (CUSTOM, SUBDOMAIN),
VerificationStatus, VerificationMethod, VerifiedAtUtc, IsPrimary. Domain
routing cannot activate before ownership verification.

TenantInvitation: Id, TenantId, Email, RoleTemplateId, TokenHash, Status
(PENDING, ACCEPTED, EXPIRED, REVOKED), ExpiresAtUtc, InvitedByUserId,
AcceptedByUserId. Store token hash, never raw token.

TenantBranding: TenantId, DisplayName, LogoObjectKey, FaviconObjectKey,
approved color tokens, Tagline, public contact details, ThemeVersion.
Validate and scan assets.

TenantConfiguration: Id, TenantId, ConfigurationKey, TypedValueJson,
Version, EffectiveFromUtc, EffectiveToUtc, UpdatedByUserId. Schema
allowlist only.

TenantProvisioningJob: Id, TenantId, JobType, Status, CurrentStep,
RetryCount, LastErrorCode, IdempotencyKey, StartedAtUtc, CompletedAtUtc.

TenantStatusHistory and TenantAudit: Append-only lifecycle and
administrative records with actor, reason, before/after safe diff and
correlation.

10.4 LIFECYCLE AND PROVISIONING

Lifecycle: PROVISIONING -> ACTIVE -> SUSPENDED -> ACTIVE PROVISIONING ->
FAILED/RETRYABLE ACTIVE -> CLOSURE_PENDING -> CLOSED

Provisioning: 1. Validate tenant details and unique code. 2. Create
PROVISIONING tenant. 3. Invite/link tenant owner. 4. Establish initial
tenant roles. 5. Apply platform configuration template. 6. Create
default Branch through Branch contract. 7. Establish
subscription/customer relationship through Subscription. 8. Verify
domain/branding if configured. 9. Run readiness checks. 10. Activate and
publish TenantActivated.

Provisioning must be resumable/idempotent. It must not duplicate default
branch, invitation, roles or subscription association.

Suspension blocks configured tenant operations but does not delete data.
Reactivation requires authorization and policy/billing checks. Closure
requires approved export, retention, deletion and legal hold workflow.

10.5 ISOLATION AND CONFIGURATION

-   All tenant-owned reads/writes enforce TenantId.
-   EF global query filters are defense-in-depth, not sole control.
-   Background jobs carry validated tenant context.
-   Cache keys and object storage are tenant-scoped.
-   Cross-tenant access is denied by default.
-   Platform support access is JIT, scoped, time-limited, justified and
    audited.
-   Automated security tests must attempt cross-tenant ID substitution.

Configuration hierarchy: Platform -> Tenant -> Branch. Tenant can
override only allowlisted operational/product settings. It cannot weaken
privacy, safety, verification or security minimums. Published versions
are immutable, validated, previewable and auditable.

10.6 APIS

Base: /api/v1/tenants POST / (platform only) GET / (platform only) GET
/{id} PUT /{id} POST /{id}/activate POST /{id}/suspend POST
/{id}/reactivate POST /{id}/close GET /{id}/users POST /{id}/invitations
POST /{id}/invitations/{invitationId}/resend POST
/{id}/invitations/{invitationId}/revoke GET /{id}/domains POST
/{id}/domains POST /{id}/domains/{domainId}/verify GET
/{id}/configuration PUT /{id}/configuration/{key} POST
/{id}/configuration/publish GET /{id}/provisioning GET /{id}/audit

Tenant self-service resolves tenant from authorized context. Arbitrary
tenant IDs are not accepted as authority.

10.7 FRONTEND AND PERMISSIONS

Screens: tenant overview/status, legal details, users/invitations,
roles, branches, domain verification, branding, effective configuration,
subscription summary, audit, closure/export status.

Permissions: TENANT.CREATE, TENANT.VIEW.PLATFORM, TENANT.VIEW.OWN,
TENANT.UPDATE, TENANT.ACTIVATE, TENANT.SUSPEND, TENANT.REACTIVATE,
TENANT.CLOSE, TENANT.USER.VIEW, TENANT.USER.INVITE, TENANT.USER.MANAGE,
TENANT.DOMAIN.MANAGE, TENANT.BRANDING.MANAGE, TENANT.CONFIG.VIEW,
TENANT.CONFIG.MANAGE, TENANT.CONFIG.PUBLISH, TENANT.AUDIT.VIEW,
TENANT.SUPPORT.ACCESS.

10.8 ACCEPTANCE AND JIRA

TEN-001 tenant code unique/immutable. TEN-002 only platform authority
creates tenant. TEN-003 provisioning retry creates no duplicates.
TEN-004 activation requires readiness checks. TEN-005 owner token stored
hashed. TEN-006 unverified domain cannot route. TEN-007 TenantId
substitution cannot cross tenant. TEN-008 cache/background job/object
storage are tenant-scoped. TEN-009 suspension does not delete data.
TEN-010 reactivation is authorized. TEN-011 unsafe configuration key
rejected. TEN-012 tenant cannot weaken platform guardrails. TEN-013
published configuration versioned. TEN-014 closure follows
retention/export policy. TEN-015 support access is scoped and audited.

Stories: TEN-01 model/schema; TEN-02 provisioning; TEN-03 owner
invitation; TEN-04 lifecycle; TEN-05 isolation middleware/data access;
TEN-06 tenant users/roles; TEN-07 domain verification; TEN-08 branding;
TEN-09 config inheritance/versioning; TEN-10 admin UI; TEN-11 Branch
integration; TEN-12 Subscription integration; TEN-13 audit/support
access; TEN-14 closure; TEN-15 cross-tenant tests.
```
