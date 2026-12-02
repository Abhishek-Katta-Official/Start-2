# Identity brick

> Confluence page 14385348, version 1, pulled 2026-12-02T04:21:43.245Z

# **Brick 01 - Identity**

Requirement specification 01.01

Foundation module

**Folder:** 01.Identity

**Module name:** Identity & Access Management (IAM)

**Purpose:** Manage user accounts, authentication, credentials, account security, roles, permissions, sessions, and access to the platform.

This is the first brick because every other module depends on knowing:

-
Who is accessing the application?

-
Is the user authenticated?

-
Is the account active and permitted to access the system?

-
What operations can the user perform?

-
Which tenant or branch context can the user access?

## **1. Scope and boundaries**

### **1.1 In scope**

-
User account registration.

-
Email and mobile number identification.

-
Email and mobile verification.

-
Password creation and management.

-
Login and logout.

-
Access token and refresh token management.

-
Password reset and account recovery.

-
Multi-factor authentication (MFA).

-
External authentication providers, if enabled.

-
User account status and lifecycle.

-
Role management.

-
Permission management.

-
Role-to-permission mapping.

-
User-to-role assignment.

-
User-specific permission overrides.

-
Login attempt tracking.

-
Session and device management.

-
Tenant-scoped access control.

-
Security audit events.

### **1.2 Out of scope**

These belong to other bricks:

| Requirement  | Brick  |
| Member personal information  | 02.Member  |
| Marriage profile information  | 03.Profile  |
| Partner preferences  | 04.Preferences  |
| Tenant creation and configuration  | 10.Tenant  |
| Branch creation and management  | 11.Branch  |
| Matchmaker business assignments  | 12.Matchmaker  |
| Subscription entitlement management  | 14.Subscription  |
| Profile verification  | 16.Verification  |
| Profile visibility and contact privacy  | 17.PrivacySafety  |
**Important architectural rule:** A User is an application account. A Member is a matchmaking business identity. Do not combine them into one entity.

For example, a matchmaker, branch administrator, member, and platform administrator can all have user accounts without all of them being matchmaking members.

# **2. User types and access model**

The Identity module must support different types of application users without hard-coding user types into the database.

| User category  | Example  |
| Member  | Person looking for a life partner  |
| Parent / family user  | Parent managing a member's account, if enabled  |
| Matchmaker  | Staff member managing matchmaking activities  |
| Branch staff  | Branch-level employee  |
| Branch administrator  | Manages a branch  |
| Tenant administrator  | Manages a bureau or franchise  |
| Platform administrator  | Manages the complete platform  |
| Support operator  | Handles approved customer support operations  |
These are business personas. They should be represented through roles, permissions, and relationships-not through a rigid UserType enum that needs code changes whenever a new persona is introduced.

## **2.1 Access hierarchy**

```
Platform
   │
   ├── Platform Administrator
   │
   ├── Tenant A
   │     ├── Tenant Administrator
   │     ├── Branch A1
   │     │     ├── Branch Administrator
   │     │     ├── Matchmaker
   │     │     └── Staff
   │     └── Branch A2
   │
   ├── Tenant B
   │     └── Branch B1
   │
   └── Direct B2C Members
```

Identity authenticates the user and evaluates their access assignments.

Tenant and Branch modules own the actual tenant and branch records. Identity stores or references the user's access assignments to those scopes.

# **3. Entity and relationship design**

## **3.1 Entity relationship diagram**

#chatgpt-mermaid-_r_17k_{font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";font-size:16px;fill:rgb(237, 237, 237);}@keyframes edge-animation-frame{from{stroke-dashoffset:0;}}@keyframes dash{to{stroke-dashoffset:0;}}#chatgpt-mermaid-_r_17k_ .edge-animation-slow{stroke-dasharray:9,5!important;stroke-dashoffset:900;animation:dash 50s linear infinite;stroke-linecap:round;}#chatgpt-mermaid-_r_17k_ .edge-animation-fast{stroke-dasharray:9,5!important;stroke-dashoffset:900;animation:dash 20s linear infinite;stroke-linecap:round;}#chatgpt-mermaid-_r_17k_ .error-icon{fill:rgb(48, 48, 48);}#chatgpt-mermaid-_r_17k_ .error-text{fill:rgb(237, 237, 237);stroke:rgb(237, 237, 237);}#chatgpt-mermaid-_r_17k_ .edge-thickness-normal{stroke-width:1px;}#chatgpt-mermaid-_r_17k_ .edge-thickness-thick{stroke-width:3.5px;}#chatgpt-mermaid-_r_17k_ .edge-pattern-solid{stroke-dasharray:0;}#chatgpt-mermaid-_r_17k_ .edge-thickness-invisible{stroke-width:0;fill:none;}#chatgpt-mermaid-_r_17k_ .edge-pattern-dashed{stroke-dasharray:3;}#chatgpt-mermaid-_r_17k_ .edge-pattern-dotted{stroke-dasharray:2;}#chatgpt-mermaid-_r_17k_ .marker{fill:rgb(175, 175, 175);stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_17k_ .marker.cross{stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_17k_ svg{font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";font-size:16px;}#chatgpt-mermaid-_r_17k_ p{margin:0;}#chatgpt-mermaid-_r_17k_ .entityBox{fill:rgb(9, 23, 44);stroke:rgb(31, 78, 148);}#chatgpt-mermaid-_r_17k_ .relationshipLabelBox{fill:rgb(48, 48, 48);opacity:0.7;background-color:rgb(48, 48, 48);}#chatgpt-mermaid-_r_17k_ .relationshipLabelBox rect{opacity:0.5;}#chatgpt-mermaid-_r_17k_ .labelBkg{background-color:rgba(48, 48, 48, 0.5);}#chatgpt-mermaid-_r_17k_ .edgeLabel{background-color:rgb(0, 0, 0);}#chatgpt-mermaid-_r_17k_ .edgeLabel .label rect{fill:rgb(0, 0, 0);}#chatgpt-mermaid-_r_17k_ .edgeLabel .label text{fill:rgb(237, 237, 237);}#chatgpt-mermaid-_r_17k_ .edgeLabel .label{fill:rgb(31, 78, 148);font-size:14px;}#chatgpt-mermaid-_r_17k_ .label{font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";color:rgb(237, 237, 237);}#chatgpt-mermaid-_r_17k_ .edge-pattern-dashed{stroke-dasharray:8,8;}#chatgpt-mermaid-_r_17k_ .node rect,#chatgpt-mermaid-_r_17k_ .node circle,#chatgpt-mermaid-_r_17k_ .node ellipse,#chatgpt-mermaid-_r_17k_ .node polygon{fill:rgb(9, 23, 44);stroke:rgb(31, 78, 148);stroke-width:1px;}#chatgpt-mermaid-_r_17k_ .relationshipLine{stroke:rgb(175, 175, 175);stroke-width:1px;fill:none;}#chatgpt-mermaid-_r_17k_ .marker{fill:none!important;stroke:rgb(175, 175, 175)!important;stroke-width:1;}#chatgpt-mermaid-_r_17k_ [data-look=neo].labelBkg{background-color:rgba(48, 48, 48, 0.5);}#chatgpt-mermaid-_r_17k_ .node .neo-node{stroke:rgb(31, 78, 148);}#chatgpt-mermaid-_r_17k_ [data-look="neo"].node rect,#chatgpt-mermaid-_r_17k_ [data-look="neo"].cluster rect,#chatgpt-mermaid-_r_17k_ [data-look="neo"].node polygon{stroke:url(#chatgpt-mermaid-_r_17k_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_17k_ [data-look="neo"].swimlane.cluster rect{filter:none;}#chatgpt-mermaid-_r_17k_ [data-look="neo"].node path{stroke:url(#chatgpt-mermaid-_r_17k_-gradient);stroke-width:1px;}#chatgpt-mermaid-_r_17k_ [data-look="neo"].node .outer-path{filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_17k_ [data-look="neo"].node .neo-line path{stroke:rgb(31, 78, 148);filter:none;}#chatgpt-mermaid-_r_17k_ [data-look="neo"].node circle{stroke:url(#chatgpt-mermaid-_r_17k_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_17k_ [data-look="neo"].node circle .state-start{fill:#000000;}#chatgpt-mermaid-_r_17k_ [data-look="neo"].icon-shape .icon{fill:url(#chatgpt-mermaid-_r_17k_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_17k_ [data-look="neo"].icon-shape .icon-neo path{stroke:url(#chatgpt-mermaid-_r_17k_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_17k_ :root{--mermaid-font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";}USERSUSER_CONTACTSUSER_CREDENTIALSUSER_SESSIONSREFRESH_TOKENSUSER_ROLESROLESROLE_PERMISSIONSPERMISSIONSUSER_PERMISSIONSLOGIN_ATTEMPTSVERIFICATION_CHALLENGESMFA_METHODSEXTERNAL_LOGINSUSER_TENANT_ACCESShashascreatesownsassignedcontainsgrantsassignedoverridesassignedgeneratesreceivesconfiguresconnectsreceives

This is the Identity brick's logical relationship model. Tenant and branch identifiers are references to the Tenant and Branch bricks; they are not owned by Identity.

## **3.2 Entity list**

| #  | Entity  | Purpose  |
| 1  | User  | Main application account  |
| 2  | UserContact  | Email and mobile identifiers  |
| 3  | UserCredential  | Password credential information  |
| 4  | UserSession  | Authenticated session/device  |
| 5  | RefreshToken  | Refresh-token lifecycle  |
| 6  | Role  | Named access role  |
| 7  | Permission  | Atomic access permission  |
| 8  | UserRole  | User-to-role assignment  |
| 9  | RolePermission  | Role-to-permission assignment  |
| 10  | UserPermission  | User-specific permission override  |
| 11  | LoginAttempt  | Login security history  |
| 12  | VerificationChallenge  | Email/mobile verification challenge  |
| 13  | MfaMethod  | User MFA configuration  |
| 14  | ExternalLogin  | External identity-provider account  |
| 15  | UserTenantAccess  | User's tenant/branch access assignment  |
The following sections specify the entities and their properties.

# **4. Entity 01 - User**

**Table:** identity.users

**Purpose:** Stores the primary application account, independently of member profile data.

### **4.1 Properties**

| Property  | Type  | Required  | Rules  |
| Id  | UUID  | Yes  | Primary key; generated by server  |
| PublicId  | UUID  | Yes  | Public-safe identifier; unique  |
| Username  | VARCHAR(100)  | No  | Unique if username login is enabled  |
| DisplayName  | VARCHAR(150)  | No  | Must be trimmed; no HTML  |
| AccountStatus  | VARCHAR(30)  | Yes  | Registered, Active, Locked, Suspended, Deactivated, PendingDeletion  |
| IsEmailVerified  | BOOLEAN  | Yes  | Default false; derived from verified contact  |
| IsPhoneVerified  | BOOLEAN  | Yes  | Default false; derived from verified contact  |
| IsMfaEnabled  | BOOLEAN  | Yes  | Default false; controlled by MFA configuration  |
| FailedLoginCount  | INTEGER  | Yes  | Default 0; non-negative  |
| LockedUntil  | TIMESTAMPTZ  | No  | Must be in the future for temporary lock  |
| LastLoginAt  | TIMESTAMPTZ  | No  | Updated after successful authentication  |
| PasswordChangedAt  | TIMESTAMPTZ  | No  | Updated after password change  |
| CreatedAt  | TIMESTAMPTZ  | Yes  | Server-generated UTC timestamp  |
| CreatedBy  | UUID  | No  | User/system actor  |
| UpdatedAt  | TIMESTAMPTZ  | No  | Server-generated UTC timestamp  |
| UpdatedBy  | UUID  | No  | User/system actor  |
| RowVersion  | BIGINT  | Yes  | Concurrency control  |

### **4.2 Business rules**

-
A user must have at least one verified or verifiable login identifier according to the enabled registration method.

-
A user account must have a unique PublicId.

-
A user account must not be created as Active if the registration policy requires verification first.

-
Deactivated accounts cannot authenticate.

-
Locked accounts cannot authenticate until the lock expires or an authorized administrator unlocks them.

-
Suspended accounts cannot authenticate unless a specifically authorized recovery flow is permitted.

-
A user cannot change their own account status to Active or remove an administrative suspension.

-
IsEmailVerified and IsPhoneVerified must not be independently editable through ordinary user-update APIs. Their values must follow verified contact records.

-
Deleting a user must follow the account deletion and data-retention workflow; ordinary API deletion must not physically erase the record.

**Do not add these fields to User:** Date of Birth, Gender, Marital Status, Religion, Caste, Education, Occupation, Income, or Family Details. They belong to Member/Profile.

# **5. Entity 02 - UserContact**

**Table:** identity.user_contacts

**Purpose:** Stores login and communication identifiers belonging to a user.

### **5.1 Properties**

| Property  | Type  | Required  | Rules  |
| Id  | UUID  | Yes  | Primary key  |
| UserId  | UUID  | Yes  | FK -> User  |
| ContactType  | VARCHAR(20)  | Yes  | EMAIL or PHONE  |
| CountryCode  | VARCHAR(5)  | Conditional  | Required for phone  |
| ContactValue  | VARCHAR(255)  | Yes  | Normalized email or phone  |
| NormalizedValue  | VARCHAR(255)  | Yes  | Used for uniqueness and lookup  |
| IsPrimary  | BOOLEAN  | Yes  | Default false  |
| IsVerified  | BOOLEAN  | Yes  | Default false  |
| VerifiedAt  | TIMESTAMPTZ  | No  | Set after successful verification  |
| IsLoginEnabled  | BOOLEAN  | Yes  | Default true  |
| IsActive  | BOOLEAN  | Yes  | Default true  |
| CreatedAt  | TIMESTAMPTZ  | Yes  | UTC  |
| UpdatedAt  | TIMESTAMPTZ  | No  | UTC  |

### **5.2 Relationships**

```
User (1)
   │
   └── UserContact (Many)
         ├── Email
         ├── Phone
         └── Additional Email/Phone
```


### **5.3 Business rules**

-
One user can have multiple contact records.

-
A user can have at most one active primary email and one active primary phone.

-
A normalized email/phone must not be assigned to multiple active user accounts, unless a specifically approved account-sharing policy exists.

-
An unverified contact cannot be used for a login method that requires verified contact.

-
Changing a primary contact must trigger a verification workflow.

-
A user must prove ownership of a new contact before it becomes verified.

-
Deactivating a contact must prevent its use for login.

-
The system must retain a security history of contact changes.

**Normalization examples**

```
Email:
Abhishek@Example.com
       ↓
abhishek@example.com

Phone:
+91 98765 43210
       ↓
+919876543210
```


# **6. Entity 03 - UserCredential**

**Table:** identity.user_credentials

**Purpose:** Stores authentication credential data.

### **Properties**

| Property  | Type  | Required  | Rules  |
| Id  | UUID  | Yes  | Primary key  |
| UserId  | UUID  | Yes  | Unique FK -> User  |
| PasswordHash  | TEXT  | Conditional  | Required for password authentication  |
| PasswordHashAlgorithm  | VARCHAR(50)  | Conditional  | Records hashing scheme  |
| PasswordChangedAt  | TIMESTAMPTZ  | No  | Last password change  |
| MustChangePassword  | BOOLEAN  | Yes  | Default false  |
| CreatedAt  | TIMESTAMPTZ  | Yes  | UTC  |
| UpdatedAt  | TIMESTAMPTZ  | No  | UTC  |

