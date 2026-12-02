# Member Management

> Confluence page 15499265, version 1, pulled 2026-12-02T04:22:01.351Z

# **Brick 02 - Member Management**

Detailed requirements specification

Depends on 01.Identity

## **1. Purpose and scope**

The Member brick manages the **person who is registered as a customer/member of the marriage bureau platform**.

It establishes the member's business identity, membership lifecycle, account ownership, tenant/branch association, registration source, and relationships with people authorized to manage that member's account.

It does not store all matrimonial biodata. That belongs to Brick 03 - Profile.

### **1.1 Member vs Identity vs Profile**

These three bricks must have separate responsibilities.

| Brick  | Responsibility  | Example  |
| 01.Identity  | Login and security identity  | User ID, login, password, email verification, roles  |
| 02.Member  | Business/customer identity  | Member number, member status, registration source, bureau association  |
| 03.Profile  | Matrimonial information  | Date of birth, height, education, occupation, family details, horoscope  |
**Example:**

A parent registers on the platform and creates a matrimonial membership for their daughter.

-
Identity: Parent's login account.

-
Member: Daughter's membership record.

-
Member-user relationship: Parent is authorized to manage the daughter's membership.

-
Profile: Daughter's matrimonial information.

The daughter may later receive her own login account and be linked to the same Member record.

This separation is essential: **one login user must be able to manage multiple member records, and one member record must be manageable by multiple authorized users.**

## **2. Business objectives**

The Member brick must:

-
Create and manage member records.

-
Support self-registration and bureau-assisted registration.

-
Support a member created by a parent, guardian, or authorized representative.

-
Link one or more Identity users to a member.

-
Support members belonging to platform tenants and branches.

-
Generate unique member numbers.

-
Manage member lifecycle and status transitions.

-
Track registration source and acquisition channel.

-
Maintain member ownership and management permissions.

-
Support member transfer between branches, where permitted.

-
Maintain member activity and lifecycle history.

-
Publish member events for other bricks.

-
Enforce tenant isolation and member-level access.

-
Provide member search and administrative management.

## **3. Scope boundaries**

| Responsibility  | Owning brick  |
| Login, password, OTP, MFA  | 01.Identity  |
| Member business record  | 02.Member  |
| Member number generation  | 02.Member  |
| Member-user linking  | 02.Member  |
| Member status and lifecycle  | 02.Member  |
| Tenant/branch membership association  | 02.Member, coordinated with 10.Tenant and 11.Branch  |
| Matrimonial personal details  | 03.Profile  |
| Family biodata  | 03.Profile  |
| Education and career details  | 03.Profile  |
| Partner preferences  | 04.Preferences  |
| Profile search  | 05.Search  |
| Match recommendations  | 06.Matching  |
| Subscription entitlements  | 14.Subscription  |
| Payment transactions  | 15.Payment  |
| Verification decisions  | 16.Verification  |
| Privacy rules and contact visibility  | 17.PrivacySafety  |
| Matchmaker assignment and follow-ups  | 12.Matchmaker and 13.Crm  |
**Important:** Do not duplicate Identity contacts, subscription information, profile information, or payment information in the Member database. Member can maintain references and business status where necessary, but the owning brick remains the source of truth.

# **4. Entity model and relationships**

## **4.1 Entity inventory**

The following is the proposed Member domain model.

| #  | Entity  | Purpose  |
| 1  | Member  | Main business membership record  |
| 2  | MemberNumberSequence  | Generates unique member numbers  |
| 3  | MemberUser  | Links Identity users to members  |
| 4  | MemberTenant  | Associates a member with a tenant  |
| 5  | MemberBranchHistory  | Records branch association and transfers  |
| 6  | MemberStatusHistory  | Records member lifecycle transitions  |
| 7  | MemberRegistration  | Records the registration transaction and channel  |
| 8  | MemberSource  | Reference data for acquisition sources  |
| 9  | MemberRelationship  | Links related member records  |
| 10  | MemberAccessGrant  | Records delegated account-management access  |
| 11  | MemberConsent  | Records member-level business consents  |
| 12  | MemberTag  | Member classification tags  |
| 13  | MemberTagAssignment  | Links members and tags  |
| 14  | MemberMergeHistory  | Records duplicate-member merge operations  |
| 15  | MemberDeletionRequest  | Tracks membership deletion requests  |
The model deliberately separates member ownership, login access, tenant association, and lifecycle history.

## **4.2 Entity relationship diagram**

#chatgpt-mermaid-_r_19r_{font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";font-size:16px;fill:rgb(237, 237, 237);}@keyframes edge-animation-frame{from{stroke-dashoffset:0;}}@keyframes dash{to{stroke-dashoffset:0;}}#chatgpt-mermaid-_r_19r_ .edge-animation-slow{stroke-dasharray:9,5!important;stroke-dashoffset:900;animation:dash 50s linear infinite;stroke-linecap:round;}#chatgpt-mermaid-_r_19r_ .edge-animation-fast{stroke-dasharray:9,5!important;stroke-dashoffset:900;animation:dash 20s linear infinite;stroke-linecap:round;}#chatgpt-mermaid-_r_19r_ .error-icon{fill:rgb(48, 48, 48);}#chatgpt-mermaid-_r_19r_ .error-text{fill:rgb(237, 237, 237);stroke:rgb(237, 237, 237);}#chatgpt-mermaid-_r_19r_ .edge-thickness-normal{stroke-width:1px;}#chatgpt-mermaid-_r_19r_ .edge-thickness-thick{stroke-width:3.5px;}#chatgpt-mermaid-_r_19r_ .edge-pattern-solid{stroke-dasharray:0;}#chatgpt-mermaid-_r_19r_ .edge-thickness-invisible{stroke-width:0;fill:none;}#chatgpt-mermaid-_r_19r_ .edge-pattern-dashed{stroke-dasharray:3;}#chatgpt-mermaid-_r_19r_ .edge-pattern-dotted{stroke-dasharray:2;}#chatgpt-mermaid-_r_19r_ .marker{fill:rgb(175, 175, 175);stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_19r_ .marker.cross{stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_19r_ svg{font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";font-size:16px;}#chatgpt-mermaid-_r_19r_ p{margin:0;}#chatgpt-mermaid-_r_19r_ .entityBox{fill:rgb(9, 23, 44);stroke:rgb(31, 78, 148);}#chatgpt-mermaid-_r_19r_ .relationshipLabelBox{fill:rgb(48, 48, 48);opacity:0.7;background-color:rgb(48, 48, 48);}#chatgpt-mermaid-_r_19r_ .relationshipLabelBox rect{opacity:0.5;}#chatgpt-mermaid-_r_19r_ .labelBkg{background-color:rgba(48, 48, 48, 0.5);}#chatgpt-mermaid-_r_19r_ .edgeLabel{background-color:rgb(0, 0, 0);}#chatgpt-mermaid-_r_19r_ .edgeLabel .label rect{fill:rgb(0, 0, 0);}#chatgpt-mermaid-_r_19r_ .edgeLabel .label text{fill:rgb(237, 237, 237);}#chatgpt-mermaid-_r_19r_ .edgeLabel .label{fill:rgb(31, 78, 148);font-size:14px;}#chatgpt-mermaid-_r_19r_ .label{font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";color:rgb(237, 237, 237);}#chatgpt-mermaid-_r_19r_ .edge-pattern-dashed{stroke-dasharray:8,8;}#chatgpt-mermaid-_r_19r_ .node rect,#chatgpt-mermaid-_r_19r_ .node circle,#chatgpt-mermaid-_r_19r_ .node ellipse,#chatgpt-mermaid-_r_19r_ .node polygon{fill:rgb(9, 23, 44);stroke:rgb(31, 78, 148);stroke-width:1px;}#chatgpt-mermaid-_r_19r_ .relationshipLine{stroke:rgb(175, 175, 175);stroke-width:1px;fill:none;}#chatgpt-mermaid-_r_19r_ .marker{fill:none!important;stroke:rgb(175, 175, 175)!important;stroke-width:1;}#chatgpt-mermaid-_r_19r_ [data-look=neo].labelBkg{background-color:rgba(48, 48, 48, 0.5);}#chatgpt-mermaid-_r_19r_ .node .neo-node{stroke:rgb(31, 78, 148);}#chatgpt-mermaid-_r_19r_ [data-look="neo"].node rect,#chatgpt-mermaid-_r_19r_ [data-look="neo"].cluster rect,#chatgpt-mermaid-_r_19r_ [data-look="neo"].node polygon{stroke:url(#chatgpt-mermaid-_r_19r_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_19r_ [data-look="neo"].swimlane.cluster rect{filter:none;}#chatgpt-mermaid-_r_19r_ [data-look="neo"].node path{stroke:url(#chatgpt-mermaid-_r_19r_-gradient);stroke-width:1px;}#chatgpt-mermaid-_r_19r_ [data-look="neo"].node .outer-path{filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_19r_ [data-look="neo"].node .neo-line path{stroke:rgb(31, 78, 148);filter:none;}#chatgpt-mermaid-_r_19r_ [data-look="neo"].node circle{stroke:url(#chatgpt-mermaid-_r_19r_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_19r_ [data-look="neo"].node circle .state-start{fill:#000000;}#chatgpt-mermaid-_r_19r_ [data-look="neo"].icon-shape .icon{fill:url(#chatgpt-mermaid-_r_19r_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_19r_ [data-look="neo"].icon-shape .icon-neo path{stroke:url(#chatgpt-mermaid-_r_19r_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_19r_ :root{--mermaid-font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";}IDENTITY_USERMEMBER_USERuuidIdPKuuidMemberIdFKuuidIdentityUserIdFKstringRelationshipTypebooleanIsPrimarystringStatusMEMBERuuidIdPKuuidPublicIdUKstringMemberNumberUKstringMemberTypestringMemberStatusdatetimeRegisteredAtdatetimeActivatedAtdatetimeClosedAtMEMBER_TENANTuuidIdPKuuidMemberIdFKuuidTenantIdFKstringMembershipStatusbooleanIsPrimaryTENANTMEMBER_BRANCH_HISTORYBRANCHMEMBER_STATUS_HISTORYMEMBER_REGISTRATIONuuidIdPKuuidMemberIdFKuuidMemberSourceIdFKstringRegistrationChanneluuidRegisteredByUserIdFKdatetimeRegisteredAtMEMBER_SOURCEMEMBER_RELATIONSHIPMEMBER_ACCESS_GRANTMEMBER_CONSENTMEMBER_TAG_ASSIGNMENTMEMBER_TAGMEMBER_MERGE_HISTORYMEMBER_DELETION_REQUESTMEMBER_NUMBER_SEQUENCElinkshasbelongs_tocontainstracksreceiveshasoriginates_fromclassifiesrelatesgrantsreceivesrecordsclassified_byassignedinvolved_inrequestsgenerates

IDENTITY_USER, TENANT, and BRANCH are external entity references owned by their respective bricks. The Member module must not create duplicate versions of those entities.

### **4.2.1 Relationship cardinality**

| Relationship  | Cardinality  | Rule  |
| Member -> MemberUser  | 1:N  | One member may have multiple linked login users  |
| IdentityUser -> MemberUser  | 1:N  | One login user may manage multiple members  |
| Member -> MemberTenant  | 1:N  | A member may have multiple tenant memberships  |
| Tenant -> MemberTenant  | 1:N  | A tenant can contain many members  |
| MemberTenant -> MemberBranchHistory  | 1:N  | A tenant membership may have multiple branch assignments over time  |
| Member -> MemberStatusHistory  | 1:N  | Every status transition is recorded  |
| Member -> MemberRegistration  | 1:1  | One original registration record per member  |
| MemberSource -> MemberRegistration  | 1:N  | A source can be used by multiple registrations  |
| Member -> MemberRelationship  | 1:N  | A member may have multiple relationship records  |
| Member -> MemberAccessGrant  | 1:N  | A member can grant access to multiple users  |
| Member -> MemberConsent  | 1:N  | Multiple consent records over time  |
| Member -> MemberTagAssignment  | 1:N  | Multiple tags per member  |
| MemberTag -> MemberTagAssignment  | 1:N  | One tag can classify many members  |
| Member -> MemberMergeHistory  | 1:N  | A member can be involved in merge history  |
| Member -> MemberDeletionRequest  | 1:N  | Multiple requests may be recorded, but only one active request per member  |

## **4.3 Entity 01 - Member**

**Purpose:** The central business entity of the Member brick.

One Member record represents one person seeking matrimonial services, regardless of who created or manages the record.

### **Properties**