### **Business rules**

-
Never store plain-text passwords.

-
Use a proven password hashing implementation such as http://ASP.NET  Core Identity's password hasher.

-
Do not encrypt passwords reversibly.

-
Password validation must be configurable.

-
Password changes must invalidate or revoke existing sessions according to security policy.

-
Password reset must use a time-limited, single-use verification challenge.

-
Password history can be added if the business adopts a password-reuse policy.

**Security recommendation:** Use a mature authentication framework rather than implementing password hashing, token validation, or cryptographic operations manually.

# **7. Entity 04 - UserSession**

**Table:** identity.user_sessions

**Purpose:** Tracks authenticated devices and sessions.

### **Properties**

| Property  | Type  | Required  | Rules  |
| Id  | UUID  | Yes  | Primary key  |
| UserId  | UUID  | Yes  | FK -> User  |
| SessionPublicId  | UUID  | Yes  | Unique public-safe identifier  |
| DeviceName  | VARCHAR(150)  | No  | Browser/device description  |
| DeviceType  | VARCHAR(30)  | No  | WEB, MOBILE, DESKTOP, OTHER  |
| IpAddress  | INET  | No  | Access IP  |
| UserAgent  | TEXT  | No  | Client user-agent  |
| CreatedAt  | TIMESTAMPTZ  | Yes  | Session creation  |
| LastActivityAt  | TIMESTAMPTZ  | Yes  | Last activity  |
| ExpiresAt  | TIMESTAMPTZ  | Yes  | Absolute expiry  |
| RevokedAt  | TIMESTAMPTZ  | No  | Session revocation  |
| RevocationReason  | VARCHAR(100)  | No  | Reason for revocation  |

### **Business rules**

-
A user can have multiple active sessions, subject to configurable limits.

-
Logout must revoke the current session.

-
Logout-all-devices must revoke every active session for the user.

-
Expired or revoked sessions cannot be used to refresh access.

-
Administrators must not be able to view passwords or raw authentication tokens.

-
Users should be able to view and revoke their own sessions.

# **8. Entity 05 - RefreshToken**

**Table:** identity.refresh_tokens

**Purpose:** Supports secure access-token renewal.

### **Properties**

| Property  | Type  | Required  | Rules  |
| Id  | UUID  | Yes  | Primary key  |
| UserId  | UUID  | Yes  | FK -> User  |
| SessionId  | UUID  | Yes  | FK -> UserSession  |
| TokenHash  | TEXT  | Yes  | Store hash, never raw token  |
| CreatedAt  | TIMESTAMPTZ  | Yes  | UTC  |
| ExpiresAt  | TIMESTAMPTZ  | Yes  | Must be after creation  |
| RevokedAt  | TIMESTAMPTZ  | No  | Revocation timestamp  |
| ReplacedByTokenId  | UUID  | No  | FK -> RefreshToken  |
| CreatedByIp  | INET  | No  | Issuing IP  |
| RevokedByIp  | INET  | No  | Revocation IP  |

### **Business rules**

-
Refresh tokens must rotate when used.

-
The previous refresh token must be invalidated after successful rotation.

-
Reuse of a rotated/revoked token must trigger a security response, such as revoking the associated token family/session.

-
Refresh tokens must expire.

-
Logout and password-reset security policies must revoke affected refresh tokens.

-
Store only a cryptographic hash of the refresh token.

-
Do not expose refresh tokens in application logs.

# **9. Entity 06 - Role**

**Table:** identity.roles

**Purpose:** Groups permissions into manageable access roles.

### **Properties**

| Property  | Type  | Required  | Rules  |
| Id  | UUID  | Yes  | Primary key  |
| Code  | VARCHAR(80)  | Yes  | Unique, stable machine identifier  |
| Name  | VARCHAR(120)  | Yes  | Display name  |
| Description  | VARCHAR(500)  | No  | Purpose of role  |
| ScopeType  | VARCHAR(30)  | Yes  | PLATFORM, TENANT, BRANCH, USER  |
| IsSystemRole  | BOOLEAN  | Yes  | Default false  |
| IsActive  | BOOLEAN  | Yes  | Default true  |
| CreatedAt  | TIMESTAMPTZ  | Yes  | UTC  |
| UpdatedAt  | TIMESTAMPTZ  | No  | UTC  |

### **Example roles**

| Role code  | Scope  |
| PLATFORM_SUPER_ADMIN  | PLATFORM  |
| PLATFORM_SUPPORT  | PLATFORM  |
| TENANT_ADMIN  | TENANT  |
| BRANCH_ADMIN  | BRANCH  |
| MATCHMAKER  | BRANCH  |
| BRANCH_STAFF  | BRANCH  |
| MEMBER  | USER  |
These are initial seed roles, not a closed list. Additional roles must be configurable.

### **Business rules**

-
Role codes must be unique.

-
System roles cannot be physically deleted through normal administration.

-
Inactive roles cannot be newly assigned.

-
A role must have a defined scope.

-
A role cannot grant permissions outside the scope supported by its authorization policy.

-
Renaming a role must not change its machine identifier.

# **10. Entity 07 - Permission**

**Table:** identity.permissions

**Purpose:** Defines the smallest independently assignable application capability.

### **Properties**

| Property  | Type  | Required  | Rules  |
| Id  | UUID  | Yes  | Primary key  |
| Code  | VARCHAR(150)  | Yes  | Unique stable identifier  |
| Name  | VARCHAR(150)  | Yes  | Human-readable name  |
| ModuleCode  | VARCHAR(80)  | Yes  | Owning brick  |
| Resource  | VARCHAR(100)  | Yes  | Protected resource  |
| Action  | VARCHAR(50)  | Yes  | Operation  |
| Description  | VARCHAR(500)  | No  | Purpose  |
| IsSystemPermission  | BOOLEAN  | Yes  | Default true  |
| IsActive  | BOOLEAN  | Yes  | Default true  |

### **Permission naming convention**

```
MODULE.RESOURCE.ACTION
```

Examples:

```
IDENTITY.USER.VIEW
IDENTITY.USER.CREATE
IDENTITY.USER.UPDATE
IDENTITY.USER.DEACTIVATE

IDENTITY.ROLE.VIEW
IDENTITY.ROLE.CREATE
IDENTITY.ROLE.UPDATE
IDENTITY.ROLE.ASSIGN

IDENTITY.PERMISSION.VIEW
IDENTITY.PERMISSION.ASSIGN

IDENTITY.SESSION.VIEW_SELF
IDENTITY.SESSION.REVOKE_SELF
IDENTITY.SESSION.REVOKE_ANY
```


### **Business rules**

-
Permission codes must be unique and immutable after use.

-
Permissions must belong to a module.

-
Permissions must be checked on the backend.

-
Hiding a frontend button is not authorization.

-
The system must support resource-level and ownership checks in addition to permission checks.

# **11. Entity 08 - UserRole**

**Table:** identity.user_roles

**Purpose:** Maps users to roles, including scope.

### **Properties**

| Property  | Type  | Required  | Rules  |
| Id  | UUID  | Yes  | Primary key  |
| UserId  | UUID  | Yes  | FK -> User  |
| RoleId  | UUID  | Yes  | FK -> Role  |
| ScopeType  | VARCHAR(30)  | Yes  | PLATFORM, TENANT, BRANCH  |
| TenantId  | UUID  | No  | Reference to Tenant  |
| BranchId  | UUID  | No  | Reference to Branch  |
| AssignedBy  | UUID  | No  | Assigning user  |
| AssignedAt  | TIMESTAMPTZ  | Yes  | UTC  |
| ExpiresAt  | TIMESTAMPTZ  | No  | Optional expiry  |
| IsActive  | BOOLEAN  | Yes  | Default true  |

### **Example**

```
User: U001
Role: MATCHMAKER
Scope: BRANCH
TenantId: T001
BranchId: B001
```

The same user may have multiple roles in different scopes.

### **Business rules**

-
A user can have multiple roles.

-
A role assignment must have a valid scope.

-
Branch-scoped roles require a valid tenant and branch relationship.

-
Tenant-scoped roles require a valid tenant.

-
Expired and inactive role assignments cannot authorize actions.

-
Role assignment and revocation must be audited.

-
The backend must validate that the assigning administrator has authority over the target scope.

# **12. Entity 09 - RolePermission**

**Table:** identity.role_permissions

**Purpose:** Maps permissions to roles.

| Property  | Type  | Required  | Rules  |
| Id  | UUID  | Yes  | Primary key  |
| RoleId  | UUID  | Yes  | FK -> Role  |
| PermissionId  | UUID  | Yes  | FK -> Permission  |
| AssignedAt  | TIMESTAMPTZ  | Yes  | UTC  |
| AssignedBy  | UUID  | No  | Assigning user  |
**Constraint:** Unique (RoleId, PermissionId).

### **Example**

```
MATCHMAKER
   │
   ├── MEMBER.PROFILE.VIEW
   ├── MEMBER.PROFILE.UPDATE
   ├── MATCHING.RECOMMENDATION.VIEW
   ├── CRM.FOLLOWUP.CREATE
   └── CRM.NOTE.CREATE
```

A matchmaker should not automatically receive:

```
IDENTITY.USER.DELETE
PAYMENT.REFUND.APPROVE
TENANT.CONFIGURATION.UPDATE
```


# **13. Entity 10 - UserPermission**

**Table:** identity.user_permissions

**Purpose:** Allows explicit user-level permission overrides when a business use case requires them.

| Property  | Type  | Required  | Rules  |
| Id  | UUID  | Yes  | Primary key  |
| UserId  | UUID  | Yes  | FK -> User  |
| PermissionId  | UUID  | Yes  | FK -> Permission  |
| Effect  | VARCHAR(10)  | Yes  | ALLOW or DENY  |
| ScopeType  | VARCHAR(30)  | Yes  | PLATFORM, TENANT, BRANCH  |
| TenantId  | UUID  | No  | Tenant reference  |
| BranchId  | UUID  | No  | Branch reference  |
| Reason  | VARCHAR(500)  | Yes  | Business justification  |
| AssignedBy  | UUID  | Yes  | Assigning administrator  |
| AssignedAt  | TIMESTAMPTZ  | Yes  | UTC  |
| ExpiresAt  | TIMESTAMPTZ  | No  | Optional expiry  |
| IsActive  | BOOLEAN  | Yes  | Default true  |

### **Permission evaluation rule**

Recommended evaluation:

-
Confirm the user is authenticated.

-
Confirm the account is active and the session is valid.

-
Confirm the requested tenant/branch scope is accessible.

-
Evaluate the required permission.

-
Apply explicit DENY overrides.

-
Apply explicit ALLOW overrides only within authorized scope.

-
Apply resource ownership and business-policy checks.

Do not treat a user-level ALLOW as a way to bypass tenant boundaries or account restrictions.

# **14. Entity 11 - LoginAttempt**

**Table:** identity.login_attempts

**Purpose:** Security monitoring and brute-force protection.

| Property  | Type  | Required  | Rules  |
| Id  | UUID  | Yes  | Primary key  |
| UserId  | UUID  | No  | FK -> User, nullable for unknown account  |
| Identifier  | VARCHAR(255)  | Yes  | Normalized attempted identifier  |
| AttemptedAt  | TIMESTAMPTZ  | Yes  | UTC  |
| IsSuccessful  | BOOLEAN  | Yes  | Result  |
| FailureReason  | VARCHAR(50)  | No  | Controlled reason code  |
| IpAddress  | INET  | No  | Request IP  |
| UserAgent  | TEXT  | No  | Client details  |
| CorrelationId  | UUID  | No  | Request tracing ID  |

### **Business rules**

-
Record failed login attempts.

-
Record successful login attempts.

-
Do not reveal whether an email or phone exists in the system.

-
Apply configurable rate limiting.

-
Apply temporary account lockout according to security policy.

-
Track suspicious patterns across IP addresses and accounts.

-
Never store attempted passwords.

# **15. Entity 12 - VerificationChallenge**

**Table:** identity.verification_challenges

**Purpose:** Verifies ownership of an email or phone number and supports password recovery.

| Property  | Type  | Required  | Rules  |
| Id  | UUID  | Yes  | Primary key  |
| UserId  | UUID  | Yes  | FK -> User  |
| UserContactId  | UUID  | No  | FK -> UserContact  |
| ChallengeType  | VARCHAR(30)  | Yes  | EMAIL_VERIFY, PHONE_VERIFY, PASSWORD_RESET  |
| Destination  | VARCHAR(255)  | Yes  | Masked in responses/logs  |
| CodeHash  | TEXT  | Conditional  | Hashed OTP/code  |
| TokenHash  | TEXT  | Conditional  | Hashed verification token  |
| ExpiresAt  | TIMESTAMPTZ  | Yes  | Expiry  |
| UsedAt  | TIMESTAMPTZ  | No  | Single-use tracking  |
| AttemptCount  | INTEGER  | Yes  | Default 0  |
| CreatedAt  | TIMESTAMPTZ  | Yes  | UTC  |

### **Business rules**

-
Verification challenges must expire.

-
A challenge can be successfully used only once.

-
Resending a challenge must follow rate limits.

-
Failed attempts must be limited.

-
The system must invalidate superseded challenges where appropriate.

-
OTPs and verification tokens must never be stored or logged in plain text.

# **16. Entity 13 - MfaMethod**

**Table:** identity.mfa_methods

**Purpose:** Stores the user's configured second-factor authentication methods.

| Property  | Type  | Required  | Rules  |
| Id  | UUID  | Yes  | Primary key  |
| UserId  | UUID  | Yes  | FK -> User  |
| MethodType  | VARCHAR(30)  | Yes  | AUTHENTICATOR, EMAIL, SMS, PASSKEY  |
| DisplayName  | VARCHAR(100)  | No  | User-facing label  |
| SecretEncrypted  | TEXT  | Conditional  | Encrypted secret where applicable  |
| IsPrimary  | BOOLEAN  | Yes  | Default false  |
| IsVerified  | BOOLEAN  | Yes  | Default false  |
| IsEnabled  | BOOLEAN  | Yes  | Default false  |
| CreatedAt  | TIMESTAMPTZ  | Yes  | UTC  |
| LastUsedAt  | TIMESTAMPTZ  | No  | UTC  |

### **Business rules**

-
MFA must be configurable according to platform policy.

-
Administrative accounts should have stronger MFA requirements.

-
A method cannot be used until enrollment is verified.

-
Disabling the last required MFA method must follow an account recovery or re-authentication flow.

-
MFA secrets must be encrypted at rest.

-
Recovery codes, if supported, must be securely hashed and single-use.

# **17. Entity 14 - ExternalLogin**

**Table:** identity.external_logins

**Purpose:** Links a local user account with an external identity provider.

| Property  | Type  | Required  | Rules  |
| Id  | UUID  | Yes  | Primary key  |
| UserId  | UUID  | Yes  | FK -> User  |
| Provider  | VARCHAR(50)  | Yes  | GOOGLE, APPLE, etc.  |
| ProviderSubject  | VARCHAR(255)  | Yes  | Provider's stable user identifier  |
| ProviderEmail  | VARCHAR(255)  | No  | Provider-returned email  |
| IsEmailVerifiedByProvider  | BOOLEAN  | Yes  | Provider claim  |
| CreatedAt  | TIMESTAMPTZ  | Yes  | UTC  |
| LastUsedAt  | TIMESTAMPTZ  | No  | UTC  |

### **Business rules**

-
Use the provider's stable subject identifier, not email alone, to identify an external account.

-
External accounts must be uniquely mapped to the provider and provider subject.

-
Account linking must require proof of ownership of the local account.

-
Do not automatically merge accounts based only on matching email addresses.

-
External authentication must still pass local account-status and authorization checks.

# **18. Entity 15 - UserTenantAccess**

**Table:** identity.user_tenant_access

**Purpose:** Records which tenant/branch scopes a user may access.

| Property  | Type  | Required  | Rules  |
| Id  | UUID  | Yes  | Primary key  |
| UserId  | UUID  | Yes  | FK -> User  |
| TenantId  | UUID  | Yes  | Tenant reference  |
| BranchId  | UUID  | No  | Branch reference  |
| AccessType  | VARCHAR(30)  | Yes  | TENANT or BRANCH  |
| Status  | VARCHAR(30)  | Yes  | PENDING, ACTIVE, SUSPENDED, REVOKED  |
| IsDefault  | BOOLEAN  | Yes  | Default false  |
| GrantedBy  | UUID  | No  | Granting user  |
| GrantedAt  | TIMESTAMPTZ  | Yes  | UTC  |
| ExpiresAt  | TIMESTAMPTZ  | No  | Optional expiry  |

### **Business rules**

-
A user may access multiple tenants where explicitly permitted.

-
A branch access assignment must belong to the specified tenant.

-
The user cannot select a tenant simply by changing a client-side TenantId.

-
The backend must validate the requested tenant against the user's access assignments.

-
A user can have only one default active tenant context at a time, unless a multi-context workflow is deliberately designed.

-
Revoking tenant access must invalidate or refresh the user's effective authorization context.

# **19. Relationship summary and database constraints**

| Relationship  | Cardinality  | Constraint  |
| User -> UserContact  | 1 to many  | Contact belongs to one user  |
| User -> UserCredential  | 1 to 0/1  | Unique UserId  |
| User -> UserSession  | 1 to many  | Session belongs to one user  |
| UserSession -> RefreshToken  | 1 to many  | Tokens belong to one session  |
| User -> UserRole  | 1 to many  | User can have multiple scoped roles  |
| Role -> UserRole  | 1 to many  | Role can be assigned to many users  |
| Role -> RolePermission  | 1 to many  | No duplicate role-permission mapping  |
| Permission -> RolePermission  | 1 to many  | Permission can belong to multiple roles  |
| User -> UserPermission  | 1 to many  | Scoped user overrides  |
| User -> LoginAttempt  | 1 to many  | Attempts may also exist for unknown users  |
| User -> VerificationChallenge  | 1 to many  | Challenges belong to one user  |
| User -> MfaMethod  | 1 to many  | Multiple configured methods  |
| User -> ExternalLogin  | 1 to many  | Provider subject must be unique  |
| User -> UserTenantAccess  | 1 to many  | Multiple tenant/branch assignments  |

### **Essential unique indexes**

```
CREATE UNIQUE INDEX ux_users_public_id
ON identity.users(public_id);

CREATE UNIQUE INDEX ux_user_contacts_normalized
ON identity.user_contacts(contact_type, normalized_value)
WHERE is_active = TRUE;

CREATE UNIQUE INDEX ux_roles_code
ON identity.roles(code);

CREATE UNIQUE INDEX ux_permissions_code
ON identity.permissions(code);

CREATE UNIQUE INDEX ux_user_roles_scope
ON identity.user_roles
(user_id, role_id, scope_type, tenant_id, branch_id);

CREATE UNIQUE INDEX ux_role_permissions
ON identity.role_permissions(role_id, permission_id);

CREATE UNIQUE INDEX ux_external_login_provider_subject
ON identity.external_logins(provider, provider_subject);
```

These are logical examples; actual SQL must match the final column naming, null semantics, and migration conventions.

# **20. Property-level configuration requirements**

This section is especially important. Every entity property must have an explicit configuration-not merely a name and data type.

There are **three different configuration layers**:

-
Database property configuration - column type, length, nullability, defaults, indexes, constraints.

-
Application property configuration - validation, normalization, read/write permissions, business rules.

-
Frontend property configuration - control type, label, placeholder, visibility, disabled state, validation message, and display format.

These must be consistent across the system.

## **20.1 Standard property configuration definition**

Every property specification must contain:

| Configuration  | Meaning  | Example  |
| PropertyName  | Entity property name  | DisplayName  |
| DataType  | Application data type  | string  |
| DatabaseType  | Database column type  | varchar(150)  |
| IsRequired  | Required value  | false  |
| IsNullable  | Database nullability  | true  |
| MaxLength  | Maximum length  | 150  |
| MinLength  | Minimum length  | 2  |
| DefaultValue  | Default value  | null  |
| IsUnique  | Unique constraint  | false  |
| IsIndexed  | Index required  | false  |
| IsEncrypted  | Encrypt at rest  | false  |
| IsSensitive  | Sensitive information  | false  |
| IsSearchable  | Search allowed  | true  |
| IsSortable  | Sorting allowed  | true  |
| IsFilterable  | Filtering allowed  | true  |
| IsEditable  | User can edit  | true  |
| IsVisible  | Display on frontend  | true  |
| IsSystemManaged  | Backend-controlled  | false  |
| IsAuditable  | Changes recorded  | true  |
| ValidationRule  | Validation definition  | EmailFormat  |
| NormalizationRule  | Normalization  | LowercaseTrim  |
| DisplayFormat  | Frontend display format  | Text  |
| ControlType  | Frontend control  | TextBox  |
| PermissionCode  | Permission needed  | IDENTITY.USER.UPDATE  |
Not every property needs every configuration. For example, PasswordHash is not a frontend property and must never be exposed through a normal API response.

## **20.2 Example: User property configuration**

| Property  | DB configuration  | Application validation  | Frontend configuration  |
| Id  | UUID, PK, NOT NULL  | Server-generated  | Never displayed  |
| PublicId  | UUID, UNIQUE, NOT NULL  | Server-generated  | Read-only identifier if needed  |
| Username  | VARCHAR(100), NULL  | Unique when supplied; allowed character policy  | Text input  |
| DisplayName  | VARCHAR(150), NULL  | Trim; 2-150 characters if supplied  | Text input  |
| AccountStatus  | VARCHAR(30), NOT NULL  | Allowed status values only  | Read-only status label; admin action controls  |
| IsEmailVerified  | BOOLEAN, NOT NULL, default false  | Contact verification controls it  | Read-only indicator  |
| IsPhoneVerified  | BOOLEAN, NOT NULL, default false  | Contact verification controls it  | Read-only indicator  |
| IsMfaEnabled  | BOOLEAN, NOT NULL, default false  | MFA workflow controls it  | Security settings indicator  |
| FailedLoginCount  | INTEGER, NOT NULL, default 0  | Non-negative; backend only  | Admin-only diagnostic, if permitted  |
| LockedUntil  | TIMESTAMPTZ, NULL  | Server-controlled  | Display lock expiry to authorized admin  |
| LastLoginAt  | TIMESTAMPTZ, NULL  | Server-controlled  | Read-only date/time  |
| PasswordChangedAt  | TIMESTAMPTZ, NULL  | Server-controlled  | Read-only date/time  |
| CreatedAt  | TIMESTAMPTZ, NOT NULL  | Server-generated UTC  | Read-only  |
| CreatedBy  | UUID, NULL  | Server-generated  | Usually hidden  |
| UpdatedAt  | TIMESTAMPTZ, NULL  | Server-generated UTC  | Read-only  |
| UpdatedBy  | UUID, NULL  | Server-generated  | Usually hidden  |
| RowVersion  | BIGINT, NOT NULL  | Concurrency-managed  | Never displayed  |

## **20.3 Example: UserContact property configuration**

| Property  | DB configuration  | Validation  | Frontend  |
| Id  | UUID PK  | Server-generated  | Hidden  |
| UserId  | UUID FK, NOT NULL  | Must exist  | Hidden  |
| ContactType  | VARCHAR(20), NOT NULL  | EMAIL or PHONE  | Selection only where needed  |
| CountryCode  | VARCHAR(5), NULL  | Valid country calling code for phone  | Country-code selector  |
| ContactValue  | VARCHAR(255), NOT NULL  | Email/phone format according to type  | Email/phone input  |
| NormalizedValue  | VARCHAR(255), NOT NULL  | Server-normalized  | Never editable directly  |
| IsPrimary  | BOOLEAN, NOT NULL  | At most one active primary per type/user  | Primary contact control  |
| IsVerified  | BOOLEAN, NOT NULL  | Verification workflow only  | Verification badge  |
| VerifiedAt  | TIMESTAMPTZ, NULL  | Set by backend  | Read-only  |
| IsLoginEnabled  | BOOLEAN, NOT NULL  | Must satisfy account login policy  | Security setting, permission-controlled  |
| IsActive  | BOOLEAN, NOT NULL  | Deactivation policy  | Remove/deactivate action  |
| CreatedAt  | TIMESTAMPTZ, NOT NULL  | Server-generated  | Hidden/read-only  |
| UpdatedAt  | TIMESTAMPTZ, NULL  | Server-generated  | Hidden/read-only  |

## **20.4 Example: Permission property configuration**

| Property  | DB configuration  | Validation  | Frontend  |
| Id  | UUID PK  | Server-generated  | Hidden  |
| Code  | VARCHAR(150), UNIQUE, NOT NULL  | Stable uppercase permission identifier  | Read-only  |
| Name  | VARCHAR(150), NOT NULL  | 2-150 characters  | Text input  |
| ModuleCode  | VARCHAR(80), NOT NULL  | Must refer to a registered module  | Module selector  |
| Resource  | VARCHAR(100), NOT NULL  | Controlled identifier  | Text input or selector  |
| Action  | VARCHAR(50), NOT NULL  | Controlled action value  | Action selector  |
| Description  | VARCHAR(500), NULL  | Maximum 500 characters  | Text area  |
| IsSystemPermission  | BOOLEAN, NOT NULL  | System-managed  | Read-only  |
| IsActive  | BOOLEAN, NOT NULL  | Cannot disable permissions still required by protected system workflows without validation  | Admin toggle  |

## **20.5 Property-level configuration rules**

These rules apply to all Identity entities:

**Database**

-
All primary keys must be UUIDs.

-
All foreign keys must have explicitly defined delete behavior.

-
All required fields must be NOT NULL.

-
All unique constraints must be defined in the database, not only in application validation.

-
All date/time fields must be stored in UTC.

-
All money-related fields are out of scope for Identity.

-
Passwords, OTPs, and refresh tokens must never be stored in plain text.

-
Sensitive values must not appear in general audit payloads.

**Application**

-
Server-generated properties must not be accepted as trusted client input.

-
Normalization must happen before uniqueness checks.

-
Validation must execute on both create and update operations.

-
Updates must preserve properties that the caller is not authorized to modify.

-
Concurrent updates must be handled using RowVersion or an equivalent concurrency token.

-
API responses must use dedicated DTOs, not direct EF entity serialization.

**Frontend**

-
System-managed fields must not be editable.

-
Permission-controlled fields must be hidden or disabled appropriately.

-
Hidden fields must still be validated on the backend.

-
The frontend must not decide whether an operation is authorized.

-
Password and token properties must never be included in general user DTOs.

-
Verification state must be displayed separately from account state.

## **20.6 Configuration versus hard-coded business rules**

Not every property should be dynamically configurable.

| Configuration  | Recommended approach  |
| Field label  | Configurable  |
| Placeholder  | Configurable  |
| Help text  | Configurable  |
| Frontend visibility  | Configurable by authorized administrator  |
| Required/optional policy  | Configurable only where business rules allow  |
| Maximum length  | Defined by schema; changes require migration  |
| Database type  | Developer-controlled  |
| Password hashing  | Developer-controlled  |
| Token expiry  | Security configuration  |
| Login rate limit  | Security configuration  |
| Account lockout threshold  | Security configuration  |
| MFA requirement  | Security policy configuration  |
| Permission code  | Developer-controlled  |
| Role name/description  | Admin-configurable  |
| Account status values  | Developer-controlled state machine  |
| Validation implementation  | Developer-controlled  |
**Important:** Do not allow administrators to modify database types, password security algorithms, or authorization implementation through a generic property configuration screen.

# **21. Business logic requirements**

The following workflows define the expected behavior of the Identity module.

## **21.1 Registration workflow**