| Property  | Data type  | Database configuration  | Rules  |
| Id  | Guid  | UUID, PK, NOT NULL  | Server-generated  |
| PublicId  | Guid  | UUID, UNIQUE, NOT NULL  | Public-facing opaque identifier  |
| MemberNumber  | string  | VARCHAR(40), UNIQUE, NOT NULL  | Generated by system  |
| MemberType  | enum  | VARCHAR(30), NOT NULL  | INDIVIDUAL, FAMILY_MANAGED, BUREAU_CREATED  |
| MemberStatus  | enum  | VARCHAR(30), NOT NULL  | Lifecycle state  |
| RegistrationDate  | DateTimeOffset  | TIMESTAMPTZ, NOT NULL  | UTC  |
| ActivatedAt  | DateTimeOffset?  | TIMESTAMPTZ, NULL  | Set on activation  |
| SuspendedAt  | DateTimeOffset?  | TIMESTAMPTZ, NULL  | Set on suspension  |
| ClosedAt  | DateTimeOffset?  | TIMESTAMPTZ, NULL  | Set on closure  |
| ClosureReasonCode  | string?  | VARCHAR(50), NULL  | Controlled reason  |
| ClosureRemarks  | string?  | VARCHAR(500), NULL  | Optional explanation  |
| IsTestRecord  | bool  | BOOLEAN, NOT NULL, DEFAULT false  | Restricted test data marker  |
| CreatedAt  | DateTimeOffset  | TIMESTAMPTZ, NOT NULL  | Server-generated  |
| CreatedByUserId  | Guid?  | UUID, NULL  | Identity user reference  |
| UpdatedAt  | DateTimeOffset?  | TIMESTAMPTZ, NULL  | Server-generated  |
| UpdatedByUserId  | Guid?  | UUID, NULL  | Identity user reference  |
| RowVersion  | long  | BIGINT, NOT NULL  | Optimistic concurrency  |
**Important rules**

-
MemberNumber must never be changed after issuance.

-
PublicId must not expose sequential database IDs.

-
MemberStatus must only change through approved lifecycle operations.

-
MemberType identifies how the membership is managed, not the person's marital or profile information.

-
CreatedByUserId is a reference to Identity, not a second user record.

-
Do not place date of birth, religion, caste/community, height, education, or occupation in this entity. These belong to Profile.

## **4.4 Entity 02 - MemberNumberSequence**

**Purpose:** Generates unique and configurable member numbers.

| Property  | Data type  | Database configuration  | Rules  |
| Id  | Guid  | UUID, PK  | Server-generated  |
| TenantId  | Guid?  | UUID, NULL  | Null for platform-wide sequence  |
| BranchId  | Guid?  | UUID, NULL  | Optional branch-specific sequence  |
| Prefix  | string  | VARCHAR(20), NOT NULL  | Example: MBR  |
| CurrentValue  | long  | BIGINT, NOT NULL  | Monotonically increasing  |
| NumberLength  | int  | INTEGER, NOT NULL  | Minimum 1, maximum configured  |
| ResetPeriod  | enum  | VARCHAR(20), NOT NULL  | NEVER, YEARLY  |
| LastResetAt  | DateTimeOffset?  | TIMESTAMPTZ, NULL  | Server-managed  |
| IsActive  | bool  | BOOLEAN, NOT NULL  | Only one applicable active sequence  |
| CreatedAt  | DateTimeOffset  | TIMESTAMPTZ, NOT NULL  | UTC  |
| UpdatedAt  | DateTimeOffset?  | TIMESTAMPTZ, NULL  | UTC  |

### **Member number examples**

```
MBR-000001
MBR-000002
HYD-MBR-000001
KRM-MBR-000001
```

Configuration options:

-
Global sequence.

-
Tenant-specific sequence.

-
Branch-specific sequence.

-
Prefix.

-
Number length.

-
Year-based numbering, if business-approved.

The sequence must use a database-safe atomic increment or equivalent mechanism. Concurrent registrations must never generate duplicate member numbers.

Do not reset sequences unless the business explicitly approves that behavior.

## **4.5 Entity 03 - MemberUser**

**Purpose:** Links one or more Identity users to a Member.

This is the primary relationship that supports parent-managed and family-managed memberships.

| Property  | Data type  | Database configuration  | Rules  |
| Id  | Guid  | UUID, PK  | Server-generated  |
| MemberId  | Guid  | UUID, FK, NOT NULL  | Member reference  |
| IdentityUserId  | Guid  | UUID, FK, NOT NULL  | Identity reference  |
| RelationshipType  | enum  | VARCHAR(30), NOT NULL  | SELF, PARENT, GUARDIAN, SPOUSE, REPRESENTATIVE, OTHER  |
| IsPrimary  | bool  | BOOLEAN, NOT NULL  | Primary account contact/manager  |
| CanManageMembership  | bool  | BOOLEAN, NOT NULL  | Membership management permission  |
| CanEditProfile  | bool  | BOOLEAN, NOT NULL  | Profile permission; enforced by Profile module  |
| CanReceiveNotifications  | bool  | BOOLEAN, NOT NULL  | Notification preference  |
| Status  | enum  | VARCHAR(20), NOT NULL  | PENDING, ACTIVE, REVOKED  |
| LinkedAt  | DateTimeOffset  | TIMESTAMPTZ, NOT NULL  | UTC  |
| RevokedAt  | DateTimeOffset?  | TIMESTAMPTZ, NULL  | UTC  |
| RevocationReason  | string?  | VARCHAR(300), NULL  | Optional  |
| CreatedAt  | DateTimeOffset  | TIMESTAMPTZ, NOT NULL  | UTC  |
| CreatedByUserId  | Guid?  | UUID, NULL  | Identity reference  |

### **Constraints**

-
Unique active combination of MemberId + IdentityUserId.

-
One primary active manager per member, unless the product explicitly allows co-primary managers.

-
Only authorized users can create or revoke a link.

-
A revoked relationship must remain in history.

-
A user cannot link themselves to another person's member record without an authorized flow.

-
The relationship type must not automatically grant all permissions.

## **4.6 Entity 04 - MemberTenant**

**Purpose:** Associates a Member with a tenant/bureau.

| Property  | Data type  | Database configuration  | Rules  |
| Id  | Guid  | UUID, PK  | Server-generated  |
| MemberId  | Guid  | UUID, FK, NOT NULL  | Member reference  |
| TenantId  | Guid  | UUID, FK, NOT NULL  | Tenant reference  |
| MembershipStatus  | enum  | VARCHAR(30), NOT NULL  | ACTIVE, PENDING, SUSPENDED, TRANSFERRED, CLOSED  |
| IsPrimary  | bool  | BOOLEAN, NOT NULL  | Primary service tenant  |
| JoinedAt  | DateTimeOffset  | TIMESTAMPTZ, NOT NULL  | UTC  |
| LeftAt  | DateTimeOffset?  | TIMESTAMPTZ, NULL  | UTC  |
| ExternalMemberReference  | string?  | VARCHAR(100), NULL  | Optional bureau's existing ID  |
| CreatedAt  | DateTimeOffset  | TIMESTAMPTZ, NOT NULL  | UTC  |
| CreatedByUserId  | Guid?  | UUID, NULL  | Identity reference  |

### **Business rules**

-
A member may be associated with multiple tenants if the business permits it.

-
A tenant must not access a member solely because the member exists in the platform.

-
Tenant membership must be active for normal tenant-scoped access.

-
Only one primary tenant should be active at a time unless a specific multi-bureau business model is approved.

-
A member's historical tenant associations must be preserved.

-
A tenant transfer must be recorded, not performed by silently changing the tenant ID.

## **4.7 Entity 05 - MemberBranchHistory**

**Purpose:** Tracks which branch serves a member within a tenant.

| Property  | Data type  | Database configuration  | Rules  |
| Id  | Guid  | UUID, PK  | Server-generated  |
| MemberTenantId  | Guid  | UUID, FK, NOT NULL  | Tenant membership  |
| BranchId  | Guid  | UUID, FK, NOT NULL  | Branch reference  |
| AssignedAt  | DateTimeOffset  | TIMESTAMPTZ, NOT NULL  | UTC  |
| UnassignedAt  | DateTimeOffset?  | TIMESTAMPTZ, NULL  | UTC  |
| AssignmentReason  | enum  | VARCHAR(30), NOT NULL  | INITIAL, TRANSFER, REASSIGNMENT  |
| Remarks  | string?  | VARCHAR(500), NULL  | Optional  |
| AssignedByUserId  | Guid  | UUID, NOT NULL  | Identity reference  |
| CreatedAt  | DateTimeOffset  | TIMESTAMPTZ, NOT NULL  | UTC  |
Rules:

-
A member may have only one active primary branch per tenant by default.

-
Branch transfers must close the previous assignment and create a new history record.

-
The selected branch must belong to the member's tenant.

-
Branch assignment does not automatically assign a matchmaker; that belongs to Brick 12.

## **4.8 Entity 06 - MemberStatusHistory**

**Purpose:** Maintains an immutable history of member status changes.

| Property  | Data type  | Database configuration  | Rules  |
| Id  | Guid  | UUID, PK  | Server-generated  |
| MemberId  | Guid  | UUID, FK, NOT NULL  | Member  |
| PreviousStatus  | string?  | VARCHAR(30), NULL  | Null on initial creation  |
| NewStatus  | string  | VARCHAR(30), NOT NULL  | Valid state  |
| ReasonCode  | string  | VARCHAR(50), NOT NULL  | Controlled reason  |
| Remarks  | string?  | VARCHAR(500), NULL  | Optional  |
| ChangedByUserId  | Guid?  | UUID, NULL  | Identity reference  |
| ChangedAt  | DateTimeOffset  | TIMESTAMPTZ, NOT NULL  | UTC  |
| CorrelationId  | Guid?  | UUID, NULL  | Request trace reference  |
Rules:

-
No normal update or delete API.

-
Every status transition creates a new history row.

-
Status history and current Member status must be updated in one transaction.

-
Record automated changes with an explicit system actor.

## **4.9 Entity 07 - MemberRegistration**

**Purpose:** Captures how a Member entered the platform.

| Property  | Data type  | Database configuration  | Rules  |
| Id  | Guid  | UUID, PK  | Server-generated  |
| MemberId  | Guid  | UUID, FK, UNIQUE, NOT NULL  | One initial registration per member  |
| MemberSourceId  | Guid  | UUID, FK, NOT NULL  | Acquisition source  |
| RegistrationChannel  | enum  | VARCHAR(30), NOT NULL  | WEB, MOBILE, BRANCH, ADMIN, API, IMPORT  |
| RegisteredByUserId  | Guid?  | UUID, NULL  | Identity reference  |
| RegistrationReference  | string?  | VARCHAR(100), NULL  | Invitation/campaign/reference  |
| ReferralMemberId  | Guid?  | UUID, NULL  | Optional referring member  |
| RegisteredAt  | DateTimeOffset  | TIMESTAMPTZ, NOT NULL  | UTC  |
| RegistrationStatus  | enum  | VARCHAR(30), NOT NULL  | INITIATED, COMPLETED, ABANDONED  |
| RegistrationMetadata  | jsonb  | JSONB, NULL  | Non-sensitive attribution metadata  |
Do not store raw IP addresses, credentials, OTPs, or unnecessary personal data in RegistrationMetadata. If network/security audit information is needed, use the security/audit subsystem with an appropriate retention policy.

## **4.10 Entity 08 - MemberSource**

**Purpose:** Controlled list of member acquisition sources.

| Property  | Data type  | Database configuration  | Rules  |
| Id  | Guid  | UUID, PK  | Server-generated  |
| Code  | string  | VARCHAR(50), UNIQUE, NOT NULL  | Stable code  |
| Name  | string  | VARCHAR(100), NOT NULL  | Display name  |
| Description  | string?  | VARCHAR(300), NULL  | Optional  |
| IsSystemDefined  | bool  | BOOLEAN, NOT NULL  | Protected source  |
| IsActive  | bool  | BOOLEAN, NOT NULL  | Available for new registrations  |
| DisplayOrder  | int  | INTEGER, NOT NULL  | Non-negative  |
| CreatedAt  | DateTimeOffset  | TIMESTAMPTZ, NOT NULL  | UTC  |
Example seed values:

-
WEBSITE

-
MOBILE_APP

-
WALK_IN

-
REFERRAL

-
SOCIAL_MEDIA

-
ADVERTISEMENT

-
PHONE_ENQUIRY

-
IMPORTED

-
PARTNER_BUREAU

## **4.11 Entity 09 - MemberRelationship**

**Purpose:** Represents relationships between two Member records.

Use this only when both people have their own Member records. It is not a substitute for profile family biodata.

| Property  | Data type  | Database configuration  | Rules  |
| Id  | Guid  | UUID, PK  | Server-generated  |
| MemberId  | Guid  | UUID, FK, NOT NULL  | First member  |
| RelatedMemberId  | Guid  | UUID, FK, NOT NULL  | Second member  |
| RelationshipType  | enum  | VARCHAR(30), NOT NULL  | PARENT, CHILD, SIBLING, SPOUSE, GUARDIAN, OTHER  |
| Status  | enum  | VARCHAR(20), NOT NULL  | PENDING, CONFIRMED, REJECTED, ENDED  |
| IsVerified  | bool  | BOOLEAN, NOT NULL  | Verification module controls this if required  |
| CreatedAt  | DateTimeOffset  | TIMESTAMPTZ, NOT NULL  | UTC  |
| CreatedByUserId  | Guid?  | UUID, NULL  | Identity reference  |
Rules:

-
A member cannot be related to themselves.

-
Duplicate active relationship records must be prevented.

-
Reciprocal relationship behavior must be defined for each relationship type.

-
A family relationship must not automatically grant account access.

-
A relationship's verification must not be assumed from its creation.

## **4.12 Entity 10 - MemberAccessGrant**

**Purpose:** Delegates specific membership-management actions to an Identity user.

MemberUser establishes the relationship. MemberAccessGrant defines the detailed delegated access and expiry.

| Property  | Data type  | Database configuration  | Rules  |
| Id  | Guid  | UUID, PK  | Server-generated  |
| MemberId  | Guid  | UUID, FK, NOT NULL  | Member  |
| IdentityUserId  | Guid  | UUID, FK, NOT NULL  | Authorized user  |
| AccessScope  | enum  | VARCHAR(30), NOT NULL  | MEMBERSHIP, PROFILE, COMMUNICATION, FULL_MANAGEMENT  |
| GrantedAt  | DateTimeOffset  | TIMESTAMPTZ, NOT NULL  | UTC  |
| ExpiresAt  | DateTimeOffset?  | TIMESTAMPTZ, NULL  | Optional expiry  |
| RevokedAt  | DateTimeOffset?  | TIMESTAMPTZ, NULL  | Optional revocation  |
| GrantedByUserId  | Guid  | UUID, NOT NULL  | Identity reference  |
| RevokedByUserId  | Guid?  | UUID, NULL  | Identity reference  |
| Reason  | string?  | VARCHAR(300), NULL  | Reason  |
Rules:

-
Grants must be limited to approved access scopes.

-
Expired and revoked grants must no longer authorize operations.

-
A user must not grant access they do not possess.

-
Access to profile fields must additionally pass Profile and Privacy/Safety rules.

-
Access grants must be auditable.

## **4.13 Entity 11 - MemberConsent**

**Purpose:** Records consent related to membership operations and business communications.

| Property  | Data type  | Database configuration  | Rules  |
| Id  | Guid  | UUID, PK  | Server-generated  |
| MemberId  | Guid  | UUID, FK, NOT NULL  | Member  |
| ConsentType  | enum  | VARCHAR(40), NOT NULL  | TERMS, PRIVACY, MARKETING, DATA_PROCESSING, SERVICE_COMMUNICATION  |
| ConsentVersion  | string  | VARCHAR(30), NOT NULL  | Version of policy  |
| IsGranted  | bool  | BOOLEAN, NOT NULL  | Granted/withdrawn  |
| CapturedAt  | DateTimeOffset  | TIMESTAMPTZ, NOT NULL  | UTC  |
| WithdrawnAt  | DateTimeOffset?  | TIMESTAMPTZ, NULL  | UTC  |
| CapturedByUserId  | Guid?  | UUID, NULL  | Identity reference  |
| CaptureChannel  | enum  | VARCHAR(20), NOT NULL  | WEB, MOBILE, BRANCH, ADMIN  |
| EvidenceReference  | string?  | VARCHAR(150), NULL  | Evidence storage reference  |
Rules:

-
Consent records must be append-only or versioned.

-
Withdrawal must not overwrite the original consent evidence.

-
Required service consent and optional marketing consent must remain separate.

-
A user cannot be forced to grant optional marketing consent to use a core service.

-
Consent evidence must identify the policy version and capture channel.

The dedicated Privacy/Safety brick remains responsible for broader privacy policy, data-subject requests, retention, and processing controls.

## **4.14 Entity 12 - MemberTag**

**Purpose:** Defines controlled administrative tags.

| Property  | Data type  | Database configuration  | Rules  |
| Id  | Guid  | UUID, PK  | Server-generated  |
| Code  | string  | VARCHAR(50), UNIQUE, NOT NULL  | Stable identifier  |
| Name  | string  | VARCHAR(100), NOT NULL  | Display name  |
| Description  | string?  | VARCHAR(300), NULL  | Optional  |
| Category  | string  | VARCHAR(40), NOT NULL  | BUSINESS, SERVICE, ACQUISITION  |
| IsSystemDefined  | bool  | BOOLEAN, NOT NULL  | Protected flag  |
| IsActive  | bool  | BOOLEAN, NOT NULL  | Available for assignment  |
| CreatedAt  | DateTimeOffset  | TIMESTAMPTZ, NOT NULL  | UTC  |
Examples:

-
VIP_CUSTOMER

-
CONCIERGE_SERVICE

-
WALK_IN_CUSTOMER

-
REFERRAL_CUSTOMER

-
HIGH_PRIORITY_SERVICE

Do not use tags as substitutes for sensitive personal attributes or profile fields.

## **4.15 Entity 13 - MemberTagAssignment**

| Property  | Data type  | Database configuration  | Rules  |
| Id  | Guid  | UUID, PK  | Server-generated  |
| MemberId  | Guid  | UUID, FK, NOT NULL  | Member  |
| MemberTagId  | Guid  | UUID, FK, NOT NULL  | Tag  |
| AssignedAt  | DateTimeOffset  | TIMESTAMPTZ, NOT NULL  | UTC  |
| AssignedByUserId  | Guid  | UUID, NOT NULL  | Identity reference  |
| RemovedAt  | DateTimeOffset?  | TIMESTAMPTZ, NULL  | UTC  |
| RemovedByUserId  | Guid?  | UUID, NULL  | Identity reference  |
Constraint: one active assignment per MemberId + MemberTagId.

## **4.16 Entity 14 - MemberMergeHistory**

**Purpose:** Maintains a record when duplicate member records are merged.

| Property  | Data type  | Database configuration  | Rules  |
| Id  | Guid  | UUID, PK  | Server-generated  |
| SourceMemberId  | Guid  | UUID, NOT NULL  | Duplicate/source member  |
| TargetMemberId  | Guid  | UUID, NOT NULL  | Retained member  |
| MergeReason  | string  | VARCHAR(300), NOT NULL  | Reason  |
| MergedAt  | DateTimeOffset  | TIMESTAMPTZ, NOT NULL  | UTC  |
| MergedByUserId  | Guid  | UUID, NOT NULL  | Authorized actor  |
| MergeReference  | string?  | VARCHAR(100), NULL  | Operation reference  |
| ReversalReference  | string?  | VARCHAR(100), NULL  | If approved reversal exists  |
Rules:

-
Source and target must be different members.

-
Only authorized administrators can merge.

-
The operation must be transactionally controlled.

-
Related records must be migrated or explicitly handled by their owning modules.

-
The source record must not be physically deleted.

-
A merged record must resolve to the retained target for permitted reads.

-
A merge must be auditable and reversible only through a controlled recovery procedure.

## **4.17 Entity 15 - MemberDeletionRequest**

**Purpose:** Tracks requests to close or delete a member record.

| Property  | Data type  | Database configuration  | Rules  |
| Id  | Guid  | UUID, PK  | Server-generated  |
| MemberId  | Guid  | UUID, FK, NOT NULL  | Member  |
| RequestedByUserId  | Guid  | UUID, NOT NULL  | Identity reference  |
| RequestType  | enum  | VARCHAR(30), NOT NULL  | CLOSE, DELETE, ANONYMIZE  |
| ReasonCode  | string  | VARCHAR(50), NOT NULL  | Controlled reason  |
| Remarks  | string?  | VARCHAR(500), NULL  | Optional  |
| Status  | enum  | VARCHAR(30), NOT NULL  | REQUESTED, UNDER_REVIEW, APPROVED, REJECTED, COMPLETED, CANCELLED  |
| RequestedAt  | DateTimeOffset  | TIMESTAMPTZ, NOT NULL  | UTC  |
| ReviewedAt  | DateTimeOffset?  | TIMESTAMPTZ, NULL  | UTC  |
| ReviewedByUserId  | Guid?  | UUID, NULL  | Identity reference  |
| CompletedAt  | DateTimeOffset?  | TIMESTAMPTZ, NULL  | UTC  |
Rules:

-
Deletion requests must be evaluated against applicable retention, legal, financial, and operational obligations.

-
The Member module coordinates the membership lifecycle; actual personal-data erasure must be performed through the approved Privacy/Safety process.

-
A request does not immediately delete the Member record.

-
The system must record approval, rejection, and completion.

## **4.18 Standard property configuration for all entities**

Every Member entity must use the following shared property conventions.

| Property  | Database  | Application  | Frontend  |
| Id  | UUID PK, NOT NULL  | Server-generated  | Never editable  |
| PublicId  | UUID UNIQUE, NOT NULL where applicable  | Server-generated  | Safe external identifier  |
| CreatedAt  | TIMESTAMPTZ, NOT NULL  | Server-generated UTC  | Read-only/hidden  |
| CreatedByUserId  | UUID, NULL where system creation is possible  | Server-derived  | Never editable  |
| UpdatedAt  | TIMESTAMPTZ, NULL  | Server-generated UTC  | Read-only/hidden  |
| UpdatedByUserId  | UUID, NULL  | Server-derived  | Never editable  |
| RowVersion  | BIGINT, NOT NULL for mutable aggregate roots  | Concurrency-managed  | Never editable  |

### **Global configuration rules**

**Database configuration**

-
Use UUID primary keys.

-
Use explicit foreign keys and delete behavior.

-
Use database unique constraints for identifiers and sequence guarantees.

-
Use UTC timestamps.

-
Use NOT NULL for mandatory properties.

-
Use JSONB only for controlled metadata, not as a replacement for relational entities.

-
Use indexes on frequently filtered foreign keys and status fields.

-
Use filtered/partial unique indexes for active assignments where supported.

-
Use soft-delete or lifecycle status where historical traceability is required.

**Application configuration**

-
Validate every write request.

-
Normalize member numbers and external references before comparison.

-
Derive the acting Identity user from the authenticated context.

-
Never accept CreatedByUserId, tenant authorization, or permission scope as trusted client values.

-
Use transactions for multi-entity lifecycle operations.

-
Use concurrency handling for Member updates.

-
Enforce tenant scope on every applicable query.

-
Maintain audit history for sensitive operations.

**Frontend configuration**

-
Use approved field definitions for labels, help text, placeholders, display order, and control type.

-
Do not allow users to edit system-generated properties.

-
Display status history as read-only.

-
Restrict management actions by effective permission and access scope.

-
Validate visible forms on the client, but always validate again on the server.

-
Do not expose internal database IDs unnecessarily.

# **5. Business logic requirements**

## **5.1 Member creation**

The system must support three creation channels.

| Channel  | Initiated by  | Example  |
| Self-registration  | Individual user  | Person creates their own membership  |
| Family-managed registration  | Parent/guardian/representative  | Parent creates a membership for their child  |
| Bureau-assisted registration  | Authorized branch staff  | Staff creates a membership for a walk-in customer  |

### **Member creation workflow**