#chatgpt-mermaid-_r_19k_{font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";font-size:16px;fill:rgb(237, 237, 237);}@keyframes edge-animation-frame{from{stroke-dashoffset:0;}}@keyframes dash{to{stroke-dashoffset:0;}}#chatgpt-mermaid-_r_19k_ .edge-animation-slow{stroke-dasharray:9,5!important;stroke-dashoffset:900;animation:dash 50s linear infinite;stroke-linecap:round;}#chatgpt-mermaid-_r_19k_ .edge-animation-fast{stroke-dasharray:9,5!important;stroke-dashoffset:900;animation:dash 20s linear infinite;stroke-linecap:round;}#chatgpt-mermaid-_r_19k_ .error-icon{fill:rgb(48, 48, 48);}#chatgpt-mermaid-_r_19k_ .error-text{fill:rgb(237, 237, 237);stroke:rgb(237, 237, 237);}#chatgpt-mermaid-_r_19k_ .edge-thickness-normal{stroke-width:1px;}#chatgpt-mermaid-_r_19k_ .edge-thickness-thick{stroke-width:3.5px;}#chatgpt-mermaid-_r_19k_ .edge-pattern-solid{stroke-dasharray:0;}#chatgpt-mermaid-_r_19k_ .edge-thickness-invisible{stroke-width:0;fill:none;}#chatgpt-mermaid-_r_19k_ .edge-pattern-dashed{stroke-dasharray:3;}#chatgpt-mermaid-_r_19k_ .edge-pattern-dotted{stroke-dasharray:2;}#chatgpt-mermaid-_r_19k_ .marker{fill:rgb(175, 175, 175);stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_19k_ .marker.cross{stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_19k_ svg{font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";font-size:16px;}#chatgpt-mermaid-_r_19k_ p{margin:0;}#chatgpt-mermaid-_r_19k_ .label{font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";color:rgb(237, 237, 237);}#chatgpt-mermaid-_r_19k_ .cluster-label text{fill:rgb(237, 237, 237);}#chatgpt-mermaid-_r_19k_ .cluster-label span{color:rgb(237, 237, 237);}#chatgpt-mermaid-_r_19k_ .cluster-label span p{background-color:transparent;}#chatgpt-mermaid-_r_19k_ .label text,#chatgpt-mermaid-_r_19k_ span{fill:rgb(237, 237, 237);color:rgb(237, 237, 237);}#chatgpt-mermaid-_r_19k_ .node rect,#chatgpt-mermaid-_r_19k_ .node circle,#chatgpt-mermaid-_r_19k_ .node ellipse,#chatgpt-mermaid-_r_19k_ .node polygon,#chatgpt-mermaid-_r_19k_ .node path{fill:rgb(9, 23, 44);stroke:rgb(31, 78, 148);stroke-width:1px;}#chatgpt-mermaid-_r_19k_ .rough-node .label text,#chatgpt-mermaid-_r_19k_ .node .label text,#chatgpt-mermaid-_r_19k_ .image-shape .label,#chatgpt-mermaid-_r_19k_ .icon-shape .label{text-anchor:middle;}#chatgpt-mermaid-_r_19k_ .node .katex path{fill:#000;stroke:#000;stroke-width:1px;}#chatgpt-mermaid-_r_19k_ .rough-node .label,#chatgpt-mermaid-_r_19k_ .node .label,#chatgpt-mermaid-_r_19k_ .image-shape .label,#chatgpt-mermaid-_r_19k_ .icon-shape .label{text-align:center;}#chatgpt-mermaid-_r_19k_ .node.clickable{cursor:pointer;}#chatgpt-mermaid-_r_19k_ .root .anchor path{fill:rgb(175, 175, 175)!important;stroke-width:0;stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_19k_ .arrowheadPath{fill:rgb(175, 175, 175);}#chatgpt-mermaid-_r_19k_ .edgePath .path{stroke:rgb(175, 175, 175);stroke-width:1px;}#chatgpt-mermaid-_r_19k_ .flowchart-link{stroke:rgb(175, 175, 175);fill:none;}#chatgpt-mermaid-_r_19k_ .edgeLabel{background-color:rgb(0, 0, 0);text-align:center;}#chatgpt-mermaid-_r_19k_ .edgeLabel p{background-color:rgb(0, 0, 0);}#chatgpt-mermaid-_r_19k_ .edgeLabel rect{opacity:0.5;background-color:rgb(0, 0, 0);fill:rgb(0, 0, 0);}#chatgpt-mermaid-_r_19k_ .labelBkg{background-color:rgba(0, 0, 0, 0.5);}#chatgpt-mermaid-_r_19k_ .cluster rect{fill:rgb(48, 48, 48);stroke:rgba(255, 255, 255, 0.15);stroke-width:1px;}#chatgpt-mermaid-_r_19k_ .cluster text{fill:rgb(237, 237, 237);}#chatgpt-mermaid-_r_19k_ .cluster span{color:rgb(237, 237, 237);}#chatgpt-mermaid-_r_19k_ div.mermaidTooltip{position:absolute;text-align:center;max-width:200px;padding:2px;font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";font-size:12px;background:rgb(48, 48, 48);border:1px solid rgba(255, 255, 255, 0.15);border-radius:2px;pointer-events:none;z-index:100;}#chatgpt-mermaid-_r_19k_ .flowchartTitleText{text-anchor:middle;font-size:18px;fill:rgb(237, 237, 237);}#chatgpt-mermaid-_r_19k_ rect.text{fill:none;stroke-width:0;}#chatgpt-mermaid-_r_19k_ .icon-shape,#chatgpt-mermaid-_r_19k_ .image-shape{background-color:rgb(0, 0, 0);text-align:center;}#chatgpt-mermaid-_r_19k_ .icon-shape p,#chatgpt-mermaid-_r_19k_ .image-shape p{background-color:rgb(0, 0, 0);padding:2px;}#chatgpt-mermaid-_r_19k_ .icon-shape .label rect,#chatgpt-mermaid-_r_19k_ .image-shape .label rect{opacity:0.5;background-color:rgb(0, 0, 0);fill:rgb(0, 0, 0);}#chatgpt-mermaid-_r_19k_ .label-icon{display:inline-block;height:1em;overflow:visible;vertical-align:-0.125em;}#chatgpt-mermaid-_r_19k_ .node .label-icon path{fill:currentColor;stroke:revert;stroke-width:revert;}#chatgpt-mermaid-_r_19k_ .node .neo-node{stroke:rgb(31, 78, 148);}#chatgpt-mermaid-_r_19k_ [data-look="neo"].node rect,#chatgpt-mermaid-_r_19k_ [data-look="neo"].cluster rect,#chatgpt-mermaid-_r_19k_ [data-look="neo"].node polygon{stroke:url(#chatgpt-mermaid-_r_19k_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_19k_ [data-look="neo"].swimlane.cluster rect{filter:none;}#chatgpt-mermaid-_r_19k_ [data-look="neo"].node path{stroke:url(#chatgpt-mermaid-_r_19k_-gradient);stroke-width:1px;}#chatgpt-mermaid-_r_19k_ [data-look="neo"].node .outer-path{filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_19k_ [data-look="neo"].node .neo-line path{stroke:rgb(31, 78, 148);filter:none;}#chatgpt-mermaid-_r_19k_ [data-look="neo"].node circle{stroke:url(#chatgpt-mermaid-_r_19k_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_19k_ [data-look="neo"].node circle .state-start{fill:#000000;}#chatgpt-mermaid-_r_19k_ [data-look="neo"].icon-shape .icon{fill:url(#chatgpt-mermaid-_r_19k_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_19k_ [data-look="neo"].icon-shape .icon-neo path{stroke:url(#chatgpt-mermaid-_r_19k_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_19k_ .node text{font-size:14px;font-weight:600;letter-spacing:normal;fill:rgb(153, 206, 255);}#chatgpt-mermaid-_r_19k_ .edgeLabels text{font-size:13px;font-weight:600;letter-spacing:-0.08px;fill:rgb(153, 206, 255);}#chatgpt-mermaid-_r_19k_ .node tspan[font-weight="normal"],#chatgpt-mermaid-_r_19k_ .edgeLabels tspan[font-weight="normal"]{font-weight:600;}#chatgpt-mermaid-_r_19k_ .edgeLabel .label rect{opacity:1;rx:13px;ry:13px;fill:rgb(0, 14, 26);stroke:rgb(26, 62, 95);stroke-width:1px;}#chatgpt-mermaid-_r_19k_ .node rect,#chatgpt-mermaid-_r_19k_ .node circle,#chatgpt-mermaid-_r_19k_ .node ellipse,#chatgpt-mermaid-_r_19k_ .node polygon,#chatgpt-mermaid-_r_19k_ .node path{fill:rgb(0, 40, 77);stroke:rgba(255, 255, 255, 0.1);stroke-width:1px;}#chatgpt-mermaid-_r_19k_ .node rect{rx:16px;ry:16px;}#chatgpt-mermaid-_r_19k_ .mermaid-decision .label-container{fill:rgb(0, 14, 26);stroke:rgb(26, 62, 95);stroke-dasharray:2,2;}#chatgpt-mermaid-_r_19k_ .edgePaths .flowchart-link{stroke:rgb(175, 175, 175);stroke-width:1px;stroke-linecap:round;stroke-linejoin:round;}#chatgpt-mermaid-_r_19k_ .marker{fill:rgb(175, 175, 175);stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_19k_ :root{--mermaid-font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";}User opens registrationEnter email or phoneValidate and normalizeidentifierIdentifier available?Show safe validation responseCreate account as RegisteredCreate UserContactSend verification challengeUser submits verificationChallenge valid?Reject and track attemptMark contact verifiedRegistration policy satisfied?Activate accountIssue authenticated sessionNoYesNoYesNoYes

### **Detailed requirements**

| ID  | Requirement  |
| ID-REG-001  | The system shall allow registration using enabled email and/or phone methods.  |
| ID-REG-002  | The system shall normalize identifiers before checking uniqueness.  |
| ID-REG-003  | The system shall reject an identifier already assigned to another active account.  |
| ID-REG-004  | The system shall create the account with the configured initial status.  |
| ID-REG-005  | The system shall create a verification challenge for the selected contact.  |
| ID-REG-006  | The system shall enforce challenge expiry and attempt limits.  |
| ID-REG-007  | The system shall activate the account only when registration policy requirements are met.  |
| ID-REG-008  | The system shall assign the appropriate initial role based on the registration channel and business policy.  |
| ID-REG-009  | The system shall record registration and verification audit events.  |
| ID-REG-010  | The system shall prevent duplicate account creation during concurrent registration requests.  |
**Initial role example:** A public self-registration may receive MEMBER, but the actual Member record is created and managed by Brick 02.

A user created by a bureau administrator may receive a different initial role according to the invitation/creation workflow.

## **21.2 Login workflow**

#chatgpt-mermaid-_r_19l_{font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";font-size:16px;fill:rgb(237, 237, 237);}@keyframes edge-animation-frame{from{stroke-dashoffset:0;}}@keyframes dash{to{stroke-dashoffset:0;}}#chatgpt-mermaid-_r_19l_ .edge-animation-slow{stroke-dasharray:9,5!important;stroke-dashoffset:900;animation:dash 50s linear infinite;stroke-linecap:round;}#chatgpt-mermaid-_r_19l_ .edge-animation-fast{stroke-dasharray:9,5!important;stroke-dashoffset:900;animation:dash 20s linear infinite;stroke-linecap:round;}#chatgpt-mermaid-_r_19l_ .error-icon{fill:rgb(48, 48, 48);}#chatgpt-mermaid-_r_19l_ .error-text{fill:rgb(237, 237, 237);stroke:rgb(237, 237, 237);}#chatgpt-mermaid-_r_19l_ .edge-thickness-normal{stroke-width:1px;}#chatgpt-mermaid-_r_19l_ .edge-thickness-thick{stroke-width:3.5px;}#chatgpt-mermaid-_r_19l_ .edge-pattern-solid{stroke-dasharray:0;}#chatgpt-mermaid-_r_19l_ .edge-thickness-invisible{stroke-width:0;fill:none;}#chatgpt-mermaid-_r_19l_ .edge-pattern-dashed{stroke-dasharray:3;}#chatgpt-mermaid-_r_19l_ .edge-pattern-dotted{stroke-dasharray:2;}#chatgpt-mermaid-_r_19l_ .marker{fill:rgb(175, 175, 175);stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_19l_ .marker.cross{stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_19l_ svg{font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";font-size:16px;}#chatgpt-mermaid-_r_19l_ p{margin:0;}#chatgpt-mermaid-_r_19l_ .label{font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";color:rgb(237, 237, 237);}#chatgpt-mermaid-_r_19l_ .cluster-label text{fill:rgb(237, 237, 237);}#chatgpt-mermaid-_r_19l_ .cluster-label span{color:rgb(237, 237, 237);}#chatgpt-mermaid-_r_19l_ .cluster-label span p{background-color:transparent;}#chatgpt-mermaid-_r_19l_ .label text,#chatgpt-mermaid-_r_19l_ span{fill:rgb(237, 237, 237);color:rgb(237, 237, 237);}#chatgpt-mermaid-_r_19l_ .node rect,#chatgpt-mermaid-_r_19l_ .node circle,#chatgpt-mermaid-_r_19l_ .node ellipse,#chatgpt-mermaid-_r_19l_ .node polygon,#chatgpt-mermaid-_r_19l_ .node path{fill:rgb(9, 23, 44);stroke:rgb(31, 78, 148);stroke-width:1px;}#chatgpt-mermaid-_r_19l_ .rough-node .label text,#chatgpt-mermaid-_r_19l_ .node .label text,#chatgpt-mermaid-_r_19l_ .image-shape .label,#chatgpt-mermaid-_r_19l_ .icon-shape .label{text-anchor:middle;}#chatgpt-mermaid-_r_19l_ .node .katex path{fill:#000;stroke:#000;stroke-width:1px;}#chatgpt-mermaid-_r_19l_ .rough-node .label,#chatgpt-mermaid-_r_19l_ .node .label,#chatgpt-mermaid-_r_19l_ .image-shape .label,#chatgpt-mermaid-_r_19l_ .icon-shape .label{text-align:center;}#chatgpt-mermaid-_r_19l_ .node.clickable{cursor:pointer;}#chatgpt-mermaid-_r_19l_ .root .anchor path{fill:rgb(175, 175, 175)!important;stroke-width:0;stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_19l_ .arrowheadPath{fill:rgb(175, 175, 175);}#chatgpt-mermaid-_r_19l_ .edgePath .path{stroke:rgb(175, 175, 175);stroke-width:1px;}#chatgpt-mermaid-_r_19l_ .flowchart-link{stroke:rgb(175, 175, 175);fill:none;}#chatgpt-mermaid-_r_19l_ .edgeLabel{background-color:rgb(0, 0, 0);text-align:center;}#chatgpt-mermaid-_r_19l_ .edgeLabel p{background-color:rgb(0, 0, 0);}#chatgpt-mermaid-_r_19l_ .edgeLabel rect{opacity:0.5;background-color:rgb(0, 0, 0);fill:rgb(0, 0, 0);}#chatgpt-mermaid-_r_19l_ .labelBkg{background-color:rgba(0, 0, 0, 0.5);}#chatgpt-mermaid-_r_19l_ .cluster rect{fill:rgb(48, 48, 48);stroke:rgba(255, 255, 255, 0.15);stroke-width:1px;}#chatgpt-mermaid-_r_19l_ .cluster text{fill:rgb(237, 237, 237);}#chatgpt-mermaid-_r_19l_ .cluster span{color:rgb(237, 237, 237);}#chatgpt-mermaid-_r_19l_ div.mermaidTooltip{position:absolute;text-align:center;max-width:200px;padding:2px;font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";font-size:12px;background:rgb(48, 48, 48);border:1px solid rgba(255, 255, 255, 0.15);border-radius:2px;pointer-events:none;z-index:100;}#chatgpt-mermaid-_r_19l_ .flowchartTitleText{text-anchor:middle;font-size:18px;fill:rgb(237, 237, 237);}#chatgpt-mermaid-_r_19l_ rect.text{fill:none;stroke-width:0;}#chatgpt-mermaid-_r_19l_ .icon-shape,#chatgpt-mermaid-_r_19l_ .image-shape{background-color:rgb(0, 0, 0);text-align:center;}#chatgpt-mermaid-_r_19l_ .icon-shape p,#chatgpt-mermaid-_r_19l_ .image-shape p{background-color:rgb(0, 0, 0);padding:2px;}#chatgpt-mermaid-_r_19l_ .icon-shape .label rect,#chatgpt-mermaid-_r_19l_ .image-shape .label rect{opacity:0.5;background-color:rgb(0, 0, 0);fill:rgb(0, 0, 0);}#chatgpt-mermaid-_r_19l_ .label-icon{display:inline-block;height:1em;overflow:visible;vertical-align:-0.125em;}#chatgpt-mermaid-_r_19l_ .node .label-icon path{fill:currentColor;stroke:revert;stroke-width:revert;}#chatgpt-mermaid-_r_19l_ .node .neo-node{stroke:rgb(31, 78, 148);}#chatgpt-mermaid-_r_19l_ [data-look="neo"].node rect,#chatgpt-mermaid-_r_19l_ [data-look="neo"].cluster rect,#chatgpt-mermaid-_r_19l_ [data-look="neo"].node polygon{stroke:url(#chatgpt-mermaid-_r_19l_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_19l_ [data-look="neo"].swimlane.cluster rect{filter:none;}#chatgpt-mermaid-_r_19l_ [data-look="neo"].node path{stroke:url(#chatgpt-mermaid-_r_19l_-gradient);stroke-width:1px;}#chatgpt-mermaid-_r_19l_ [data-look="neo"].node .outer-path{filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_19l_ [data-look="neo"].node .neo-line path{stroke:rgb(31, 78, 148);filter:none;}#chatgpt-mermaid-_r_19l_ [data-look="neo"].node circle{stroke:url(#chatgpt-mermaid-_r_19l_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_19l_ [data-look="neo"].node circle .state-start{fill:#000000;}#chatgpt-mermaid-_r_19l_ [data-look="neo"].icon-shape .icon{fill:url(#chatgpt-mermaid-_r_19l_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_19l_ [data-look="neo"].icon-shape .icon-neo path{stroke:url(#chatgpt-mermaid-_r_19l_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_19l_ .node text{font-size:14px;font-weight:600;letter-spacing:normal;fill:rgb(153, 206, 255);}#chatgpt-mermaid-_r_19l_ .edgeLabels text{font-size:13px;font-weight:600;letter-spacing:-0.08px;fill:rgb(153, 206, 255);}#chatgpt-mermaid-_r_19l_ .node tspan[font-weight="normal"],#chatgpt-mermaid-_r_19l_ .edgeLabels tspan[font-weight="normal"]{font-weight:600;}#chatgpt-mermaid-_r_19l_ .edgeLabel .label rect{opacity:1;rx:13px;ry:13px;fill:rgb(0, 14, 26);stroke:rgb(26, 62, 95);stroke-width:1px;}#chatgpt-mermaid-_r_19l_ .node rect,#chatgpt-mermaid-_r_19l_ .node circle,#chatgpt-mermaid-_r_19l_ .node ellipse,#chatgpt-mermaid-_r_19l_ .node polygon,#chatgpt-mermaid-_r_19l_ .node path{fill:rgb(0, 40, 77);stroke:rgba(255, 255, 255, 0.1);stroke-width:1px;}#chatgpt-mermaid-_r_19l_ .node rect{rx:16px;ry:16px;}#chatgpt-mermaid-_r_19l_ .mermaid-decision .label-container{fill:rgb(0, 14, 26);stroke:rgb(26, 62, 95);stroke-dasharray:2,2;}#chatgpt-mermaid-_r_19l_ .edgePaths .flowchart-link{stroke:rgb(175, 175, 175);stroke-width:1px;stroke-linecap:round;stroke-linejoin:round;}#chatgpt-mermaid-_r_19l_ .marker{fill:rgb(175, 175, 175);stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_19l_ :root{--mermaid-font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";}Login requestNormalize identifierApply rate limitFind user and credentialAccount eligible?Reject safelyVerify password or externalcredentialAuthentication successful?Record failureEvaluate lockout policyMFA required?Verify second factorCreate sessionMFA valid?Reject and record failureIssue access and refresh tokensReturn authenticated responseNoYesNoYesYesNoNoYes