#chatgpt-mermaid-_r_1a6_{font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";font-size:16px;fill:rgb(237, 237, 237);}@keyframes edge-animation-frame{from{stroke-dashoffset:0;}}@keyframes dash{to{stroke-dashoffset:0;}}#chatgpt-mermaid-_r_1a6_ .edge-animation-slow{stroke-dasharray:9,5!important;stroke-dashoffset:900;animation:dash 50s linear infinite;stroke-linecap:round;}#chatgpt-mermaid-_r_1a6_ .edge-animation-fast{stroke-dasharray:9,5!important;stroke-dashoffset:900;animation:dash 20s linear infinite;stroke-linecap:round;}#chatgpt-mermaid-_r_1a6_ .error-icon{fill:rgb(48, 48, 48);}#chatgpt-mermaid-_r_1a6_ .error-text{fill:rgb(237, 237, 237);stroke:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1a6_ .edge-thickness-normal{stroke-width:1px;}#chatgpt-mermaid-_r_1a6_ .edge-thickness-thick{stroke-width:3.5px;}#chatgpt-mermaid-_r_1a6_ .edge-pattern-solid{stroke-dasharray:0;}#chatgpt-mermaid-_r_1a6_ .edge-thickness-invisible{stroke-width:0;fill:none;}#chatgpt-mermaid-_r_1a6_ .edge-pattern-dashed{stroke-dasharray:3;}#chatgpt-mermaid-_r_1a6_ .edge-pattern-dotted{stroke-dasharray:2;}#chatgpt-mermaid-_r_1a6_ .marker{fill:rgb(175, 175, 175);stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_1a6_ .marker.cross{stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_1a6_ svg{font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";font-size:16px;}#chatgpt-mermaid-_r_1a6_ p{margin:0;}#chatgpt-mermaid-_r_1a6_ .label{font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";color:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1a6_ .cluster-label text{fill:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1a6_ .cluster-label span{color:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1a6_ .cluster-label span p{background-color:transparent;}#chatgpt-mermaid-_r_1a6_ .label text,#chatgpt-mermaid-_r_1a6_ span{fill:rgb(237, 237, 237);color:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1a6_ .node rect,#chatgpt-mermaid-_r_1a6_ .node circle,#chatgpt-mermaid-_r_1a6_ .node ellipse,#chatgpt-mermaid-_r_1a6_ .node polygon,#chatgpt-mermaid-_r_1a6_ .node path{fill:rgb(9, 23, 44);stroke:rgb(31, 78, 148);stroke-width:1px;}#chatgpt-mermaid-_r_1a6_ .rough-node .label text,#chatgpt-mermaid-_r_1a6_ .node .label text,#chatgpt-mermaid-_r_1a6_ .image-shape .label,#chatgpt-mermaid-_r_1a6_ .icon-shape .label{text-anchor:middle;}#chatgpt-mermaid-_r_1a6_ .node .katex path{fill:#000;stroke:#000;stroke-width:1px;}#chatgpt-mermaid-_r_1a6_ .rough-node .label,#chatgpt-mermaid-_r_1a6_ .node .label,#chatgpt-mermaid-_r_1a6_ .image-shape .label,#chatgpt-mermaid-_r_1a6_ .icon-shape .label{text-align:center;}#chatgpt-mermaid-_r_1a6_ .node.clickable{cursor:pointer;}#chatgpt-mermaid-_r_1a6_ .root .anchor path{fill:rgb(175, 175, 175)!important;stroke-width:0;stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_1a6_ .arrowheadPath{fill:rgb(175, 175, 175);}#chatgpt-mermaid-_r_1a6_ .edgePath .path{stroke:rgb(175, 175, 175);stroke-width:1px;}#chatgpt-mermaid-_r_1a6_ .flowchart-link{stroke:rgb(175, 175, 175);fill:none;}#chatgpt-mermaid-_r_1a6_ .edgeLabel{background-color:rgb(0, 0, 0);text-align:center;}#chatgpt-mermaid-_r_1a6_ .edgeLabel p{background-color:rgb(0, 0, 0);}#chatgpt-mermaid-_r_1a6_ .edgeLabel rect{opacity:0.5;background-color:rgb(0, 0, 0);fill:rgb(0, 0, 0);}#chatgpt-mermaid-_r_1a6_ .labelBkg{background-color:rgba(0, 0, 0, 0.5);}#chatgpt-mermaid-_r_1a6_ .cluster rect{fill:rgb(48, 48, 48);stroke:rgba(255, 255, 255, 0.15);stroke-width:1px;}#chatgpt-mermaid-_r_1a6_ .cluster text{fill:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1a6_ .cluster span{color:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1a6_ div.mermaidTooltip{position:absolute;text-align:center;max-width:200px;padding:2px;font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";font-size:12px;background:rgb(48, 48, 48);border:1px solid rgba(255, 255, 255, 0.15);border-radius:2px;pointer-events:none;z-index:100;}#chatgpt-mermaid-_r_1a6_ .flowchartTitleText{text-anchor:middle;font-size:18px;fill:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1a6_ rect.text{fill:none;stroke-width:0;}#chatgpt-mermaid-_r_1a6_ .icon-shape,#chatgpt-mermaid-_r_1a6_ .image-shape{background-color:rgb(0, 0, 0);text-align:center;}#chatgpt-mermaid-_r_1a6_ .icon-shape p,#chatgpt-mermaid-_r_1a6_ .image-shape p{background-color:rgb(0, 0, 0);padding:2px;}#chatgpt-mermaid-_r_1a6_ .icon-shape .label rect,#chatgpt-mermaid-_r_1a6_ .image-shape .label rect{opacity:0.5;background-color:rgb(0, 0, 0);fill:rgb(0, 0, 0);}#chatgpt-mermaid-_r_1a6_ .label-icon{display:inline-block;height:1em;overflow:visible;vertical-align:-0.125em;}#chatgpt-mermaid-_r_1a6_ .node .label-icon path{fill:currentColor;stroke:revert;stroke-width:revert;}#chatgpt-mermaid-_r_1a6_ .node .neo-node{stroke:rgb(31, 78, 148);}#chatgpt-mermaid-_r_1a6_ [data-look="neo"].node rect,#chatgpt-mermaid-_r_1a6_ [data-look="neo"].cluster rect,#chatgpt-mermaid-_r_1a6_ [data-look="neo"].node polygon{stroke:url(#chatgpt-mermaid-_r_1a6_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_1a6_ [data-look="neo"].swimlane.cluster rect{filter:none;}#chatgpt-mermaid-_r_1a6_ [data-look="neo"].node path{stroke:url(#chatgpt-mermaid-_r_1a6_-gradient);stroke-width:1px;}#chatgpt-mermaid-_r_1a6_ [data-look="neo"].node .outer-path{filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_1a6_ [data-look="neo"].node .neo-line path{stroke:rgb(31, 78, 148);filter:none;}#chatgpt-mermaid-_r_1a6_ [data-look="neo"].node circle{stroke:url(#chatgpt-mermaid-_r_1a6_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_1a6_ [data-look="neo"].node circle .state-start{fill:#000000;}#chatgpt-mermaid-_r_1a6_ [data-look="neo"].icon-shape .icon{fill:url(#chatgpt-mermaid-_r_1a6_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_1a6_ [data-look="neo"].icon-shape .icon-neo path{stroke:url(#chatgpt-mermaid-_r_1a6_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_1a6_ .node text{font-size:14px;font-weight:600;letter-spacing:normal;fill:rgb(153, 206, 255);}#chatgpt-mermaid-_r_1a6_ .edgeLabels text{font-size:13px;font-weight:600;letter-spacing:-0.08px;fill:rgb(153, 206, 255);}#chatgpt-mermaid-_r_1a6_ .node tspan[font-weight="normal"],#chatgpt-mermaid-_r_1a6_ .edgeLabels tspan[font-weight="normal"]{font-weight:600;}#chatgpt-mermaid-_r_1a6_ .edgeLabel .label rect{opacity:1;rx:13px;ry:13px;fill:rgb(0, 14, 26);stroke:rgb(26, 62, 95);stroke-width:1px;}#chatgpt-mermaid-_r_1a6_ .node rect,#chatgpt-mermaid-_r_1a6_ .node circle,#chatgpt-mermaid-_r_1a6_ .node ellipse,#chatgpt-mermaid-_r_1a6_ .node polygon,#chatgpt-mermaid-_r_1a6_ .node path{fill:rgb(0, 40, 77);stroke:rgba(255, 255, 255, 0.1);stroke-width:1px;}#chatgpt-mermaid-_r_1a6_ .node rect{rx:16px;ry:16px;}#chatgpt-mermaid-_r_1a6_ .mermaid-decision .label-container{fill:rgb(0, 14, 26);stroke:rgb(26, 62, 95);stroke-dasharray:2,2;}#chatgpt-mermaid-_r_1a6_ .edgePaths .flowchart-link{stroke:rgb(175, 175, 175);stroke-width:1px;stroke-linecap:round;stroke-linejoin:round;}#chatgpt-mermaid-_r_1a6_ .marker{fill:rgb(175, 175, 175);stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_1a6_ :root{--mermaid-font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";}Start Member RegistrationRegistration channelAuthenticated userSelect or create managerrelationshipValidate staff permissionsValidate registration dataCheck duplicate memberPotential duplicate?Review possible duplicatesGenerate Member NumberAuthorized to proceed?Stop registrationCreate MemberCreate MemberUser linkCreate MemberRegistrationCreate tenant association ifapplicableCreate branch assignment ifapplicableRecord initial status historyPublish MemberCreated eventSelfFamily managedBureau assistedYesNoNoYes

### **Functional requirements**

| ID  | Requirement  |
| MEM-REG-001  | The system shall support self-registration.  |
| MEM-REG-002  | The system shall support family-managed registration.  |
| MEM-REG-003  | The system shall support bureau-assisted registration.  |
| MEM-REG-004  | The system shall validate the acting user's permission before creating a member.  |
| MEM-REG-005  | The system shall generate a unique member number.  |
| MEM-REG-006  | The system shall assign an initial member status according to the registration policy.  |
| MEM-REG-007  | The system shall create the corresponding MemberUser relationship.  |
| MEM-REG-008  | The system shall record the registration source and channel.  |
| MEM-REG-009  | The system shall associate the member with a tenant when registration occurs through a tenant.  |
| MEM-REG-010  | The system shall assign a branch only when a valid branch is selected or required by policy.  |
| MEM-REG-011  | The system shall record the initial status history.  |
| MEM-REG-012  | The system shall prevent duplicate member creation through concurrent requests and idempotent registration handling.  |
| MEM-REG-013  | The system shall publish a MemberCreated event after the transaction is successfully committed.  |

### **Duplicate detection**

Duplicate detection must be treated as a review process, not as an assumption that two records are the same person.

Possible matching indicators:

-
Existing linked Identity account.

-
Same verified contact reference, where access is authorized.

-
Existing member number.

-
Bureau's external member reference.

-
Potential duplicate details from Profile, after Profile has been created.

Rules:

-
Member number duplicates are always rejected.

-
External member references must be unique within their applicable tenant/branch scope.

-
Similar profile information may generate a duplicate warning.

-
The system must not automatically merge two members based on a name or phone match.

-
Duplicate review must be permission-controlled.

-
A confirmed duplicate is resolved through the merge workflow.

## **5.2 Member lifecycle**

Recommended lifecycle:

#chatgpt-mermaid-_r_1ad_{font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";font-size:16px;fill:rgb(237, 237, 237);}@keyframes edge-animation-frame{from{stroke-dashoffset:0;}}@keyframes dash{to{stroke-dashoffset:0;}}#chatgpt-mermaid-_r_1ad_ .edge-animation-slow{stroke-dasharray:9,5!important;stroke-dashoffset:900;animation:dash 50s linear infinite;stroke-linecap:round;}#chatgpt-mermaid-_r_1ad_ .edge-animation-fast{stroke-dasharray:9,5!important;stroke-dashoffset:900;animation:dash 20s linear infinite;stroke-linecap:round;}#chatgpt-mermaid-_r_1ad_ .error-icon{fill:rgb(48, 48, 48);}#chatgpt-mermaid-_r_1ad_ .error-text{fill:rgb(237, 237, 237);stroke:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1ad_ .edge-thickness-normal{stroke-width:1px;}#chatgpt-mermaid-_r_1ad_ .edge-thickness-thick{stroke-width:3.5px;}#chatgpt-mermaid-_r_1ad_ .edge-pattern-solid{stroke-dasharray:0;}#chatgpt-mermaid-_r_1ad_ .edge-thickness-invisible{stroke-width:0;fill:none;}#chatgpt-mermaid-_r_1ad_ .edge-pattern-dashed{stroke-dasharray:3;}#chatgpt-mermaid-_r_1ad_ .edge-pattern-dotted{stroke-dasharray:2;}#chatgpt-mermaid-_r_1ad_ .marker{fill:rgb(175, 175, 175);stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_1ad_ .marker.cross{stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_1ad_ svg{font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";font-size:16px;}#chatgpt-mermaid-_r_1ad_ p{margin:0;}#chatgpt-mermaid-_r_1ad_ defs [id$="-barbEnd"]{fill:rgb(175, 175, 175);stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_1ad_ g.stateGroup text{fill:rgb(31, 78, 148);stroke:none;font-size:10px;}#chatgpt-mermaid-_r_1ad_ g.stateGroup text{fill:rgb(237, 237, 237);stroke:none;font-size:10px;}#chatgpt-mermaid-_r_1ad_ g.stateGroup .state-title{font-weight:bolder;fill:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1ad_ g.stateGroup rect{fill:rgb(9, 23, 44);stroke:rgb(31, 78, 148);}#chatgpt-mermaid-_r_1ad_ g.stateGroup line{stroke:rgb(175, 175, 175);stroke-width:1;}#chatgpt-mermaid-_r_1ad_ .transition{stroke:rgb(175, 175, 175);stroke-width:1;fill:none;}#chatgpt-mermaid-_r_1ad_ .stateGroup .composit{fill:transparent;border-bottom:1px;}#chatgpt-mermaid-_r_1ad_ .stateGroup .alt-composit{fill:#e0e0e0;border-bottom:1px;}#chatgpt-mermaid-_r_1ad_ .state-note{stroke:rgb(58, 132, 63);fill:rgb(48, 48, 48);}#chatgpt-mermaid-_r_1ad_ .state-note text{fill:rgb(237, 237, 237);stroke:none;font-size:10px;}#chatgpt-mermaid-_r_1ad_ .stateLabel .box{stroke:none;stroke-width:0;fill:rgb(9, 23, 44);opacity:0.5;}#chatgpt-mermaid-_r_1ad_ .edgeLabel .label rect{fill:rgb(9, 23, 44);opacity:0.5;}#chatgpt-mermaid-_r_1ad_ .edgeLabel{background-color:rgb(0, 0, 0);text-align:center;}#chatgpt-mermaid-_r_1ad_ .edgeLabel p{background-color:rgb(0, 0, 0);}#chatgpt-mermaid-_r_1ad_ .edgeLabel rect{opacity:0.5;background-color:rgb(0, 0, 0);fill:rgb(0, 0, 0);}#chatgpt-mermaid-_r_1ad_ .edgeLabel .label text{fill:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1ad_ .label div .edgeLabel{color:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1ad_ .stateLabel text{fill:rgb(237, 237, 237);font-size:10px;font-weight:bold;}#chatgpt-mermaid-_r_1ad_ .node circle.state-start{fill:rgb(175, 175, 175);stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_1ad_ .node .fork-join{fill:rgb(175, 175, 175);stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_1ad_ .node circle.state-end{fill:rgb(31, 78, 148);stroke:transparent;stroke-width:1.5;}#chatgpt-mermaid-_r_1ad_ .end-state-inner{fill:transparent;stroke-width:1.5;}#chatgpt-mermaid-_r_1ad_ .node rect{fill:rgb(9, 23, 44);stroke:rgb(31, 78, 148);stroke-width:1px;}#chatgpt-mermaid-_r_1ad_ .node polygon{fill:rgb(9, 23, 44);stroke:rgb(31, 78, 148);stroke-width:1px;}#chatgpt-mermaid-_r_1ad_ [id$="-barbEnd"]{fill:rgb(175, 175, 175);}#chatgpt-mermaid-_r_1ad_ .statediagram-cluster rect{fill:rgb(9, 23, 44);stroke:rgb(31, 78, 148);stroke-width:1px;}#chatgpt-mermaid-_r_1ad_ .cluster-label,#chatgpt-mermaid-_r_1ad_ .nodeLabel{color:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1ad_ .statediagram-cluster rect.outer{rx:5px;ry:5px;}#chatgpt-mermaid-_r_1ad_ .statediagram-state .divider{stroke:rgb(31, 78, 148);}#chatgpt-mermaid-_r_1ad_ .statediagram-state .title-state{rx:5px;ry:5px;}#chatgpt-mermaid-_r_1ad_ .statediagram-cluster.statediagram-cluster .inner{fill:transparent;}#chatgpt-mermaid-_r_1ad_ .statediagram-cluster.statediagram-cluster-alt .inner{fill:rgb(48, 48, 48);}#chatgpt-mermaid-_r_1ad_ .statediagram-cluster .inner{rx:0;ry:0;}#chatgpt-mermaid-_r_1ad_ .statediagram-state rect.basic{rx:5px;ry:5px;}#chatgpt-mermaid-_r_1ad_ .statediagram-state rect.divider{stroke-dasharray:10,10;fill:rgb(48, 48, 48);}#chatgpt-mermaid-_r_1ad_ .note-edge{stroke-dasharray:5;}#chatgpt-mermaid-_r_1ad_ .statediagram-note rect{fill:rgb(48, 48, 48);stroke:rgb(58, 132, 63);stroke-width:1px;rx:0;ry:0;}#chatgpt-mermaid-_r_1ad_ .statediagram-note rect{fill:rgb(48, 48, 48);stroke:rgb(58, 132, 63);stroke-width:1px;rx:0;ry:0;}#chatgpt-mermaid-_r_1ad_ .statediagram-note text{fill:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1ad_ .statediagram-note .nodeLabel{color:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1ad_ .statediagram .edgeLabel{color:red;}#chatgpt-mermaid-_r_1ad_ [id$="-dependencyStart"],#chatgpt-mermaid-_r_1ad_ [id$="-dependencyEnd"]{fill:rgb(175, 175, 175);stroke:rgb(175, 175, 175);stroke-width:1;}#chatgpt-mermaid-_r_1ad_ .statediagramTitleText{text-anchor:middle;font-size:18px;fill:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1ad_ [data-look="neo"].statediagram-cluster rect{fill:rgb(9, 23, 44);stroke:url(#chatgpt-mermaid-_r_1ad_-gradient);stroke-width:1;}#chatgpt-mermaid-_r_1ad_ [data-look="neo"].statediagram-cluster rect.outer{rx:5px;ry:5px;filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_1ad_ .node .neo-node{stroke:rgb(31, 78, 148);}#chatgpt-mermaid-_r_1ad_ [data-look="neo"].node rect,#chatgpt-mermaid-_r_1ad_ [data-look="neo"].cluster rect,#chatgpt-mermaid-_r_1ad_ [data-look="neo"].node polygon{stroke:url(#chatgpt-mermaid-_r_1ad_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_1ad_ [data-look="neo"].swimlane.cluster rect{filter:none;}#chatgpt-mermaid-_r_1ad_ [data-look="neo"].node path{stroke:url(#chatgpt-mermaid-_r_1ad_-gradient);stroke-width:1px;}#chatgpt-mermaid-_r_1ad_ [data-look="neo"].node .outer-path{filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_1ad_ [data-look="neo"].node .neo-line path{stroke:rgb(31, 78, 148);filter:none;}#chatgpt-mermaid-_r_1ad_ [data-look="neo"].node circle{stroke:url(#chatgpt-mermaid-_r_1ad_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_1ad_ [data-look="neo"].node circle .state-start{fill:#000000;}#chatgpt-mermaid-_r_1ad_ [data-look="neo"].icon-shape .icon{fill:url(#chatgpt-mermaid-_r_1ad_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_1ad_ [data-look="neo"].icon-shape .icon-neo path{stroke:url(#chatgpt-mermaid-_r_1ad_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_1ad_ :root{--mermaid-font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";}PendingActiveIncompleteSuspendedInactiveClosureRequestedClosedDeletionRequestedRegistration approvedRequired onboardingincompleteOnboarding completedAuthorized suspensionReinstatementMember becomes inactiveReactivationClosure requestedRequest rejected/cancelledClosure approvedDeletion requestedRequest rejected/cancelledApproved closure workflow

The states above are business membership states, not Identity account states.

### **Member status definitions**

| Status  | Meaning  | Member access  |
| PENDING  | Registration initiated but not activated  | Limited  |
| INCOMPLETE  | Required onboarding steps remain  | Limited  |
| ACTIVE  | Membership is operational  | According to access and subscription rules  |
| INACTIVE  | Membership temporarily inactive  | Restricted  |
| SUSPENDED  | Membership suspended by authorized action  | Restricted  |
| CLOSURE_REQUESTED  | Closure under review  | Restricted according to policy  |
| DELETION_REQUESTED  | Deletion request under review  | Restricted according to policy  |
| CLOSED  | Membership closed  | No normal membership operations  |
| MERGED  | Record merged into another member  | Read-only resolution to target  |
MERGED is a terminal record state, not a normal status transition.

### **Status transition requirements**

| ID  | From  | To  | Authorized actor  |
| MEM-LIFE-001  | Pending  | Active  | System or authorized administrator  |
| MEM-LIFE-002  | Pending  | Incomplete  | System  |
| MEM-LIFE-003  | Incomplete  | Active  | System or authorized staff  |
| MEM-LIFE-004  | Active  | Suspended  | Authorized administrator  |
| MEM-LIFE-005  | Suspended  | Active  | Authorized administrator  |
| MEM-LIFE-006  | Active  | Inactive  | Member or authorized administrator, according to policy  |
| MEM-LIFE-007  | Inactive  | Active  | Member or authorized administrator, according to policy  |
| MEM-LIFE-008  | Active  | Closure Requested  | Authorized member manager  |
| MEM-LIFE-009  | Closure Requested  | Closed  | Authorized reviewer  |
| MEM-LIFE-010  | Active  | Deletion Requested  | Authorized member manager  |
| MEM-LIFE-011  | Deletion Requested  | Closed  | Approved privacy workflow  |
| MEM-LIFE-012  | Active  | Merged  | Authorized duplicate-resolution process  |
Every transition must validate:

-
Current status.

-
Requested new status.

-
Acting user's permission.

-
Tenant and branch scope.

-
Required reason.

-
Related business constraints.

-
Any pending financial or legal restrictions where applicable.

Every successful transition must create a MemberStatusHistory record.

## **5.3 Member-user linking**

The system must support these examples:

**Example A - Self-managed member**

**Identity User: Person A**

SELF relationship

**Member: Person A**

**Example B - Parent-managed member**

**Identity User: Parent**

**Identity User: Daughter**

PARENT / SELF relationships

**Member: Daughter**

Requirements:

-
One Identity user can be linked to multiple members.

-
One Member can be linked to multiple Identity users.

-
Each link must specify a relationship type.

-
Each link must have a status.

-
The system must support revoking a link.

-
The system must not assume that a parent relationship grants profile editing permission.

-
The member must be able to request removal of delegated access, subject to legal/guardian policy.

-
Staff-created links must record the staff actor and reason.

-
A user who is linked to a member must still pass the relevant permission checks.

### **Access examples**

| Relationship  | Membership access  | Profile access  |
| Self  | Own membership operations  | Own profile permissions  |
| Parent  | Only explicitly granted actions  | Only explicitly granted actions  |
| Guardian  | Based on verified authority and grants  | Based on verified authority and grants  |
| Representative  | Limited delegated operations  | Only if separately granted  |
| Bureau staff  | Tenant/branch-scoped operations  | Profile permissions separately evaluated  |

## **5.4 Tenant and branch association**

Requirements:

-
A member created through a bureau must be associated with the creating tenant.

-
A member may be associated with another tenant only through an approved membership process.

-
Branch assignment must reference a branch belonging to the selected tenant.

-
Branch transfers must retain historical assignment records.

-
Tenant transfers must retain the previous tenant relationship.

-
Tenant membership must not automatically grant subscription entitlements.

-
Branch assignment must not automatically grant matchmaker assignment.

-
A member's cross-tenant visibility must follow explicit business policy and Privacy/Safety rules.

### **Branch transfer workflow**