### **Detailed requirements**

| ID  | Requirement  |
| ID-LOG-001  | The system shall support login using configured identifiers.  |
| ID-LOG-002  | The system shall normalize the login identifier before lookup.  |
| ID-LOG-003  | The system shall validate account status before granting access.  |
| ID-LOG-004  | The system shall validate credentials using a secure password verification mechanism.  |
| ID-LOG-005  | The system shall not disclose whether an account exists.  |
| ID-LOG-006  | The system shall record unsuccessful login attempts.  |
| ID-LOG-007  | The system shall apply configurable rate limits and lockout policies.  |
| ID-LOG-008  | The system shall require MFA when applicable.  |
| ID-LOG-009  | The system shall create a session after successful authentication.  |
| ID-LOG-010  | The system shall issue an access token and a refresh token.  |
| ID-LOG-011  | The system shall include the minimum necessary identity and authorization claims in the access token.  |
| ID-LOG-012  | The system shall not issue tokens to suspended, deactivated, or locked accounts.  |

## **21.3 Logout workflow**

-
Logout current session.

-
Revoke the session's active refresh tokens.

-
Clear client-side authentication state.

-
Invalidate server-side session state where applicable.

-
Support logout from all devices.

-
Record logout events.

-
Ensure a revoked refresh token cannot obtain another access token.

## **21.4 Refresh-token workflow**

#chatgpt-mermaid-_r_1a2_{font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";font-size:16px;fill:rgb(237, 237, 237);}@keyframes edge-animation-frame{from{stroke-dashoffset:0;}}@keyframes dash{to{stroke-dashoffset:0;}}#chatgpt-mermaid-_r_1a2_ .edge-animation-slow{stroke-dasharray:9,5!important;stroke-dashoffset:900;animation:dash 50s linear infinite;stroke-linecap:round;}#chatgpt-mermaid-_r_1a2_ .edge-animation-fast{stroke-dasharray:9,5!important;stroke-dashoffset:900;animation:dash 20s linear infinite;stroke-linecap:round;}#chatgpt-mermaid-_r_1a2_ .error-icon{fill:rgb(48, 48, 48);}#chatgpt-mermaid-_r_1a2_ .error-text{fill:rgb(237, 237, 237);stroke:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1a2_ .edge-thickness-normal{stroke-width:1px;}#chatgpt-mermaid-_r_1a2_ .edge-thickness-thick{stroke-width:3.5px;}#chatgpt-mermaid-_r_1a2_ .edge-pattern-solid{stroke-dasharray:0;}#chatgpt-mermaid-_r_1a2_ .edge-thickness-invisible{stroke-width:0;fill:none;}#chatgpt-mermaid-_r_1a2_ .edge-pattern-dashed{stroke-dasharray:3;}#chatgpt-mermaid-_r_1a2_ .edge-pattern-dotted{stroke-dasharray:2;}#chatgpt-mermaid-_r_1a2_ .marker{fill:rgb(175, 175, 175);stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_1a2_ .marker.cross{stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_1a2_ svg{font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";font-size:16px;}#chatgpt-mermaid-_r_1a2_ p{margin:0;}#chatgpt-mermaid-_r_1a2_ .label{font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";color:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1a2_ .cluster-label text{fill:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1a2_ .cluster-label span{color:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1a2_ .cluster-label span p{background-color:transparent;}#chatgpt-mermaid-_r_1a2_ .label text,#chatgpt-mermaid-_r_1a2_ span{fill:rgb(237, 237, 237);color:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1a2_ .node rect,#chatgpt-mermaid-_r_1a2_ .node circle,#chatgpt-mermaid-_r_1a2_ .node ellipse,#chatgpt-mermaid-_r_1a2_ .node polygon,#chatgpt-mermaid-_r_1a2_ .node path{fill:rgb(9, 23, 44);stroke:rgb(31, 78, 148);stroke-width:1px;}#chatgpt-mermaid-_r_1a2_ .rough-node .label text,#chatgpt-mermaid-_r_1a2_ .node .label text,#chatgpt-mermaid-_r_1a2_ .image-shape .label,#chatgpt-mermaid-_r_1a2_ .icon-shape .label{text-anchor:middle;}#chatgpt-mermaid-_r_1a2_ .node .katex path{fill:#000;stroke:#000;stroke-width:1px;}#chatgpt-mermaid-_r_1a2_ .rough-node .label,#chatgpt-mermaid-_r_1a2_ .node .label,#chatgpt-mermaid-_r_1a2_ .image-shape .label,#chatgpt-mermaid-_r_1a2_ .icon-shape .label{text-align:center;}#chatgpt-mermaid-_r_1a2_ .node.clickable{cursor:pointer;}#chatgpt-mermaid-_r_1a2_ .root .anchor path{fill:rgb(175, 175, 175)!important;stroke-width:0;stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_1a2_ .arrowheadPath{fill:rgb(175, 175, 175);}#chatgpt-mermaid-_r_1a2_ .edgePath .path{stroke:rgb(175, 175, 175);stroke-width:1px;}#chatgpt-mermaid-_r_1a2_ .flowchart-link{stroke:rgb(175, 175, 175);fill:none;}#chatgpt-mermaid-_r_1a2_ .edgeLabel{background-color:rgb(0, 0, 0);text-align:center;}#chatgpt-mermaid-_r_1a2_ .edgeLabel p{background-color:rgb(0, 0, 0);}#chatgpt-mermaid-_r_1a2_ .edgeLabel rect{opacity:0.5;background-color:rgb(0, 0, 0);fill:rgb(0, 0, 0);}#chatgpt-mermaid-_r_1a2_ .labelBkg{background-color:rgba(0, 0, 0, 0.5);}#chatgpt-mermaid-_r_1a2_ .cluster rect{fill:rgb(48, 48, 48);stroke:rgba(255, 255, 255, 0.15);stroke-width:1px;}#chatgpt-mermaid-_r_1a2_ .cluster text{fill:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1a2_ .cluster span{color:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1a2_ div.mermaidTooltip{position:absolute;text-align:center;max-width:200px;padding:2px;font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";font-size:12px;background:rgb(48, 48, 48);border:1px solid rgba(255, 255, 255, 0.15);border-radius:2px;pointer-events:none;z-index:100;}#chatgpt-mermaid-_r_1a2_ .flowchartTitleText{text-anchor:middle;font-size:18px;fill:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1a2_ rect.text{fill:none;stroke-width:0;}#chatgpt-mermaid-_r_1a2_ .icon-shape,#chatgpt-mermaid-_r_1a2_ .image-shape{background-color:rgb(0, 0, 0);text-align:center;}#chatgpt-mermaid-_r_1a2_ .icon-shape p,#chatgpt-mermaid-_r_1a2_ .image-shape p{background-color:rgb(0, 0, 0);padding:2px;}#chatgpt-mermaid-_r_1a2_ .icon-shape .label rect,#chatgpt-mermaid-_r_1a2_ .image-shape .label rect{opacity:0.5;background-color:rgb(0, 0, 0);fill:rgb(0, 0, 0);}#chatgpt-mermaid-_r_1a2_ .label-icon{display:inline-block;height:1em;overflow:visible;vertical-align:-0.125em;}#chatgpt-mermaid-_r_1a2_ .node .label-icon path{fill:currentColor;stroke:revert;stroke-width:revert;}#chatgpt-mermaid-_r_1a2_ .node .neo-node{stroke:rgb(31, 78, 148);}#chatgpt-mermaid-_r_1a2_ [data-look="neo"].node rect,#chatgpt-mermaid-_r_1a2_ [data-look="neo"].cluster rect,#chatgpt-mermaid-_r_1a2_ [data-look="neo"].node polygon{stroke:url(#chatgpt-mermaid-_r_1a2_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_1a2_ [data-look="neo"].swimlane.cluster rect{filter:none;}#chatgpt-mermaid-_r_1a2_ [data-look="neo"].node path{stroke:url(#chatgpt-mermaid-_r_1a2_-gradient);stroke-width:1px;}#chatgpt-mermaid-_r_1a2_ [data-look="neo"].node .outer-path{filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_1a2_ [data-look="neo"].node .neo-line path{stroke:rgb(31, 78, 148);filter:none;}#chatgpt-mermaid-_r_1a2_ [data-look="neo"].node circle{stroke:url(#chatgpt-mermaid-_r_1a2_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_1a2_ [data-look="neo"].node circle .state-start{fill:#000000;}#chatgpt-mermaid-_r_1a2_ [data-look="neo"].icon-shape .icon{fill:url(#chatgpt-mermaid-_r_1a2_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_1a2_ [data-look="neo"].icon-shape .icon-neo path{stroke:url(#chatgpt-mermaid-_r_1a2_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_1a2_ .node text{font-size:14px;font-weight:600;letter-spacing:normal;fill:rgb(153, 206, 255);}#chatgpt-mermaid-_r_1a2_ .edgeLabels text{font-size:13px;font-weight:600;letter-spacing:-0.08px;fill:rgb(153, 206, 255);}#chatgpt-mermaid-_r_1a2_ .node tspan[font-weight="normal"],#chatgpt-mermaid-_r_1a2_ .edgeLabels tspan[font-weight="normal"]{font-weight:600;}#chatgpt-mermaid-_r_1a2_ .edgeLabel .label rect{opacity:1;rx:13px;ry:13px;fill:rgb(0, 14, 26);stroke:rgb(26, 62, 95);stroke-width:1px;}#chatgpt-mermaid-_r_1a2_ .node rect,#chatgpt-mermaid-_r_1a2_ .node circle,#chatgpt-mermaid-_r_1a2_ .node ellipse,#chatgpt-mermaid-_r_1a2_ .node polygon,#chatgpt-mermaid-_r_1a2_ .node path{fill:rgb(0, 40, 77);stroke:rgba(255, 255, 255, 0.1);stroke-width:1px;}#chatgpt-mermaid-_r_1a2_ .node rect{rx:16px;ry:16px;}#chatgpt-mermaid-_r_1a2_ .mermaid-decision .label-container{fill:rgb(0, 14, 26);stroke:rgb(26, 62, 95);stroke-dasharray:2,2;}#chatgpt-mermaid-_r_1a2_ .edgePaths .flowchart-link{stroke:rgb(175, 175, 175);stroke-width:1px;stroke-linecap:round;stroke-linejoin:round;}#chatgpt-mermaid-_r_1a2_ .marker{fill:rgb(175, 175, 175);stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_1a2_ :root{--mermaid-font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";}Refresh requestHash supplied tokenFind stored tokenValid and unexpired?Reject refreshSession and account active?Revoke old refresh tokenCreate replacement tokenIssue new access tokenReturn new token pairNoYesNoYes

Requirements:

-
Refresh tokens must rotate.

-
Token reuse must be detected.

-
A token from a revoked session must be rejected.

-
Token expiry must be enforced server-side.

-
Refresh operations must be atomic to avoid multiple successful rotations of the same token.

## **21.5 Password reset workflow**