#chatgpt-mermaid-_r_1b9_{font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";font-size:16px;fill:rgb(237, 237, 237);}@keyframes edge-animation-frame{from{stroke-dashoffset:0;}}@keyframes dash{to{stroke-dashoffset:0;}}#chatgpt-mermaid-_r_1b9_ .edge-animation-slow{stroke-dasharray:9,5!important;stroke-dashoffset:900;animation:dash 50s linear infinite;stroke-linecap:round;}#chatgpt-mermaid-_r_1b9_ .edge-animation-fast{stroke-dasharray:9,5!important;stroke-dashoffset:900;animation:dash 20s linear infinite;stroke-linecap:round;}#chatgpt-mermaid-_r_1b9_ .error-icon{fill:rgb(48, 48, 48);}#chatgpt-mermaid-_r_1b9_ .error-text{fill:rgb(237, 237, 237);stroke:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1b9_ .edge-thickness-normal{stroke-width:1px;}#chatgpt-mermaid-_r_1b9_ .edge-thickness-thick{stroke-width:3.5px;}#chatgpt-mermaid-_r_1b9_ .edge-pattern-solid{stroke-dasharray:0;}#chatgpt-mermaid-_r_1b9_ .edge-thickness-invisible{stroke-width:0;fill:none;}#chatgpt-mermaid-_r_1b9_ .edge-pattern-dashed{stroke-dasharray:3;}#chatgpt-mermaid-_r_1b9_ .edge-pattern-dotted{stroke-dasharray:2;}#chatgpt-mermaid-_r_1b9_ .marker{fill:rgb(175, 175, 175);stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_1b9_ .marker.cross{stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_1b9_ svg{font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";font-size:16px;}#chatgpt-mermaid-_r_1b9_ p{margin:0;}#chatgpt-mermaid-_r_1b9_ .label{font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";color:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1b9_ .cluster-label text{fill:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1b9_ .cluster-label span{color:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1b9_ .cluster-label span p{background-color:transparent;}#chatgpt-mermaid-_r_1b9_ .label text,#chatgpt-mermaid-_r_1b9_ span{fill:rgb(237, 237, 237);color:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1b9_ .node rect,#chatgpt-mermaid-_r_1b9_ .node circle,#chatgpt-mermaid-_r_1b9_ .node ellipse,#chatgpt-mermaid-_r_1b9_ .node polygon,#chatgpt-mermaid-_r_1b9_ .node path{fill:rgb(9, 23, 44);stroke:rgb(31, 78, 148);stroke-width:1px;}#chatgpt-mermaid-_r_1b9_ .rough-node .label text,#chatgpt-mermaid-_r_1b9_ .node .label text,#chatgpt-mermaid-_r_1b9_ .image-shape .label,#chatgpt-mermaid-_r_1b9_ .icon-shape .label{text-anchor:middle;}#chatgpt-mermaid-_r_1b9_ .node .katex path{fill:#000;stroke:#000;stroke-width:1px;}#chatgpt-mermaid-_r_1b9_ .rough-node .label,#chatgpt-mermaid-_r_1b9_ .node .label,#chatgpt-mermaid-_r_1b9_ .image-shape .label,#chatgpt-mermaid-_r_1b9_ .icon-shape .label{text-align:center;}#chatgpt-mermaid-_r_1b9_ .node.clickable{cursor:pointer;}#chatgpt-mermaid-_r_1b9_ .root .anchor path{fill:rgb(175, 175, 175)!important;stroke-width:0;stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_1b9_ .arrowheadPath{fill:rgb(175, 175, 175);}#chatgpt-mermaid-_r_1b9_ .edgePath .path{stroke:rgb(175, 175, 175);stroke-width:1px;}#chatgpt-mermaid-_r_1b9_ .flowchart-link{stroke:rgb(175, 175, 175);fill:none;}#chatgpt-mermaid-_r_1b9_ .edgeLabel{background-color:rgb(0, 0, 0);text-align:center;}#chatgpt-mermaid-_r_1b9_ .edgeLabel p{background-color:rgb(0, 0, 0);}#chatgpt-mermaid-_r_1b9_ .edgeLabel rect{opacity:0.5;background-color:rgb(0, 0, 0);fill:rgb(0, 0, 0);}#chatgpt-mermaid-_r_1b9_ .labelBkg{background-color:rgba(0, 0, 0, 0.5);}#chatgpt-mermaid-_r_1b9_ .cluster rect{fill:rgb(48, 48, 48);stroke:rgba(255, 255, 255, 0.15);stroke-width:1px;}#chatgpt-mermaid-_r_1b9_ .cluster text{fill:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1b9_ .cluster span{color:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1b9_ div.mermaidTooltip{position:absolute;text-align:center;max-width:200px;padding:2px;font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";font-size:12px;background:rgb(48, 48, 48);border:1px solid rgba(255, 255, 255, 0.15);border-radius:2px;pointer-events:none;z-index:100;}#chatgpt-mermaid-_r_1b9_ .flowchartTitleText{text-anchor:middle;font-size:18px;fill:rgb(237, 237, 237);}#chatgpt-mermaid-_r_1b9_ rect.text{fill:none;stroke-width:0;}#chatgpt-mermaid-_r_1b9_ .icon-shape,#chatgpt-mermaid-_r_1b9_ .image-shape{background-color:rgb(0, 0, 0);text-align:center;}#chatgpt-mermaid-_r_1b9_ .icon-shape p,#chatgpt-mermaid-_r_1b9_ .image-shape p{background-color:rgb(0, 0, 0);padding:2px;}#chatgpt-mermaid-_r_1b9_ .icon-shape .label rect,#chatgpt-mermaid-_r_1b9_ .image-shape .label rect{opacity:0.5;background-color:rgb(0, 0, 0);fill:rgb(0, 0, 0);}#chatgpt-mermaid-_r_1b9_ .label-icon{display:inline-block;height:1em;overflow:visible;vertical-align:-0.125em;}#chatgpt-mermaid-_r_1b9_ .node .label-icon path{fill:currentColor;stroke:revert;stroke-width:revert;}#chatgpt-mermaid-_r_1b9_ .node .neo-node{stroke:rgb(31, 78, 148);}#chatgpt-mermaid-_r_1b9_ [data-look="neo"].node rect,#chatgpt-mermaid-_r_1b9_ [data-look="neo"].cluster rect,#chatgpt-mermaid-_r_1b9_ [data-look="neo"].node polygon{stroke:url(#chatgpt-mermaid-_r_1b9_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_1b9_ [data-look="neo"].swimlane.cluster rect{filter:none;}#chatgpt-mermaid-_r_1b9_ [data-look="neo"].node path{stroke:url(#chatgpt-mermaid-_r_1b9_-gradient);stroke-width:1px;}#chatgpt-mermaid-_r_1b9_ [data-look="neo"].node .outer-path{filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_1b9_ [data-look="neo"].node .neo-line path{stroke:rgb(31, 78, 148);filter:none;}#chatgpt-mermaid-_r_1b9_ [data-look="neo"].node circle{stroke:url(#chatgpt-mermaid-_r_1b9_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_1b9_ [data-look="neo"].node circle .state-start{fill:#000000;}#chatgpt-mermaid-_r_1b9_ [data-look="neo"].icon-shape .icon{fill:url(#chatgpt-mermaid-_r_1b9_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_1b9_ [data-look="neo"].icon-shape .icon-neo path{stroke:url(#chatgpt-mermaid-_r_1b9_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_1b9_ .node text{font-size:14px;font-weight:600;letter-spacing:normal;fill:rgb(153, 206, 255);}#chatgpt-mermaid-_r_1b9_ .edgeLabels text{font-size:13px;font-weight:600;letter-spacing:-0.08px;fill:rgb(153, 206, 255);}#chatgpt-mermaid-_r_1b9_ .node tspan[font-weight="normal"],#chatgpt-mermaid-_r_1b9_ .edgeLabels tspan[font-weight="normal"]{font-weight:600;}#chatgpt-mermaid-_r_1b9_ .edgeLabel .label rect{opacity:1;rx:13px;ry:13px;fill:rgb(0, 14, 26);stroke:rgb(26, 62, 95);stroke-width:1px;}#chatgpt-mermaid-_r_1b9_ .node rect,#chatgpt-mermaid-_r_1b9_ .node circle,#chatgpt-mermaid-_r_1b9_ .node ellipse,#chatgpt-mermaid-_r_1b9_ .node polygon,#chatgpt-mermaid-_r_1b9_ .node path{fill:rgb(0, 40, 77);stroke:rgba(255, 255, 255, 0.1);stroke-width:1px;}#chatgpt-mermaid-_r_1b9_ .node rect{rx:16px;ry:16px;}#chatgpt-mermaid-_r_1b9_ .mermaid-decision .label-container{fill:rgb(0, 14, 26);stroke:rgb(26, 62, 95);stroke-dasharray:2,2;}#chatgpt-mermaid-_r_1b9_ .edgePaths .flowchart-link{stroke:rgb(175, 175, 175);stroke-width:1px;stroke-linecap:round;stroke-linejoin:round;}#chatgpt-mermaid-_r_1b9_ .marker{fill:rgb(175, 175, 175);stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_1b9_ :root{--mermaid-font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";}Request branch transferValidate current membershipValidate source and destinationtenantSame tenant?Start tenant transfer workflowCheck transfer permissionAuthorized?RejectClose previous branchassignmentCreate new branch assignmentRecord transfer reasonPublishMemberBranchTransferredNoYesNoYes

## **5.5 Member ownership and delegated access**

The Member brick must distinguish:

-
**Record ownership:** The business person represented by the Member record.

-
**Account manager:** Identity user authorized to manage the record.

-
**Tenant owner:** Bureau that provides membership services.

-
**Branch operator:** Branch staff authorized to perform scoped operations.

-
**Matchmaker:** Staff assigned to provide matchmaking services, managed by Brick 12.

No one of these roles should automatically imply the others.

The system must support:

-
Grant access.

-
Modify access scope.

-
Set expiry.

-
Revoke access.

-
View current grants.

-
View access history.

-
Record the reason for sensitive access changes.

## **5.6 Member closure and deletion**

A closure is not the same as deletion.

**Closure:**

-
Stops normal membership operations.

-
Retains records required for business history and applicable obligations.

-
May be reversible through an authorized process.

-
Must not automatically delete Identity or Profile data.

**Deletion/anonymization:**

-
Must be coordinated with Privacy/Safety.

-
Must consider legal, contractual, financial, and audit retention obligations.

-
Must handle linked records owned by other bricks.

-
Must record the completion outcome.

-
Must not silently delete payment or financial records that require retention.

## **5.7 Member merge**

The system must support an authorized administrator resolving duplicate Member records.

Merge requirements:

-
Select source member.

-
Select target member.

-
Verify both records belong to an allowed merge scope.

-
Show related users, tenant associations, profile references, subscriptions, and operational dependencies.

-
Validate whether the source can be merged.

-
Obtain confirmation.

-
Execute a controlled merge plan.

-
Create MemberMergeHistory.

-
Mark the source as MERGED.

-
Publish MemberMerged event.

-
Ensure subsequent reads resolve the source to the target where appropriate.

Do not merge financial transactions or overwrite profile data automatically. Each owning brick must provide its own merge strategy.

## **5.8 Member event requirements**

| Event  | Trigger  | Consumers  |
| MemberCreated  | Member created  | Profile, Tenant, Notification  |
| MemberActivated  | Member activated  | Profile, Subscription, Notification  |
| MemberSuspended  | Member suspended  | Search, Matching, Chat, Admin  |
| MemberReactivated  | Member reactivated  | Search, Matching, Notification  |
| MemberInactivated  | Member inactivated  | Search, Matching  |
| MemberClosed  | Member closed  | Profile, Subscription, CRM, PrivacySafety  |
| MemberUserLinked  | Identity user linked  | Identity integration, Notification  |
| MemberUserUnlinked  | Link revoked  | Identity integration, Notification  |
| MemberTenantAssociated  | Tenant association created  | Tenant, Branch  |
| MemberTenantTransferred  | Tenant membership transferred  | Tenant, Branch, CRM  |
| MemberBranchTransferred  | Branch changed  | Branch, Matchmaker, CRM  |
| MemberAccessGranted  | Delegated access granted  | Audit, Notification  |
| MemberAccessRevoked  | Delegated access revoked  | Audit, Notification  |
| MemberMerged  | Duplicate member merged  | Profile, Subscription, CRM, Search  |
| MemberDeletionRequested  | Deletion request created  | PrivacySafety, Admin  |
Events must be published only after the originating database transaction commits. Use a transactional outbox pattern to prevent lost events.

# **6. API requirements**

Base route:

```
/api/v1/members
```


## **6.1 Member APIs**

| Method  | Endpoint  | Purpose  |
| POST  | /  | Create member  |
| GET  | /{memberId}  | Get member details  |
| GET  | /by-number/{memberNumber}  | Find by member number  |
| GET  | /me  | Get member records accessible to current user  |
| PATCH  | /{memberId}  | Update permitted member properties  |
| POST  | /{memberId}/activate  | Activate member  |
| POST  | /{memberId}/suspend  | Suspend member  |
| POST  | /{memberId}/reactivate  | Reactivate member  |
| POST  | /{memberId}/inactivate  | Inactivate member  |
| POST  | /{memberId}/close  | Close membership  |
| GET  | /{memberId}/status-history  | View lifecycle history  |

## **6.2 Member-user APIs**

| Method  | Endpoint  | Purpose  |
| GET  | /{memberId}/users  | List linked users  |
| POST  | /{memberId}/users  | Link Identity user  |
| PATCH  | /{memberId}/users/{linkId}  | Update relationship/access flags  |
| DELETE  | /{memberId}/users/{linkId}  | Revoke user link  |
| POST  | /{memberId}/users/{linkId}/resend-invitation  | Resend invitation, if supported  |

## **6.3 Tenant and branch APIs**

| Method  | Endpoint  | Purpose  |
| GET  | /{memberId}/tenants  | List tenant associations  |
| POST  | /{memberId}/tenants  | Associate with tenant  |
| POST  | /{memberId}/tenants/{tenantMembershipId}/transfer  | Transfer tenant membership  |
| GET  | /{memberId}/branches/history  | Branch assignment history  |
| POST  | /{memberId}/branches  | Assign branch  |
| POST  | /{memberId}/branches/transfer  | Transfer branch  |

## **6.4 Registration and administration APIs**

| Method  | Endpoint  | Purpose  |
| POST  | /registrations  | Create registration  |
| GET  | /registrations/{id}  | Registration details  |
| GET  | /sources  | List registration sources  |
| POST  | /sources  | Create source  |
| PATCH  | /sources/{id}  | Update source  |
| GET  | /search  | Search members  |
| POST  | /{memberId}/merge  | Merge duplicate member  |
| POST  | /{memberId}/deletion-requests  | Request deletion  |
| GET  | /{memberId}/deletion-requests  | View deletion requests  |
| POST  | /{memberId}/deletion-requests/{requestId}/review  | Review request  |
Every API must enforce authentication, authorization, tenant scope, validation, and audit rules.

## **6.5 Example create-member request**

```
{
  "memberType": "FAMILY_MANAGED",
  "registrationChannel": "WEB",
  "memberSourceCode": "WEBSITE",
  "tenantId": null,
  "primaryManager": {
    "identityUserId": "identity-user-guid",
    "relationshipType": "PARENT"
  }
}
```

This example represents the member registration metadata. The actual person-specific biodata is created separately through Brick 03 - Profile.

For bureau-assisted creation, the server must derive the tenant and branch scope from the authorized user's context rather than blindly accepting arbitrary IDs from the request.

## **6.6 Example create-member response**

```
{
  "id": "internal-member-guid",
  "publicId": "public-member-guid",
  "memberNumber": "MBR-000125",
  "memberType": "FAMILY_MANAGED",
  "memberStatus": "PENDING",
  "registrationDate": "2026-12-02T04:30:00Z",
  "tenant": null,
  "primaryManager": {
    "identityUserId": "identity-user-guid",
    "relationshipType": "PARENT"
  }
}
```

The response must not expose internal security details, password data, private profile data, or unauthorized tenant information.

# **7. Frontend requirements - React + TypeScript**

The Member brick needs three main user experiences:

-
Member portal - users view and manage their memberships.

-
Family/representative management - authorized users manage linked member records.

-
Bureau administration - authorized staff create, manage, transfer, and close memberships.

## **7.1 Frontend module structure**

```
02.Member
│
├── MemberRegistration
│   ├── SelfRegistration
│   ├── FamilyManagedRegistration
│   └── BureauAssistedRegistration
│
├── MemberPortal
│   ├── MemberDashboard
│   ├── MyMemberships
│   ├── MemberDetails
│   ├── MemberStatus
│   └── MemberHistory
│
├── MemberManagement
│   ├── MemberList
│   ├── MemberDetails
│   ├── CreateMember
│   ├── EditMember
│   ├── MemberStatusManagement
│   ├── MemberClosure
│   └── MemberMerge
│
├── MemberUserManagement
│   ├── LinkedUsers
│   ├── LinkUser
│   ├── EditUserAccess
│   └── RevokeAccess
│
├── MemberTenantManagement
│   ├── TenantAssociations
│   ├── BranchAssignments
│   └── TransferMembership
│
├── MemberConsent
│   ├── ConsentHistory
│   └── ConsentManagement
│
├── MemberAdministration
│   ├── RegistrationSources
│   ├── MemberTags
│   ├── NumberConfiguration
│   └── MemberConfiguration
│
└── Shared
    ├── MemberApi
    ├── MemberProvider
    ├── MemberSelector
    ├── MemberStatusBadge
    └── MemberPermissionGuard
```


## **7.2 Member registration screens**

Onboarding for SaaS app by Shoghi Bagul on Dribbble

**Screen 01 - Self-registration**

Fields:

-
Registration type

-
Registration source

-
Required consent

-
Logged-in Identity user

Actions: Continue, Submit registration.

Adding Family Members - Bot MD Help

**Screen 02 - Family-managed registration**

Fields:

-
Member type

-
Manager relationship

-
Primary manager

-
Optional additional authorized user

Actions: Create member, Link another user.

Odoo Multi Branch Base - WebKul

**Screen 03 - Bureau-assisted registration**

Fields:

-
Registration channel

-
Member source

-
Tenant/branch context

-
Primary account manager

-
Member type

Actions: Create member, Save draft.

### **Registration UI requirements**

-
Registration must be a step-based flow.

-
Display the selected registration type.

-
Show only the fields applicable to that registration type.

-
Display a duplicate warning when potential duplicates are found.

-
Do not expose another member's details in duplicate warnings without authorization.

-
Allow saving incomplete registration only if the business policy supports it.

-
Show generated member number after successful creation.

-
Provide a link to continue to Profile creation.

## **7.3 Member dashboard**

The member dashboard should display:

How It Works, SNSYS

http://snsys.ai

**Dashboard information**

| Component  | Data  |
| Member number  | Unique membership identifier  |
| Member status  | Current lifecycle status  |
| Registration date  | Registration date  |
| Primary manager  | Authorized manager  |
| Tenant  | Primary bureau, if applicable  |
| Branch  | Current branch, if applicable  |
| Linked users  | Authorized linked accounts  |
| Profile link  | Navigate to Brick 03  |
| Membership history  | Recent lifecycle events  |
Do not display subscription plan status here as an independently maintained Member property. Retrieve that information from Brick 14.

## **7.4 Member list screen**

Member Data Management Software for Associations | Jambo

jambo.in

### **Table columns**

| Column  | Display  |
| Member number  | MBR-000125  |
| Member type  | Family-managed  |
| Member status  | Active  |
| Registration source  | Website  |
| Tenant  | Bureau name  |
| Branch  | Branch name  |
| Registration date  | Date  |
| Primary manager  | Manager name, if authorized  |
| Actions  | View/Edit/Transfer/Suspend  |

### **Filters**

-
Member number.

-
Member type.

-
Member status.

-
Registration date range.

-
Registration channel.

-
Registration source.

-
Tenant.

-
Branch.

-
Primary manager.

-
Tags.

### **Required functionality**

-
Server-side pagination.

-
Server-side sorting.

-
Server-side filtering.

-
Debounced search.

-
Column visibility configuration.

-
Export with permission control.

-
Loading, empty, error, and unauthorized states.

-
Tenant and branch data isolation.

-
Bulk actions only for explicitly supported operations.

## **7.5 Member details screen**

Recommended tabs:

```
Member Details
│
├── Overview
├── Linked Users
├── Tenant Associations
├── Branch History
├── Registration Details
├── Member Relationships
├── Consent History
├── Tags
├── Status History
├── Access Grants
└── Audit History
```

The Profile tab should be a navigation link to Brick 03 rather than a second implementation of profile editing.

### **Available actions**

| Action  | Permission  |
| Edit member  | MEMBER.UPDATE  |
| Activate  | MEMBER.ACTIVATE  |
| Suspend  | MEMBER.SUSPEND  |
| Reactivate  | MEMBER.REACTIVATE  |
| Close membership  | MEMBER.CLOSE  |
| Link user  | MEMBER.USER.LINK  |
| Revoke user link  | MEMBER.USER.REVOKE  |
| Transfer branch  | MEMBER.BRANCH.TRANSFER  |
| Transfer tenant  | MEMBER.TENANT.TRANSFER  |
| Merge duplicate  | MEMBER.MERGE  |
| View history  | MEMBER.HISTORY.VIEW  |
Actions must be hidden or disabled according to the effective permissions returned by the backend. Backend authorization remains mandatory.

## **7.6 Linked user management screen**

Getting started with account hierarchies

http://developers.frontegg.com

Fields:

-
Identity user.

-
Relationship type.

-
Primary manager.

-
Can manage membership.

-
Can edit profile.

-
Can receive notifications.

-
Access status.

-
Access expiry, if applicable.

Actions:

-
Link user.

-
Edit permissions.

-
Revoke link.

-
View access history.

The UI must display a warning before revoking the primary manager's access if this would leave the member without an authorized manager.

## **7.7 Tenant and branch management screens**

### **Tenant associations**

Show:

-
Tenant name.

-
Membership status.

-
Primary tenant indicator.

-
Joined date.

-
Left date.

-
External member reference.

### **Branch assignments**

Show:

-
Branch name.

-
Assignment date.

-
Unassignment date.

-
Assignment reason.

-
Assigned by.

Transfer workflow:

-
Select destination branch.

-
Show current branch.

-
Show destination tenant.

-
Validate transfer eligibility.

-
Capture transfer reason.

-
Confirm transfer.

-
Display transfer result.

If the destination is in another tenant, route the operation through the tenant-transfer process rather than treating it as a simple branch transfer.

## **7.8 Member property-level frontend configuration**

All Member forms must use a shared field configuration model.

```
export interface MemberFieldConfiguration {
  propertyName: string;
  label: string;

  controlType:
    | "text"
    | "number"
    | "select"
    | "checkbox"
    | "date"
    | "textarea"
    | "user-picker"
    | "tenant-picker"
    | "branch-picker";

  visible: boolean;
  editable: boolean;
  required: boolean;

  placeholder?: string;
  helpText?: string;

  minLength?: number;
  maxLength?: number;

  optionsSource?: string;
  displayOrder: number;

  permissionCode?: string;
  validationMessage?: string;
}
```


### **Example configuration**

```
export const memberFields: MemberFieldConfiguration[] = [
  {
    propertyName: "memberType",
    label: "Member Type",
    controlType: "select",
    visible: true,
    editable: true,
    required: true,
    optionsSource: "member-types",
    displayOrder: 1
  },
  {
    propertyName: "memberNumber",
    label: "Member Number",
    controlType: "text",
    visible: true,
    editable: false,
    required: true,
    displayOrder: 2
  },
  {
    propertyName: "memberStatus",
    label: "Member Status",
    controlType: "select",
    visible: true,
    editable: false,
    required: true,
    permissionCode: "MEMBER.STATUS.MANAGE",
    displayOrder: 3
  },
  {
    propertyName: "registrationChannel",
    label: "Registration Channel",
    controlType: "select",
    visible: true,
    editable: true,
    required: true,
    optionsSource: "registration-channels",
    displayOrder: 4
  }
];
```


### **Property configuration policy**

Not all configuration should be administrator-editable.

| Property/configuration  | Configurable?  | Who controls it?  |
| Field label  | Yes  | Authorized administrator  |
| Help text  | Yes  | Authorized administrator  |
| Placeholder  | Yes  | Authorized administrator  |
| Display order  | Yes  | Authorized administrator  |
| Field visibility  | Yes, within approved rules  | Authorized administrator  |
| Member type values  | Controlled  | Developer/system configuration  |
| Member status values  | No arbitrary additions  | Developer/system configuration  |
| Member number format  | Yes, within supported rules  | Platform/tenant administrator  |
| Member number uniqueness  | No  | Database and backend  |
| Member ID type  | No  | Developer  |
| Required field policy  | Only where business rules permit  | Developer-defined policy + admin setting  |
| Database column type  | No  | Developer  |
| Foreign-key relationship  | No  | Developer  |
| Access permissions  | Controlled  | Identity authorization  |
| Lifecycle transitions  | No arbitrary transitions  | Developer-defined state machine  |

### **Configuration scope**

The system should support:

-
Platform-wide default configuration.

-
Tenant-specific overrides.

-
Branch-specific overrides, where explicitly permitted.

Resolution order:

```
Platform Default
      │
      ▼
Tenant Override
      │
      ▼
Branch Override
      │
      ▼
Effective Configuration
```

A tenant must not override platform security restrictions. A branch must not override tenant-level restrictions. The backend must use the same effective configuration rules as the frontend.

# **8. API integration and React Query requirements**

Recommended query and mutation organization:

```
memberKeys
│
├── all
├── lists
├── list(filters)
├── details(memberId)
├── linkedUsers(memberId)
├── tenantAssociations(memberId)
├── branchHistory(memberId)
├── statusHistory(memberId)
└── registrationSources
```


### **React Query mutations**

| Mutation  | Invalidates  |
| Create member  | Member lists, member details  |
| Update member  | Member details, member lists  |
| Activate member  | Details, lists, status history  |
| Suspend member  | Details, lists, status history  |
| Link user  | Linked users, member details  |
| Revoke user link  | Linked users, member details  |
| Assign branch  | Branch history, member details  |
| Transfer branch  | Branch history, member details  |
| Transfer tenant  | Tenant associations, member details  |
| Merge member  | Source and target details, lists  |
| Create deletion request  | Deletion requests, member details  |
Requirements:

-
Use typed API request/response contracts.

-
Do not duplicate server-side business logic in React.

-
Use optimistic updates only for operations where rollback is safe.

-
Handle 401, 403, 404, 409, 422, and 500 responses.

-
Show conflict messages for duplicate or concurrent operations.

-
Never treat a successful frontend mutation as proof of authorization for future requests.

# **9. Backend implementation requirements**

Recommended Clean Architecture structure:

```
02.Member
│
├── Member.Domain
│   ├── Entities
│   │   ├── Member.cs
│   │   ├── MemberUser.cs
│   │   ├── MemberTenant.cs
│   │   ├── MemberBranchHistory.cs
│   │   ├── MemberStatusHistory.cs
│   │   ├── MemberRegistration.cs
│   │   ├── MemberSource.cs
│   │   ├── MemberRelationship.cs
│   │   ├── MemberAccessGrant.cs
│   │   ├── MemberConsent.cs
│   │   ├── MemberTag.cs
│   │   ├── MemberTagAssignment.cs
│   │   ├── MemberMergeHistory.cs
│   │   └── MemberDeletionRequest.cs
│   ├── Enums
│   ├── Events
│   ├── ValueObjects
│   ├── Exceptions
│   └── Rules
│
├── Member.Application
│   ├── Features
│   │   ├── Registration
│   │   ├── MemberManagement
│   │   ├── MemberUserManagement
│   │   ├── TenantAssociation
│   │   ├── BranchAssignment
│   │   ├── Lifecycle
│   │   ├── MemberRelationship
│   │   ├── MemberConsent
│   │   ├── MemberMerge
│   │   └── DeletionRequests
│   ├── DTOs
│   ├── Validators
│   ├── Interfaces
│   └── Policies
│
├── Member.Infrastructure
│   ├── Persistence
│   │   ├── Configurations
│   │   ├── Repositories
│   │   └── Migrations
│   ├── NumberGeneration
│   ├── EventPublishing
│   └── Integrations
│
└── Member.Presentation
    ├── Controllers
    ├── Contracts
    └── Authorization
```