#chatgpt-mermaid-_r_1a3_{font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";font-size:16px;fill:rgb(237, 237, 237);}@keyframes edge-animation-frame{from{stroke-dashoffset:0;}}@keyframes dash{to{stroke-dashoffset:0;}}#chatgpt-mermaid-_r_1a3_ .edge-animation-slow{stroke-dasharray:9,5!important;stroke-dashoffset:900;animation:dash 50s linear infinite;stroke-linecap:round;}#chatgpt-mermaid-_r_1a3_ .edge-animation-fast{stroke-dasharray:9,5!important;stroke-dashoffset:900;animation:dash 20s linear infinite;stroke-linecap:round;}#chatgpt-mermaid-_r_1a3_ .error-icon{fill:rgb(48, 48, 48);}#chatgpt-mermaid-_r_1a3_ .error-text{fill:rgb(237, 237, 237);stroke:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1a3_ .edge-thickness-normal{stroke-width:1px;}#chatgpt-mermaid-_r_1a3_ .edge-thickness-thick{stroke-width:3.5px;}#chatgpt-mermaid-_r_1a3_ .edge-pattern-solid{stroke-dasharray:0;}#chatgpt-mermaid-_r_1a3_ .edge-thickness-invisible{stroke-width:0;fill:none;}#chatgpt-mermaid-_r_1a3_ .edge-pattern-dashed{stroke-dasharray:3;}#chatgpt-mermaid-_r_1a3_ .edge-pattern-dotted{stroke-dasharray:2;}#chatgpt-mermaid-_r_1a3_ .marker{fill:rgb(175, 175, 175);stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_1a3_ .marker.cross{stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_1a3_ svg{font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";font-size:16px;}#chatgpt-mermaid-_r_1a3_ p{margin:0;}#chatgpt-mermaid-_r_1a3_ .label{font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";color:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1a3_ .cluster-label text{fill:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1a3_ .cluster-label span{color:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1a3_ .cluster-label span p{background-color:transparent;}#chatgpt-mermaid-_r_1a3_ .label text,#chatgpt-mermaid-_r_1a3_ span{fill:rgb(237, 237, 237);color:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1a3_ .node rect,#chatgpt-mermaid-_r_1a3_ .node circle,#chatgpt-mermaid-_r_1a3_ .node ellipse,#chatgpt-mermaid-_r_1a3_ .node polygon,#chatgpt-mermaid-_r_1a3_ .node path{fill:rgb(9, 23, 44);stroke:rgb(31, 78, 148);stroke-width:1px;}#chatgpt-mermaid-_r_1a3_ .rough-node .label text,#chatgpt-mermaid-_r_1a3_ .node .label text,#chatgpt-mermaid-_r_1a3_ .image-shape .label,#chatgpt-mermaid-_r_1a3_ .icon-shape .label{text-anchor:middle;}#chatgpt-mermaid-_r_1a3_ .node .katex path{fill:#000;stroke:#000;stroke-width:1px;}#chatgpt-mermaid-_r_1a3_ .rough-node .label,#chatgpt-mermaid-_r_1a3_ .node .label,#chatgpt-mermaid-_r_1a3_ .image-shape .label,#chatgpt-mermaid-_r_1a3_ .icon-shape .label{text-align:center;}#chatgpt-mermaid-_r_1a3_ .node.clickable{cursor:pointer;}#chatgpt-mermaid-_r_1a3_ .root .anchor path{fill:rgb(175, 175, 175)!important;stroke-width:0;stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_1a3_ .arrowheadPath{fill:rgb(175, 175, 175);}#chatgpt-mermaid-_r_1a3_ .edgePath .path{stroke:rgb(175, 175, 175);stroke-width:1px;}#chatgpt-mermaid-_r_1a3_ .flowchart-link{stroke:rgb(175, 175, 175);fill:none;}#chatgpt-mermaid-_r_1a3_ .edgeLabel{background-color:rgb(0, 0, 0);text-align:center;}#chatgpt-mermaid-_r_1a3_ .edgeLabel p{background-color:rgb(0, 0, 0);}#chatgpt-mermaid-_r_1a3_ .edgeLabel rect{opacity:0.5;background-color:rgb(0, 0, 0);fill:rgb(0, 0, 0);}#chatgpt-mermaid-_r_1a3_ .labelBkg{background-color:rgba(0, 0, 0, 0.5);}#chatgpt-mermaid-_r_1a3_ .cluster rect{fill:rgb(48, 48, 48);stroke:rgba(255, 255, 255, 0.15);stroke-width:1px;}#chatgpt-mermaid-_r_1a3_ .cluster text{fill:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1a3_ .cluster span{color:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1a3_ div.mermaidTooltip{position:absolute;text-align:center;max-width:200px;padding:2px;font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";font-size:12px;background:rgb(48, 48, 48);border:1px solid rgba(255, 255, 255, 0.15);border-radius:2px;pointer-events:none;z-index:100;}#chatgpt-mermaid-_r_1a3_ .flowchartTitleText{text-anchor:middle;font-size:18px;fill:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1a3_ rect.text{fill:none;stroke-width:0;}#chatgpt-mermaid-_r_1a3_ .icon-shape,#chatgpt-mermaid-_r_1a3_ .image-shape{background-color:rgb(0, 0, 0);text-align:center;}#chatgpt-mermaid-_r_1a3_ .icon-shape p,#chatgpt-mermaid-_r_1a3_ .image-shape p{background-color:rgb(0, 0, 0);padding:2px;}#chatgpt-mermaid-_r_1a3_ .icon-shape .label rect,#chatgpt-mermaid-_r_1a3_ .image-shape .label rect{opacity:0.5;background-color:rgb(0, 0, 0);fill:rgb(0, 0, 0);}#chatgpt-mermaid-_r_1a3_ .label-icon{display:inline-block;height:1em;overflow:visible;vertical-align:-0.125em;}#chatgpt-mermaid-_r_1a3_ .node .label-icon path{fill:currentColor;stroke:revert;stroke-width:revert;}#chatgpt-mermaid-_r_1a3_ .node .neo-node{stroke:rgb(31, 78, 148);}#chatgpt-mermaid-_r_1a3_ [data-look="neo"].node rect,#chatgpt-mermaid-_r_1a3_ [data-look="neo"].cluster rect,#chatgpt-mermaid-_r_1a3_ [data-look="neo"].node polygon{stroke:url(#chatgpt-mermaid-_r_1a3_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_1a3_ [data-look="neo"].swimlane.cluster rect{filter:none;}#chatgpt-mermaid-_r_1a3_ [data-look="neo"].node path{stroke:url(#chatgpt-mermaid-_r_1a3_-gradient);stroke-width:1px;}#chatgpt-mermaid-_r_1a3_ [data-look="neo"].node .outer-path{filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_1a3_ [data-look="neo"].node .neo-line path{stroke:rgb(31, 78, 148);filter:none;}#chatgpt-mermaid-_r_1a3_ [data-look="neo"].node circle{stroke:url(#chatgpt-mermaid-_r_1a3_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_1a3_ [data-look="neo"].node circle .state-start{fill:#000000;}#chatgpt-mermaid-_r_1a3_ [data-look="neo"].icon-shape .icon{fill:url(#chatgpt-mermaid-_r_1a3_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_1a3_ [data-look="neo"].icon-shape .icon-neo path{stroke:url(#chatgpt-mermaid-_r_1a3_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_1a3_ .node text{font-size:14px;font-weight:600;letter-spacing:normal;fill:rgb(153, 206, 255);}#chatgpt-mermaid-_r_1a3_ .edgeLabels text{font-size:13px;font-weight:600;letter-spacing:-0.08px;fill:rgb(153, 206, 255);}#chatgpt-mermaid-_r_1a3_ .node tspan[font-weight="normal"],#chatgpt-mermaid-_r_1a3_ .edgeLabels tspan[font-weight="normal"]{font-weight:600;}#chatgpt-mermaid-_r_1a3_ .edgeLabel .label rect{opacity:1;rx:13px;ry:13px;fill:rgb(0, 14, 26);stroke:rgb(26, 62, 95);stroke-width:1px;}#chatgpt-mermaid-_r_1a3_ .node rect,#chatgpt-mermaid-_r_1a3_ .node circle,#chatgpt-mermaid-_r_1a3_ .node ellipse,#chatgpt-mermaid-_r_1a3_ .node polygon,#chatgpt-mermaid-_r_1a3_ .node path{fill:rgb(0, 40, 77);stroke:rgba(255, 255, 255, 0.1);stroke-width:1px;}#chatgpt-mermaid-_r_1a3_ .node rect{rx:16px;ry:16px;}#chatgpt-mermaid-_r_1a3_ .mermaid-decision .label-container{fill:rgb(0, 14, 26);stroke:rgb(26, 62, 95);stroke-dasharray:2,2;}#chatgpt-mermaid-_r_1a3_ .edgePaths .flowchart-link{stroke:rgb(175, 175, 175);stroke-width:1px;stroke-linecap:round;stroke-linejoin:round;}#chatgpt-mermaid-_r_1a3_ .marker{fill:rgb(175, 175, 175);stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_1a3_ :root{--mermaid-font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";}Forgot passwordEnter registered identifierReturn generic responseSend challenge if accountexistsVerify challengeValid?RejectAccept new passwordValidate password policyUpdate password hashRevoke sessions as requiredRecord audit eventNoYes

Requirements:

-
A password-reset request must not disclose whether an account exists.

-
Reset challenges must be time-limited and single-use.

-
The new password must meet configured policy.

-
The old password must never be returned or retrievable.

-
The user should receive a security notification after successful reset.

-
The system must revoke existing sessions according to the security policy.

## **21.6 Contact update workflow**

-
User requests a new email or phone.

-
System checks normalized identifier uniqueness.

-
System creates a new unverified contact.

-
System sends a verification challenge.

-
User proves ownership.

-
System marks the new contact verified.

-
System updates the primary-contact assignment if requested.

-
System records the change and notifies the previous contact where appropriate.

The old verified contact should not be removed before the new contact is verified if doing so would leave the account without a valid recovery/login method.

## **21.7 Role and permission management**

Administrators must be able to:

-
Create a custom role.

-
Edit role name and description.

-
Activate/deactivate a role.

-
Assign permissions to a role.

-
Remove permissions from a role.

-
Assign roles to users.

-
Revoke roles from users.

-
Set tenant/branch scope.

-
Set optional role expiry.

-
View effective permissions for a user.

-
Review the audit history of role and permission changes.

Restrictions:

-
Only authorized administrators may modify roles.

-
A tenant administrator may only manage roles and users within their tenant.

-
A branch administrator may only manage users within their branch, subject to delegated authority.

-
Platform-level permissions must not be assignable by tenant administrators.

-
A user must not be able to grant themselves additional privileges.

## **21.8 Authorization evaluation**

Every protected request must be evaluated using:

```
Authenticated User
       │
       ▼
Account Status
       │
       ▼
Valid Session / Token
       │
       ▼
Requested Tenant Context
       │
       ▼
User Tenant/Branch Access
       │
       ▼
Role Assignments
       │
       ▼
Effective Permissions
       │
       ▼
Resource Ownership / Business Policy
       │
       ▼
ALLOW or DENY
```

**Example:** A matchmaker may have permission to view member profiles, but this does not mean they can view every member across every bureau.

Authorization must consider both permission and resource scope.

## **21.9 Account status lifecycle**

#chatgpt-mermaid-_r_1ak_{font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";font-size:16px;fill:rgb(237, 237, 237);}@keyframes edge-animation-frame{from{stroke-dashoffset:0;}}@keyframes dash{to{stroke-dashoffset:0;}}#chatgpt-mermaid-_r_1ak_ .edge-animation-slow{stroke-dasharray:9,5!important;stroke-dashoffset:900;animation:dash 50s linear infinite;stroke-linecap:round;}#chatgpt-mermaid-_r_1ak_ .edge-animation-fast{stroke-dasharray:9,5!important;stroke-dashoffset:900;animation:dash 20s linear infinite;stroke-linecap:round;}#chatgpt-mermaid-_r_1ak_ .error-icon{fill:rgb(48, 48, 48);}#chatgpt-mermaid-_r_1ak_ .error-text{fill:rgb(237, 237, 237);stroke:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1ak_ .edge-thickness-normal{stroke-width:1px;}#chatgpt-mermaid-_r_1ak_ .edge-thickness-thick{stroke-width:3.5px;}#chatgpt-mermaid-_r_1ak_ .edge-pattern-solid{stroke-dasharray:0;}#chatgpt-mermaid-_r_1ak_ .edge-thickness-invisible{stroke-width:0;fill:none;}#chatgpt-mermaid-_r_1ak_ .edge-pattern-dashed{stroke-dasharray:3;}#chatgpt-mermaid-_r_1ak_ .edge-pattern-dotted{stroke-dasharray:2;}#chatgpt-mermaid-_r_1ak_ .marker{fill:rgb(175, 175, 175);stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_1ak_ .marker.cross{stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_1ak_ svg{font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";font-size:16px;}#chatgpt-mermaid-_r_1ak_ p{margin:0;}#chatgpt-mermaid-_r_1ak_ defs [id$="-barbEnd"]{fill:rgb(175, 175, 175);stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_1ak_ g.stateGroup text{fill:rgb(31, 78, 148);stroke:none;font-size:10px;}#chatgpt-mermaid-_r_1ak_ g.stateGroup text{fill:rgb(237, 237, 237);stroke:none;font-size:10px;}#chatgpt-mermaid-_r_1ak_ g.stateGroup .state-title{font-weight:bolder;fill:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1ak_ g.stateGroup rect{fill:rgb(9, 23, 44);stroke:rgb(31, 78, 148);}#chatgpt-mermaid-_r_1ak_ g.stateGroup line{stroke:rgb(175, 175, 175);stroke-width:1;}#chatgpt-mermaid-_r_1ak_ .transition{stroke:rgb(175, 175, 175);stroke-width:1;fill:none;}#chatgpt-mermaid-_r_1ak_ .stateGroup .composit{fill:transparent;border-bottom:1px;}#chatgpt-mermaid-_r_1ak_ .stateGroup .alt-composit{fill:#e0e0e0;border-bottom:1px;}#chatgpt-mermaid-_r_1ak_ .state-note{stroke:rgb(58, 132, 63);fill:rgb(48, 48, 48);}#chatgpt-mermaid-_r_1ak_ .state-note text{fill:rgb(237, 237, 237);stroke:none;font-size:10px;}#chatgpt-mermaid-_r_1ak_ .stateLabel .box{stroke:none;stroke-width:0;fill:rgb(9, 23, 44);opacity:0.5;}#chatgpt-mermaid-_r_1ak_ .edgeLabel .label rect{fill:rgb(9, 23, 44);opacity:0.5;}#chatgpt-mermaid-_r_1ak_ .edgeLabel{background-color:rgb(0, 0, 0);text-align:center;}#chatgpt-mermaid-_r_1ak_ .edgeLabel p{background-color:rgb(0, 0, 0);}#chatgpt-mermaid-_r_1ak_ .edgeLabel rect{opacity:0.5;background-color:rgb(0, 0, 0);fill:rgb(0, 0, 0);}#chatgpt-mermaid-_r_1ak_ .edgeLabel .label text{fill:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1ak_ .label div .edgeLabel{color:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1ak_ .stateLabel text{fill:rgb(237, 237, 237);font-size:10px;font-weight:bold;}#chatgpt-mermaid-_r_1ak_ .node circle.state-start{fill:rgb(175, 175, 175);stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_1ak_ .node .fork-join{fill:rgb(175, 175, 175);stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_1ak_ .node circle.state-end{fill:rgb(31, 78, 148);stroke:transparent;stroke-width:1.5;}#chatgpt-mermaid-_r_1ak_ .end-state-inner{fill:transparent;stroke-width:1.5;}#chatgpt-mermaid-_r_1ak_ .node rect{fill:rgb(9, 23, 44);stroke:rgb(31, 78, 148);stroke-width:1px;}#chatgpt-mermaid-_r_1ak_ .node polygon{fill:rgb(9, 23, 44);stroke:rgb(31, 78, 148);stroke-width:1px;}#chatgpt-mermaid-_r_1ak_ [id$="-barbEnd"]{fill:rgb(175, 175, 175);}#chatgpt-mermaid-_r_1ak_ .statediagram-cluster rect{fill:rgb(9, 23, 44);stroke:rgb(31, 78, 148);stroke-width:1px;}#chatgpt-mermaid-_r_1ak_ .cluster-label,#chatgpt-mermaid-_r_1ak_ .nodeLabel{color:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1ak_ .statediagram-cluster rect.outer{rx:5px;ry:5px;}#chatgpt-mermaid-_r_1ak_ .statediagram-state .divider{stroke:rgb(31, 78, 148);}#chatgpt-mermaid-_r_1ak_ .statediagram-state .title-state{rx:5px;ry:5px;}#chatgpt-mermaid-_r_1ak_ .statediagram-cluster.statediagram-cluster .inner{fill:transparent;}#chatgpt-mermaid-_r_1ak_ .statediagram-cluster.statediagram-cluster-alt .inner{fill:rgb(48, 48, 48);}#chatgpt-mermaid-_r_1ak_ .statediagram-cluster .inner{rx:0;ry:0;}#chatgpt-mermaid-_r_1ak_ .statediagram-state rect.basic{rx:5px;ry:5px;}#chatgpt-mermaid-_r_1ak_ .statediagram-state rect.divider{stroke-dasharray:10,10;fill:rgb(48, 48, 48);}#chatgpt-mermaid-_r_1ak_ .note-edge{stroke-dasharray:5;}#chatgpt-mermaid-_r_1ak_ .statediagram-note rect{fill:rgb(48, 48, 48);stroke:rgb(58, 132, 63);stroke-width:1px;rx:0;ry:0;}#chatgpt-mermaid-_r_1ak_ .statediagram-note rect{fill:rgb(48, 48, 48);stroke:rgb(58, 132, 63);stroke-width:1px;rx:0;ry:0;}#chatgpt-mermaid-_r_1ak_ .statediagram-note text{fill:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1ak_ .statediagram-note .nodeLabel{color:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1ak_ .statediagram .edgeLabel{color:red;}#chatgpt-mermaid-_r_1ak_ [id$="-dependencyStart"],#chatgpt-mermaid-_r_1ak_ [id$="-dependencyEnd"]{fill:rgb(175, 175, 175);stroke:rgb(175, 175, 175);stroke-width:1;}#chatgpt-mermaid-_r_1ak_ .statediagramTitleText{text-anchor:middle;font-size:18px;fill:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1ak_ [data-look="neo"].statediagram-cluster rect{fill:rgb(9, 23, 44);stroke:url(#chatgpt-mermaid-_r_1ak_-gradient);stroke-width:1;}#chatgpt-mermaid-_r_1ak_ [data-look="neo"].statediagram-cluster rect.outer{rx:5px;ry:5px;filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_1ak_ .node .neo-node{stroke:rgb(31, 78, 148);}#chatgpt-mermaid-_r_1ak_ [data-look="neo"].node rect,#chatgpt-mermaid-_r_1ak_ [data-look="neo"].cluster rect,#chatgpt-mermaid-_r_1ak_ [data-look="neo"].node polygon{stroke:url(#chatgpt-mermaid-_r_1ak_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_1ak_ [data-look="neo"].swimlane.cluster rect{filter:none;}#chatgpt-mermaid-_r_1ak_ [data-look="neo"].node path{stroke:url(#chatgpt-mermaid-_r_1ak_-gradient);stroke-width:1px;}#chatgpt-mermaid-_r_1ak_ [data-look="neo"].node .outer-path{filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_1ak_ [data-look="neo"].node .neo-line path{stroke:rgb(31, 78, 148);filter:none;}#chatgpt-mermaid-_r_1ak_ [data-look="neo"].node circle{stroke:url(#chatgpt-mermaid-_r_1ak_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_1ak_ [data-look="neo"].node circle .state-start{fill:#000000;}#chatgpt-mermaid-_r_1ak_ [data-look="neo"].icon-shape .icon{fill:url(#chatgpt-mermaid-_r_1ak_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_1ak_ [data-look="neo"].icon-shape .icon-neo path{stroke:url(#chatgpt-mermaid-_r_1ak_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_1ak_ :root{--mermaid-font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";}RegisteredActiveDeactivatedLockedSuspendedPendingDeletionRegistration requirementsmetRegistration abandoned /policySecurity lockoutLock expired or authorizedunlockAuthorized suspensionAuthorized reinstatementUser or authorized actionApproved reactivationDeletion requestRetention and erasureworkflow completed