### **EF Core mapping rules**

-
One IEntityTypeConfiguration<T> per entity.

-
Explicit table and schema names.

-
Explicit indexes and foreign-key delete behaviors.

-
Unique constraints at database level.

-
Transactional lifecycle operations.

-
Concurrency tokens for mutable aggregate roots.

-
No direct EF entity serialization.

-
No cross-brick database writes.

Example:

```
public sealed class MemberConfiguration
    : IEntityTypeConfiguration<Member>
{
    public void Configure(EntityTypeBuilder<Member> builder)
    {
        builder.ToTable("members", "member");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.PublicId)
            .IsRequired();

        builder.HasIndex(x => x.PublicId)
            .IsUnique();

        builder.Property(x => x.MemberNumber)
            .HasMaxLength(40)
            .IsRequired();

        builder.HasIndex(x => x.MemberNumber)
            .IsUnique();

        builder.Property(x => x.MemberType)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(x => x.MemberStatus)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(x => x.RowVersion)
            .IsConcurrencyToken();
    }
}
```


### **Important implementation boundary**

Member can hold references to Identity, Tenant, and Branch identifiers. In a modular monolith with a shared database, enforce module ownership through application boundaries and controlled foreign-key design. In a future distributed architecture, replace cross-service database foreign keys with validated integration references.

# **10. Permissions**

Suggested permission codes:

| Permission  | Purpose  |
| MEMBER.VIEW  | View members  |
| MEMBER.CREATE  | Create member  |
| MEMBER.UPDATE  | Update permitted member fields  |
| MEMBER.ACTIVATE  | Activate  |
| MEMBER.SUSPEND  | Suspend  |
| MEMBER.REACTIVATE  | Reactivate  |
| MEMBER.INACTIVATE  | Inactivate  |
| MEMBER.CLOSE  | Close membership  |
| MEMBER.HISTORY.VIEW  | View history  |
| MEMBER.USER.VIEW  | View linked users  |
| MEMBER.USER.LINK  | Link Identity user  |
| MEMBER.USER.REVOKE  | Revoke user link  |
| MEMBER.ACCESS.GRANT  | Grant delegated access  |
| MEMBER.ACCESS.REVOKE  | Revoke delegated access  |
| MEMBER.TENANT.VIEW  | View tenant associations  |
| MEMBER.TENANT.TRANSFER  | Transfer tenant membership  |
| MEMBER.BRANCH.ASSIGN  | Assign branch  |
| MEMBER.BRANCH.TRANSFER  | Transfer branch  |
| MEMBER.MERGE  | Merge duplicate records  |
| MEMBER.DELETE.REQUEST  | Request deletion  |
| MEMBER.DELETE.REVIEW  | Review deletion request  |
| MEMBER.CONSENT.VIEW  | View consent history  |
| MEMBER.CONSENT.MANAGE  | Manage supported consent operations  |
| MEMBER.TAG.MANAGE  | Manage tags  |
| MEMBER.SOURCE.MANAGE  | Manage registration sources  |
| MEMBER.CONFIG.MANAGE  | Manage approved configuration  |
Permissions must be combined with tenant, branch, and resource-level scope.

For example, MEMBER.VIEW does not authorize a branch administrator to view all members belonging to every tenant.

# **11. Non-functional requirements**

| ID  | Requirement  | Priority  |
| MEM-NFR-001  | Member numbers must be unique under concurrent registration  | P0  |
| MEM-NFR-002  | Tenant isolation must be enforced server-side  | P0  |
| MEM-NFR-003  | Member lifecycle changes must be auditable  | P0  |
| MEM-NFR-004  | Sensitive operations must require authorization  | P0  |
| MEM-NFR-005  | Member records must support optimistic concurrency  | P0  |
| MEM-NFR-006  | Member search must support server-side pagination  | P0  |
| MEM-NFR-007  | APIs must return consistent validation/error contracts  | P0  |
| MEM-NFR-008  | Events must be reliably published  | P0  |
| MEM-NFR-009  | Member history must be retained according to retention policy  | P0  |
| MEM-NFR-010  | Duplicate detection must avoid automatic false-positive merges  | P0  |
| MEM-NFR-011  | Administrative exports must be permission-controlled  | P1  |
| MEM-NFR-012  | Member configuration must support controlled tenant overrides  | P1  |
| MEM-NFR-013  | Member APIs must be observable and traceable  | P1  |
| MEM-NFR-014  | The module must support responsive frontend layouts  | P1  |

# **12. Acceptance criteria**

## **Registration**

-
A member can be created through self-registration.

-
A member can be created by a parent or guardian.

-
A member can be created by authorized bureau staff.

-
A unique member number is generated.

-
Registration source is recorded.

-
Initial status is assigned.

-
Member-user link is created correctly.

-
Tenant and branch association is validated.

-
Duplicate member warnings are handled securely.

-
Concurrent registration cannot produce duplicate numbers.

## **Member management**

-
Member details can be retrieved by authorized users.

-
Member number cannot be modified.

-
System-managed properties cannot be changed through the API.

-
Member status follows the approved lifecycle.

-
All lifecycle transitions are recorded.

-
Member history is available to authorized users.

## **Family management**

-
One Identity user can manage multiple Member records.

-
One Member can have multiple linked Identity users.

-
Relationship type is stored.

-
Delegated access can be granted.

-
Delegated access can be revoked.

-
Revoked access is immediately ineffective.

-
Family relationship alone does not grant access.

## **Tenant and branch**

-
Member can be associated with an authorized tenant.

-
Member can be assigned to a valid branch.

-
Branch transfers retain history.

-
Tenant transfers retain history.

-
Cross-tenant access is denied without explicit authorization.

## **Closure and merging**

-
Member closure can be requested.

-
Closure can be approved or rejected.

-
Deletion requests are coordinated with Privacy/Safety.

-
Duplicate members can be merged by authorized administrators.

-
Merge history is preserved.

-
The source record is not physically deleted.

## **Frontend**

-
Registration screens are implemented.

-
Member dashboard is implemented.

-
Member list and filters are implemented.

-
Member details and history are implemented.

-
Linked-user management is implemented.

-
Tenant/branch management is implemented.

-
Property-level configurations are respected.

-
All loading, error, empty, and permission states are implemented.

-
Responsive layouts are supported.

# **13. Test scenarios**

| Test ID  | Scenario  | Expected result  |
| MEM-T001  | Self-registration  | Member created  |
| MEM-T002  | Parent creates member  | Member and parent link created  |
| MEM-T003  | Staff creates member  | Tenant/branch context validated  |
| MEM-T004  | Generate member number concurrently  | All numbers unique  |
| MEM-T005  | Duplicate member number  | Request rejected  |
| MEM-T006  | Unauthorized member creation  | 403 Forbidden  |
| MEM-T007  | Link one user to multiple members  | All valid links created  |
| MEM-T008  | Link multiple users to one member  | Links created  |
| MEM-T009  | Revoke linked user  | Access revoked  |
| MEM-T010  | Parent attempts unauthorized profile edit  | Access denied  |
| MEM-T011  | Assign invalid branch  | Request rejected  |
| MEM-T012  | Transfer branch  | Previous and new assignments recorded  |
| MEM-T013  | Transfer tenant  | Transfer workflow enforced  |
| MEM-T014  | Suspend member  | Status and history updated  |
| MEM-T015  | Invalid status transition  | Request rejected  |
| MEM-T016  | Concurrent member update  | Conflict handled  |
| MEM-T017  | Merge duplicate members  | Source resolves to target  |
| MEM-T018  | Member requests deletion  | Request recorded  |
| MEM-T019  | Branch administrator views another tenant  | Access denied  |
| MEM-T020  | Modify system-managed property  | Update rejected  |
| MEM-T021  | Revoke access grant  | Subsequent operation denied  |
| MEM-T022  | Publish MemberCreated event  | Event delivered reliably  |
| MEM-T023  | Apply tenant field configuration  | Correct effective configuration returned  |
| MEM-T024  | Withdraw marketing consent  | Original consent evidence retained  |

# **14. Jira breakdown - Brick 02**

**Epic:** MEMBER - Member Management

| Story  | Description  | Priority  |
| MEM-01  | Implement Member entity and persistence  | P0  |
| MEM-02  | Implement member number generation  | P0  |
| MEM-03  | Implement MemberRegistration and sources  | P0  |
| MEM-04  | Implement self-registration  | P0  |
| MEM-05  | Implement family-managed registration  | P0  |
| MEM-06  | Implement bureau-assisted registration  | P0  |
| MEM-07  | Implement MemberUser relationships  | P0  |
| MEM-08  | Implement delegated access grants  | P0  |
| MEM-09  | Implement MemberTenant association  | P0  |
| MEM-10  | Implement branch assignment history  | P0  |
| MEM-11  | Implement member lifecycle  | P0  |
| MEM-12  | Implement status history  | P0  |
| MEM-13  | Implement MemberRelationship  | P1  |
| MEM-14  | Implement MemberConsent  | P0  |
| MEM-15  | Implement member tags  | P1  |
| MEM-16  | Implement duplicate detection  | P1  |
| MEM-17  | Implement member merge  | P1  |
| MEM-18  | Implement closure/deletion request workflow  | P0  |
| MEM-19  | Implement Member APIs  | P0  |
| MEM-20  | Implement member dashboard  | P1  |
| MEM-21  | Implement member list and detail pages  | P1  |
| MEM-22  | Implement linked-user management frontend  | P1  |
| MEM-23  | Implement tenant/branch management frontend  | P1  |
| MEM-24  | Implement property-level configuration  | P1  |
| MEM-25  | Implement Member events and outbox  | P0  |
| MEM-26  | Implement Member integration and security tests  | P0  |

# **15. Definition of Done**

The Member brick is complete when:

-
All approved entities and relationships are implemented.

-
Database constraints, indexes, and migrations are complete.

-
Member number generation is concurrency-safe.

-
Registration workflows are operational.

-
Member-user linking and delegated access work.

-
Tenant and branch association rules are enforced.

-
Lifecycle transitions and history work.

-
Consent, closure, and merge workflows are implemented.

-
APIs are documented.

-
Frontend screens are implemented.

-
Property-level configurations work consistently.

-
Events are published reliably.

-
Unit, integration, authorization, and UI tests pass.

-
Integration with Identity and Profile is tested.

-
No unauthorized cross-tenant access is possible.

# **16. Decisions to finalize before database implementation**

These decisions have significant effects on Member relationships, uniqueness constraints, and tenant isolation.

**Member architecture decisions**

Recommended defaults are preselected. These answers will determine the final relationship constraints.

-
**Can one member belong to multiple marriage bureaus/tenants simultaneously?**

Yes, multiple active tenants

No, only one active tenant

One primary tenant, with additional historical/secondary associations

-
**Who can create a Member record?**

Self only

Self + Parent/Guardian + Bureau staff

Self + Bureau staff

-
**Can one Identity user manage multiple Member records?**

Yes

No

-
**Can multiple Identity users manage one Member record?**

Yes, with delegated permissions

No, one manager only

-
**Can a member transfer from one bureau to another?**

Yes, with approval and transfer history

No

Only after closing the existing membership

-
**How should member numbers be generated?**

One global sequence

Tenant-specific sequence

Branch-specific sequence

Configurable: global, tenant, or branch

-
**Can a member have multiple active branches within one tenant?**

No, one active primary branch

Yes, multiple active branches

-
**Who should be allowed to create a member without an Identity login?**

No one; Identity account required first

Authorized bureau staff can create an unclaimed member

Both, based on registration channel

Submit Member decisions

## **17. Brick 02 completion boundary**

Member specification drafted

The next brick, 03.Profile, will own the matrimonial biodata and its detailed sections:

-
Personal information.

-
Family details.

-
Education.

-
Career and income.

-
Lifestyle.

-
Religion and community.

-
Location.

-
Horoscope.

-
Photos and documents.

-
Profile completeness and publishing.

The Member brick should only reference the Profile record; it must not duplicate those fields.

**Recommended implementation order:** Freeze Identity decisions first, then finalize Member relationships and constraints, and only then begin Profile database design. This avoids redesigning the member ownership and access model later.