Rules:

-
Every state transition must be validated by the backend.

-
Every transition must record actor, timestamp, reason, and previous/new state.

-
Not all transitions are available to all actors.

-
Account suspension and account deactivation must have different meanings.

-
A pending deletion request must not be treated as an ordinary deactivation.

# **22. Security and non-functional requirements**

| ID  | Requirement  | Priority  |
| ID-SEC-001  | Passwords must be stored using a secure password hashing mechanism.  | P0  |
| ID-SEC-002  | Refresh tokens must be stored as hashes.  | P0  |
| ID-SEC-003  | Access tokens must be signed and validated using approved algorithms.  | P0  |
| ID-SEC-004  | Authentication endpoints must use HTTPS.  | P0  |
| ID-SEC-005  | Login and OTP endpoints must have rate limiting.  | P0  |
| ID-SEC-006  | Sensitive authentication values must never be logged.  | P0  |
| ID-SEC-007  | Authorization must be enforced on the backend.  | P0  |
| ID-SEC-008  | Tenant and branch scope must be enforced server-side.  | P0  |
| ID-SEC-009  | Security-sensitive changes must be auditable.  | P0  |
| ID-SEC-010  | MFA must be supported.  | P1  |
| ID-SEC-011  | Users must be able to view and revoke their sessions.  | P1  |
| ID-SEC-012  | Suspicious login patterns must be detectable.  | P1  |
| ID-SEC-013  | Authentication endpoints must return safe error messages.  | P0  |
| ID-SEC-014  | Authentication and authorization events must be observable.  | P1  |

### **Recommended initial security configuration**

These are proposed starting values, not fixed business requirements. They should be reviewed against the deployment's threat model and user experience.

| Setting  | Proposed starting value  |
| Access token lifetime  | 10-15 minutes  |
| Refresh token lifetime  | 7-30 days, policy-dependent  |
| OTP lifetime  | 5 minutes  |
| OTP verification attempts  | 5  |
| Password reset challenge lifetime  | 15 minutes  |
| Failed login threshold  | 5 attempts  |
| Temporary lockout  | 15 minutes  |
| Concurrent sessions  | Configurable; initial default 5  |
| MFA  | Required for privileged accounts  |
| Password minimum length  | 12 characters as a starting policy  |
| Password storage  | http://ASP.NET  Core Identity password hasher  |
Do not rely on password complexity rules alone. Use breached-password screening where feasible, rate limiting, MFA for privileged accounts, and secure account recovery.

# **23. API requirements**

The Identity module should expose versioned REST APIs.

Base path:

```
/api/v1/identity
```


## **23.1 Authentication APIs**

| Method  | Endpoint  | Purpose  | Access  |
| POST  | /register  | Create account  | Public  |
| POST  | /verify-email  | Verify email  | Public challenge  |
| POST  | /verify-phone  | Verify phone  | Public challenge  |
| POST  | /resend-verification  | Resend challenge  | Public, rate-limited  |
| POST  | /login  | Authenticate  | Public, rate-limited  |
| POST  | /refresh  | Refresh tokens  | Refresh-token holder  |
| POST  | /logout  | Logout current session  | Authenticated  |
| POST  | /logout-all  | Revoke all sessions  | Authenticated  |
| POST  | /forgot-password  | Start password recovery  | Public, rate-limited  |
| POST  | /reset-password  | Complete password reset  | Valid challenge  |
| POST  | /change-password  | Change password  | Authenticated  |
| POST  | /change-contact  | Start contact update  | Authenticated  |
| POST  | /verify-new-contact  | Verify new contact  | Authenticated challenge  |

## **23.2 User APIs**

| Method  | Endpoint  | Purpose  |
| GET  | /users/me  | Get current account  |
| PATCH  | /users/me  | Update permitted account fields  |
| GET  | /users/me/contacts  | List own contacts  |
| POST  | /users/me/contacts  | Add contact  |
| PATCH  | /users/me/contacts/{id}  | Update permitted contact fields  |
| DELETE  | /users/me/contacts/{id}  | Deactivate contact  |
| GET  | /users/me/sessions  | List own sessions  |
| DELETE  | /users/me/sessions/{id}  | Revoke own session  |
Administrative APIs:

| Method  | Endpoint  | Permission  |
| GET  | /users  | IDENTITY.USER.VIEW  |
| GET  | /users/{id}  | IDENTITY.USER.VIEW  |
| POST  | /users  | IDENTITY.USER.CREATE  |
| PATCH  | /users/{id}  | IDENTITY.USER.UPDATE  |
| POST  | /users/{id}/suspend  | IDENTITY.USER.SUSPEND  |
| POST  | /users/{id}/reactivate  | IDENTITY.USER.REACTIVATE  |
| POST  | /users/{id}/unlock  | IDENTITY.USER.UNLOCK  |
| GET  | /users/{id}/sessions  | IDENTITY.SESSION.VIEW_ANY  |
| DELETE  | /users/{id}/sessions/{sessionId}  | IDENTITY.SESSION.REVOKE_ANY  |

## **23.3 Role and permission APIs**

| Method  | Endpoint  | Purpose  |
| GET  | /roles  | List roles  |
| POST  | /roles  | Create role  |
| GET  | /roles/{id}  | Role details  |
| PATCH  | /roles/{id}  | Update role  |
| POST  | /roles/{id}/permissions  | Assign permissions  |
| DELETE  | /roles/{id}/permissions/{permissionId}  | Remove permission  |
| GET  | /permissions  | List permissions  |
| GET  | /users/{id}/roles  | User role assignments  |
| POST  | /users/{id}/roles  | Assign role  |
| DELETE  | /users/{id}/roles/{assignmentId}  | Revoke role  |
| GET  | /users/{id}/effective-permissions  | Resolve effective permissions  |
Every API must have:

-
Request DTO.

-
Response DTO.

-
Server-side validation.

-
Authorization policy.

-
Error contract.

-
Audit behavior where appropriate.

-
Unit and integration tests.

-
OpenAPI documentation.

# **24. Frontend requirements - React + TypeScript**

The Identity brick must provide two separate frontend experiences:

-
Public authentication experience for members and staff.

-
Administrative Identity Management experience for authorized administrators.

Recommended implementation:

-
React + TypeScript

-
React Router

-
React Query (TanStack Query)

-
React Hook Form

-
Zod validation

-
Existing project component library

-
Centralized authentication and authorization handling

## **24.1 Frontend module structure**

```
01.Identity
│
├── Authentication
│   ├── Register
│   ├── Login
│   ├── VerifyEmail
│   ├── VerifyPhone
│   ├── ForgotPassword
│   ├── ResetPassword
│   ├── ChangePassword
│   └── Mfa
│
├── Account
│   ├── MyAccount
│   ├── ContactInformation
│   ├── SecuritySettings
│   └── ActiveSessions
│
├── UserManagement
│   ├── UserList
│   ├── UserDetails
│   ├── CreateUser
│   ├── EditUser
│   └── UserStatus
│
├── RoleManagement
│   ├── RoleList
│   ├── RoleDetails
│   ├── CreateRole
│   ├── EditRole
│   └── RolePermissions
│
├── PermissionManagement
│   ├── PermissionList
│   └── PermissionDetails
│
├── UserAccessManagement
│   ├── UserRoles
│   ├── TenantAccess
│   └── EffectivePermissions
│
└── Shared
    ├── AuthProvider
    ├── ProtectedRoute
    ├── PermissionGuard
    ├── SessionProvider
    └── IdentityApi
```


## **24.2 Public authentication screens**

Your Guide to Setting Up an AI Receptionist - http://NextClient.ai

**Screen 01 - Registration**

Fields:

-
Display name

-
Email or mobile number

-
Country calling code, when phone is used

-
Password

-
Confirm password

-
Terms and privacy consent

Actions: Register, Sign in.

How it works? | Laravel Multi Hospital Management System | InfyOm

**Screen 02 - Login**

Fields:

-
Email/mobile/username

-
Password

-
Remember device, if supported

Actions: Login, Forgot password, Register, External login if enabled.

Suspicious Login Verification - User Guide

**Screen 03 - Verification**

Fields:

-
OTP or verification code

-
Masked destination

Actions: Verify, Resend code, Change destination where allowed.

Confirm Button on Reset Password link now working - Need help - Bubble Forum

**Screen 04 - Password recovery**

Fields:

-
Registered identifier

-
Verification challenge

-
New password

-
Confirm password

Actions: Request reset, Verify, Reset password.

### **Registration form validation**

| Field  | Validation  | Error message  |
| Display name  | Optional or required according to registration policy  | Enter a valid display name  |
| Email  | Valid email format  | Enter a valid email  |
| Phone  | Valid number for selected country  | Enter a valid phone number  |
| Password  | Configured password policy  | Password does not meet requirements  |
| Confirm password  | Must match password  | Passwords do not match  |
| Terms consent  | Required when terms acceptance is mandatory  | Please accept the terms  |
The frontend should validate immediately for usability, but the backend remains authoritative.

## **24.3 Account screens**

| Screen  | Requirements  |
| My Account  | Display name, account identifier, account status, registration date  |
| Contact Information  | List email and phone contacts, primary contact, verification status  |
| Add Contact  | Add new email or phone and start verification  |
| Security Settings  | Password change, MFA settings, security information  |
| Active Sessions  | Show device, browser, last activity, creation date  |
| Session Details  | Revoke an individual session  |
| Logout All Devices  | Revoke all active sessions after confirmation  |

### **Active Sessions screen**

Example:

| Device  | Last active  | Status  | Action  |
| Windows / Edge  | Today  | Active  | Revoke  |
| Android / Chrome  | Yesterday  | Active  | Revoke  |
| Other browser  | 5 days ago  | Active  | Revoke  |
The current session must be clearly identified.

## **24.4 User management screens**

### **User list**

Columns:

-
User ID / Public ID

-
Display name

-
Primary email

-
Primary phone

-
Account status

-
Email verified

-
Phone verified

-
MFA enabled

-
Last login

-
Created date

-
Actions

Required functionality:

-
Pagination.

-
Sorting.

-
Search by name, email, phone, and public identifier.

-
Filtering by account status.

-
Filtering by verification state.

-
Filtering by MFA status.

-
Tenant/branch filtering, according to administrator scope.

-
Export only when authorized.

-
No password or token fields in list responses.

### **User details**

Tabs:

```
User Details
   ├── Overview
   ├── Contacts
   ├── Roles & Permissions
   ├── Tenant Access
   ├── Sessions
   ├── Login History
   └── Audit History
```

Actions must be permission-controlled:

-
Edit user.

-
Suspend.

-
Reactivate.

-
Unlock.

-
Revoke sessions.

-
Assign role.

-
Remove role.

Every sensitive action must have a confirmation step and capture a reason where appropriate.

## **24.5 Role management screens**

### **Role list**

| Column  | Description  |
| Role name  | Display name  |
| Role code  | Unique identifier  |
| Scope  | Platform/Tenant/Branch/User  |
| Permission count  | Number of assigned permissions  |
| Status  | Active/Inactive  |
| System role  | Yes/No  |
| Actions  | View/Edit  |

### **Role editor**

Fields:

-
Role name.

-
Role code.

-
Description.

-
Scope type.

-
Active status.

Permission assignment should use a grouped tree or categorized checklist.

Example:

```
Identity
  [ ] User View
  [ ] User Create
  [ ] User Update
  [ ] User Suspend

Member
  [ ] Member View
  [ ] Member Create
  [ ] Member Update

Profile
  [ ] Profile View
  [ ] Profile Update

Payment
  [ ] Payment View
  [ ] Refund Approve

CRM
  [ ] Lead View
  [ ] Lead Create
  [ ] Follow-up Create
```

Requirements:

-
Group by module.

-
Search permissions.

-
Select/deselect individual permissions.

-
Display permission descriptions.

-
Warn about high-privilege permissions.

-
Show the number of selected permissions.

-
Save changes as one validated operation.

-
Record who changed the role and when.

## **24.6 Property-level frontend configuration**

Every form must use a consistent field configuration contract.

Example TypeScript model:

```
export interface FieldConfiguration {
  propertyName: string;
  label: string;
  controlType:
    | "text"
    | "email"
    | "password"
    | "phone"
    | "select"
    | "checkbox"
    | "date"
    | "textarea";

  visible: boolean;
  editable: boolean;
  required: boolean;

  placeholder?: string;
  helpText?: string;

  minLength?: number;
  maxLength?: number;
  minValue?: number;
  maxValue?: number;

  validationMessage?: string;

  permissionCode?: string;
  displayOrder: number;
}
```

Example:

```
const userFormConfiguration: FieldConfiguration[] = [
  {
    propertyName: "displayName",
    label: "Display Name",
    controlType: "text",
    visible: true,
    editable: true,
    required: false,
    minLength: 2,
    maxLength: 150,
    placeholder: "Enter display name",
    displayOrder: 1
  },
  {
    propertyName: "accountStatus",
    label: "Account Status",
    controlType: "select",
    visible: true,
    editable: false,
    required: true,
    displayOrder: 2
  }
];
```

The UI should render fields according to their configuration, but must not trust client configuration to enforce security or validation.

### **Important distinction**

There are two separate types of field configuration:

**A. Developer-defined configuration**

-
Property name.

-
Data type.

-
Database type.

-
Backend validation.

-
Security classification.

-
Serialization rules.

-
Database constraints.

**B. Admin-defined presentation configuration**

-
Label.

-
Help text.

-
Placeholder.

-
Visibility.

-
Display order.

-
Allowed UI control, within a developer-approved set.

-
Required/optional policy, only where the backend supports it.

The administrator must not be able to change the actual C# property type or database schema from the UI.

## **24.7 Admin configuration screen**

An Identity administrator with appropriate configuration permissions should be able to manage approved presentation and policy settings.

Proposed screen:

```
Identity Configuration
│
├── Registration Settings
│   ├── Email registration enabled
│   ├── Phone registration enabled
│   ├── Username registration enabled
│   └── Initial account status
│
├── Login Settings
│   ├── Allowed login methods
│   ├── Maximum failed attempts
│   ├── Lockout duration
│   └── Session limits
│
├── Password Settings
│   ├── Minimum length
│   ├── Password policy
│   └── Reset challenge expiry
│
├── Verification Settings
│   ├── Email verification required
│   ├── Phone verification required
│   ├── OTP expiry
│   └── Resend limits
│
├── MFA Settings
│   ├── MFA enabled
│   ├── MFA required for administrators
│   └── Allowed MFA methods
│
└── Session Settings
    ├── Access token lifetime
    ├── Refresh token lifetime
    └── Maximum concurrent sessions
```

Security-critical configuration changes must require appropriate permission, validation, audit logging, and ideally re-authentication for highly privileged changes.

# **25. Frontend routing and access control**

Example routes:

```
/auth/register
/auth/login
/auth/verify
/auth/forgot-password
/auth/reset-password

/account
/account/contacts
/account/security
/account/sessions

/admin/identity/users
/admin/identity/users/:id
/admin/identity/roles
/admin/identity/roles/:id
/admin/identity/permissions
/admin/identity/configuration
```


### **Route protection**

```
User requests protected route
          │
          ▼
Is authenticated?
     │          │
    No         Yes
     │          │
     ▼          ▼
 Login       Has permission?
                │
             ┌──┴──┐
            No    Yes
             │      │
             ▼      ▼
         Forbidden  Load page
```


### **Frontend authorization requirements**

-
Centralized authentication state.

-
Centralized API error handling.

-
Protected route component.

-
Permission-aware menu rendering.

-
Permission-aware buttons and actions.

-
Session-expiration handling.

-
Refresh-token handling.

-
Logout on invalid refresh response.

-
No authorization decisions based solely on locally stored roles.

-
Avoid storing long-lived sensitive tokens in browser local storage. Prefer a secure, HTTP-only cookie-based design where deployment architecture supports it.

# **26. API request and response contracts**

The Identity frontend must use dedicated DTOs.

### **Example: Login request**

```
{
  "identifier": "abhishek@example.com",
  "password": "user-supplied-password",
  "device": {
    "deviceName": "Windows Edge",
    "deviceType": "WEB"
  }
}
```


### **Example: Login response**

```
{
  "user": {
    "publicId": "8c0d0000-0000-0000-0000-000000000001",
    "displayName": "Abhishek",
    "accountStatus": "ACTIVE",
    "isEmailVerified": true,
    "isPhoneVerified": true
  },
  "requiresMfa": false,
  "session": {
    "sessionPublicId": "a2b10000-0000-0000-0000-000000000001",
    "expiresAt": "2026-12-02T10:00:00Z"
  }
}
```

This illustrates the response contract. The actual token delivery mechanism should follow the selected secure cookie or token architecture. Do not return password hashes, refresh-token hashes, MFA secrets, or internal security data.

### **Example: User details response**

```
{
  "publicId": "8c0d0000-0000-0000-0000-000000000001",
  "displayName": "Abhishek",
  "accountStatus": "ACTIVE",
  "contacts": [
    {
      "contactType": "EMAIL",
      "contactValue": "a***@example.com",
      "isPrimary": true,
      "isVerified": true
    }
  ],
  "security": {
    "isMfaEnabled": true,
    "lastLoginAt": "2026-12-01T10:00:00Z"
  }
}
```


# **27. Backend implementation requirements**

Recommended .NET 8 module organization:

```
01.Identity
│
├── Identity.Domain
│   ├── Entities
│   ├── Enums
│   ├── ValueObjects
│   ├── Events
│   ├── Exceptions
│   └── Rules
│
├── Identity.Application
│   ├── Features
│   │   ├── Authentication
│   │   ├── Registration
│   │   ├── Verification
│   │   ├── PasswordManagement
│   │   ├── UserManagement
│   │   ├── RoleManagement
│   │   ├── PermissionManagement
│   │   ├── SessionManagement
│   │   └── TenantAccess
│   ├── Interfaces
│   ├── DTOs
│   ├── Validators
│   └── Policies
│
├── Identity.Infrastructure
│   ├── Persistence
│   │   ├── Configurations
│   │   ├── Migrations
│   │   └── Repositories
│   ├── Authentication
│   ├── TokenManagement
│   ├── Email
│   ├── Sms
│   └── Security
│
└── Identity.Presentation
    ├── Controllers
    ├── Middleware
    ├── Filters
    └── Contracts
```


### **EF Core configuration example**

```
public sealed class UserConfiguration
    : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users", "identity");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.PublicId)
            .IsRequired();

        builder.HasIndex(x => x.PublicId)
            .IsUnique();

        builder.Property(x => x.DisplayName)
            .HasMaxLength(150);

        builder.Property(x => x.AccountStatus)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(x => x.FailedLoginCount)
            .HasDefaultValue(0);

        builder.Property(x => x.RowVersion)
            .IsConcurrencyToken();
    }
}
```

Do not put all entity configuration in DbContext.OnModelCreating. Keep configurations separate per entity.

### **Application service boundaries**

| Service  | Responsibility  |
| RegistrationService  | Account creation and registration policy  |
| AuthenticationService  | Credential verification and login  |
| TokenService  | Access/refresh token creation and validation  |
| SessionService  | Session creation, listing, revocation  |
| ContactService  | Contact management and verification  |
| PasswordService  | Change/reset password  |
| MfaService  | MFA enrollment and verification  |
| UserManagementService  | Administrative account operations  |
| RoleService  | Role management  |
| PermissionService  | Permission evaluation and management  |
| UserAccessService  | Tenant and branch access assignments  |
| AuditService  | Identity security audit recording  |
Each service should have clear responsibilities. Controllers should not contain the business rules.

# **28. Domain events and integrations**

Identity must publish events for other bricks to consume.

| Event  | Trigger  | Consumers  |
| UserRegistered  | Account created  | Member, Notification  |
| UserActivated  | Account activated  | Member, Notification  |
| UserSuspended  | Account suspended  | Member, Chat, Admin  |
| UserDeactivated  | Account deactivated  | Member, PrivacySafety  |
| UserContactVerified  | Contact verified  | Member, Notification  |
| UserPasswordChanged  | Password changed  | Notification, Audit  |
| UserRoleAssigned  | Role assigned  | Admin, Audit  |
| UserRoleRevoked  | Role revoked  | Admin, Audit  |
| UserTenantAccessGranted  | Tenant access granted  | Tenant, Branch  |
| UserTenantAccessRevoked  | Tenant access revoked  | Tenant, Branch  |
| UserSessionRevoked  | Session revoked  | Security monitoring  |
**Integration rule:** A consuming module must not directly update Identity tables. It should use approved application interfaces or consume the relevant event.

For example, Brick 02 can listen to UserRegistered and initiate member creation. Identity itself should not store marriage-profile data.

# **29. Acceptance criteria - Identity brick**

The Identity brick is complete only when the following conditions are met.

## **Authentication**

-
User can register using configured identifiers.

-
Duplicate active login identifiers are rejected.

-
Email/phone verification works.

-
User can log in.

-
Invalid credentials are rejected safely.

-
Account lockout works.

-
Password reset works.

-
Password change works.

-
MFA works for enabled accounts.

-
Logout revokes the current session.

-
Logout-all revokes all sessions.

-
Refresh-token rotation works.

-
Refresh-token reuse is detected.

## **User and contact management**

-
User details can be retrieved.

-
User can update permitted account fields.

-
User can add and verify a new contact.

-
User can change primary contact.

-
User cannot modify system-managed properties.

-
Account status transitions follow defined rules.

## **Role and permission management**

-
Administrators can create roles.

-
Administrators can assign permissions.

-
Administrators can assign roles to users.

-
Tenant and branch scope is enforced.

-
Expired role assignments stop granting access.

-
User-specific permission overrides work.

-
Effective permissions can be resolved.

-
Unauthorized access is rejected by backend policies.

## **Frontend**

-
All authentication screens are implemented.

-
All account/security screens are implemented.

-
User-management screens are implemented.

-
Role and permission screens are implemented.

-
Property-level field configurations are respected.

-
Forms have validation and useful error messages.

-
Loading, empty, error, and success states are handled.

-
Responsive layouts are supported.

-
Sensitive information is not exposed.

## **Security and quality**

-
No plain-text passwords or tokens are stored.

-
No sensitive values appear in logs.

-
Rate limiting is implemented.

-
Audit events are generated.

-
Tenant/branch authorization is tested.

-
Concurrent registration and token refresh are tested.

-
Unit and integration tests pass.

-
API documentation is available.

# **30. Test scenarios**

| Test ID  | Scenario  | Expected result  |
| ID-T001  | Register using a new email  | Account created  |
| ID-T002  | Register using existing email  | Registration rejected safely  |
| ID-T003  | Verify valid OTP  | Contact marked verified  |
| ID-T004  | Verify expired OTP  | Verification rejected  |
| ID-T005  | Reuse verified OTP  | Verification rejected  |
| ID-T006  | Login with valid credentials  | Session created  |
| ID-T007  | Login with wrong password  | Authentication rejected  |
| ID-T008  | Login to suspended account  | Authentication rejected  |
| ID-T009  | Exceed login attempt threshold  | Lockout policy applied  |
| ID-T010  | Refresh valid token  | New token pair issued  |
| ID-T011  | Reuse old refresh token  | Token reuse detected  |
| ID-T012  | Logout  | Session revoked  |
| ID-T013  | Logout all devices  | All sessions revoked  |
| ID-T014  | Assign role to user  | Role assignment created  |
| ID-T015  | Assign unauthorized platform role  | Request rejected  |
| ID-T016  | Access another tenant's resource  | Access denied  |
| ID-T017  | Revoke role  | Permission no longer effective  |
| ID-T018  | Expire role assignment  | Permission no longer effective  |
| ID-T019  | Disable user account  | Login rejected  |
| ID-T020  | Attempt to modify PasswordHash through API  | Property rejected/not exposed  |
Additional tests should cover concurrency, race conditions, brute-force protection, account recovery, MFA recovery, token expiry, and privilege escalation.

# **31. Jira breakdown for Brick 01**

Suggested Epic:

IDENTITY - Identity & Access Management

| Story  | Description  | Priority  |
| ID-01  | Implement User entity and persistence  | P0  |
| ID-02  | Implement UserContact and normalization  | P0  |
| ID-03  | Implement secure password credential management  | P0  |
| ID-04  | Implement registration  | P0  |
| ID-05  | Implement email verification  | P0  |
| ID-06  | Implement phone verification  | P0  |
| ID-07  | Implement login and account lockout  | P0  |
| ID-08  | Implement access and refresh token management  | P0  |
| ID-09  | Implement logout and session management  | P0  |
| ID-10  | Implement password reset and change  | P0  |
| ID-11  | Implement Role and Permission entities  | P0  |
| ID-12  | Implement role-permission mapping  | P0  |
| ID-13  | Implement scoped user-role assignment  | P0  |
| ID-14  | Implement authorization policies  | P0  |
| ID-15  | Implement tenant/branch access assignments  | P0  |
| ID-16  | Implement user administration frontend  | P1  |
| ID-17  | Implement role/permission frontend  | P1  |
| ID-18  | Implement user security settings frontend  | P1  |
| ID-19  | Implement MFA  | P1  |
| ID-20  | Implement external login providers  | P2  |
| ID-21  | Implement Identity audit and monitoring  | P0  |
| ID-22  | Implement Identity test suite  | P0  |

# **32. Definition of Done for Brick 01**

The Identity brick must not be considered complete merely because registration and login work.

It is complete when:

-
All 15 entities and their relationships are implemented or formally deferred with an approved decision.

-
Database constraints and EF Core configurations are complete.

-
Registration, authentication, recovery, session, and authorization workflows work.

-
Tenant and branch access can be enforced.

-
Roles and permissions are manageable.

-
Property-level backend and frontend configurations are implemented.

-
API contracts are documented.

-
Security and audit requirements are met.

-
Frontend screens are implemented.

-
Unit, integration, authorization, and security tests pass.

-
The module can be integrated with the Member brick without introducing Member-specific fields into Identity.

# **33. Identity brick - decisions to freeze**

Before implementation, these are the decisions that affect the database and APIs most significantly.

**Identity architecture decisions**

Recommended defaults are preselected. Change any answer to match your intended product.

-
**Which registration methods should the first release support?**

Email + Phone

Phone only

Email only

Email + Phone + Username

-
**How should authentication tokens be delivered to the React application?**

Secure HTTP-only cookies (recommended for same-site web app)

Bearer tokens managed by frontend

Separate web and mobile token strategies

-
**Should members and staff use the same Identity system?**

Yes - shared User entity, separate roles and scopes

Separate account systems

-
**Should MFA be mandatory?**

Mandatory for platform/tenant admins; optional for members

Mandatory for everyone

Optional for everyone

-
**Should administrators be allowed to create custom roles?**

Yes, with permission and scope restrictions

No, system-defined roles only

Submit Identity decisions

## **Final status**

Identity specification drafted

Your 01.Identity brick now has:

-
Entity definitions and relationships.

-
Property-level database, application, and frontend configuration.

-
Business workflows and state transitions.

-
API requirements.

-
Frontend screens and routing.

-
Backend implementation structure.

-
Security and authorization requirements.

-
Domain events and integrations.

-
Acceptance criteria, test scenarios, and Jira stories.

**Important:** This is the detailed requirements baseline, not yet a claim that the module is implemented or that every business decision is finalized.

Once these decisions are confirmed, we can freeze 01.Identity and move to 02.Member, using the same level of detail and keeping the dependency between the two bricks explicit.
