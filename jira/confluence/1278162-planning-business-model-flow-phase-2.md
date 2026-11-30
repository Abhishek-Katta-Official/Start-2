# Planning Business Model flow PHASE: 2

> Confluence page 1278162, version 1, pulled 2026-11-30T18:15:53.769Z

https://chatgpt.com/s/t_6ac27f46f87c81919019443963503dd2

Phase 2 - Domain & Database Design

This phase converts the Phase 1 business model into a **domain model + logical database model**.

The design will deliberately remain **brick-wise** so each brick can be understood, implemented, tested, and later combined into the **Major Model**.

The source Jira/SDLC specification also places Domain & Entity Design before Database Design and requires entities, relationships, constraints, indexes, audit, soft delete, tenant isolation, migrations, and reference data.

# 2.1 Recommended Domain Architecture

We will divide the application into these bounded domains:

```
┌──────────────────────────────────────────────────────────────┐
│                 PREMIUM MARRIAGE PLATFORM                   │
└──────────────────────────────────────────────────────────────┘

 ┌─────────────── Identity & Access ───────────────┐
 │ Identity │ Users │ Roles │ Permissions │ Session │
 └──────────────────────────────────────────────────┘
                         │
                         ▼
 ┌──────────────────── Member Domain ─────────────────────┐
 │ Member │ Profile │ Family │ Education │ Career │ Life  │
 │ Style │ Horoscope │ Photos │ Documents                 │
 └────────────────────────────────────────────────────────┘
                         │
                         ▼
 ┌──────────── Preferences / Search / Matching ───────────┐
 │ Preferences │ Search │ Matching │ Recommendations       │
 └─────────────────────────────────────────────────────────┘
                         │
             ┌───────────┴───────────┐
             ▼                       ▼
 ┌─────────────────────┐   ┌────────────────────────────┐
 │ Engagement Domain   │   │ Assisted Matchmaking       │
 │ Interest            │   │ Matchmaker                 │
 │ Shortlist           │   │ CRM                        │
 │ Chat                │   │ Follow-ups / Leads         │
 └─────────────────────┘   └────────────────────────────┘
             │                       │
             └───────────┬───────────┘
                         ▼
 ┌──────────── Commercial Domain ────────────────┐
 │ Subscription │ Plan │ Add-on │ Order │ Payment │
 │ Invoice │ Coupon │ Refund │ Revenue            │
 └─────────────────────────────────────────────────┘
                         │
                         ▼
 ┌──────────── Trust & Safety Domain ─────────────┐
 │ Verification │ Privacy │ Consent │ Block       │
 │ Report │ Moderation │ Audit                    │
 └─────────────────────────────────────────────────┘

 ┌──────────── Platform Administration ───────────┐
 │ Tenant │ Branch │ Admin │ Configuration        │
 │ Notification │ Reporting │ Analytics            │
 └─────────────────────────────────────────────────┘
```


# 2.2 Database Technology Decision

## Recommended: PostgreSQL

For this particular application, I recommend:

**PostgreSQL + EF Core**

rather than SQL Server.

### Why PostgreSQL?

| Requirement  | PostgreSQL  |
| Relational data             | Excellent                    |
| EF Core                     | Excellent                    |
| JSON profile extensions     | Excellent - JSONB            |
| Full-text search            | Built-in                     |
| Geographic search           | PostGIS                      |
| Cloud deployment            | Excellent                    |
| Multi-tenant architecture   | Excellent                    |
| Cost                        | No database licensing cost   |
| Horizontal scaling          | Strong                       |
| Complex matching queries    | Strong                       |
| Reporting                   | Strong                       |
| Open-source ecosystem       | Excellent                    |
However, the domain model below is deliberately **database-neutral**. Therefore, if the project later chooses SQL Server, the conceptual model remains valid.

# 2.3 The "Brick" Principle

Every brick will have:

```
Business Purpose
       ↓
Aggregate Root
       ↓
Entities
       ↓
Tables
       ↓
Relationships
       ↓
Business Rules
       ↓
State Machine
       ↓
Commands
       ↓
Queries
       ↓
Events
       ↓
Edge Cases
```

This gives us a consistent development pattern.

# 2.4 Brick 01 - Identity

## Purpose

Identity answers:

Who is this person and how are they allowed to access the platform?

### Core entities

```
User
UserCredential
UserContact
UserSession
RefreshToken
UserRole
Role
Permission
RolePermission
UserPermission
LoginAttempt
MfaConfiguration
VerificationCode
```


### Main tables

```
identity.users
identity.user_credentials
identity.user_contacts
identity.user_sessions
identity.refresh_tokens
identity.roles
identity.permissions
identity.user_roles
identity.role_permissions
identity.user_permissions
identity.login_attempts
identity.mfa_configurations
identity.verification_codes
```


### User

```
User
----------------------------
Id
PublicId
Username
Status
IsActive
CreatedAt
UpdatedAt
LastLoginAt
```


### Important rule

Do **not** make User equal to Member.

A person may have:

```
User
  │
  ├── Member
  │
  ├── Matchmaker
  │
  ├── BranchAdmin
  │
  └── SystemAdmin
```

This is extremely important for the bureau model.

# 2.5 Brick 02 - Member

The Member is the central business aggregate.

```
User
  │
  └── Member
       ├── Profile
       ├── Preferences
       ├── Family
       ├── Education
       ├── Career
       ├── Lifestyle
       ├── Horoscope
       ├── Photos
       └── Documents
```


### Main table

```
members.members
```


### Important fields

```
MemberId
UserId
MemberCode
Gender
DateOfBirth
MaritalStatus
ProfileStatus
MembershipStatus
TenantId
BranchId
CreatedAt
UpdatedAt
```


### Important distinction

We should maintain:

```
User Status
Member Status
Profile Status
Membership Status
Verification Status
```

as separate concepts.

Do not create one giant Status field.

# 2.6 Brick 03 - Profile

Profile is intentionally decomposed.

### Core

```
member_profiles
```


### Personal information

```
member_personal_details
```


### Physical attributes

```
member_physical_details
```


### Family

```
member_families
member_family_members
```


### Education

```
member_educations
member_certifications
```


### Career

```
member_employments
member_professional_details
```


### Lifestyle

```
member_lifestyle_details
```


### Horoscope

```
member_horoscopes
```


### Assets

```
member_photos
member_documents
```


# 2.7 Profile Aggregate

Conceptually:

```
Member
 │
 └── Profile
      │
      ├── PersonalDetails
      ├── PhysicalDetails
      ├── Family
      │    └── FamilyMembers
      ├── Education[]
      ├── Employment[]
      ├── Lifestyle
      ├── Horoscope
      ├── Photos[]
      └── Documents[]
```

This allows the profile to evolve without creating one enormous table containing hundreds of nullable columns.

# 2.8 Brick 04 - Preferences

Preferences represent:

What type of partner is the member looking for?

### Main tables

```
preferences.member_preferences
preferences.age_preferences
preferences.location_preferences
preferences.education_preferences
preferences.career_preferences
preferences.income_preferences
preferences.lifestyle_preferences
preferences.family_preferences
preferences.religious_preferences
preferences.horoscope_preferences
```


### Example

```
Member A

Age:
25–31

Location:
Hyderabad
Karimnagar
Bengaluru

Education:
B.Tech
MBA

Income:
₹8L+

Marital Status:
Never Married

Lifestyle:
Non-smoker
```

These preferences should **not** be stored as one giant JSON document.

Structured data should remain relational.

JSONB can be used for controlled extension attributes.

# 2.9 Brick 05 - Search

Search is different from Matching.

### Search

User explicitly asks:

Find profiles satisfying these filters.

### Matching

System asks:

Which profiles are most compatible?

Therefore:

```
Search ≠ Matching
```


### Search-related tables

```
search.saved_searches
search.search_history
search.member_search_preferences
```

Potential future infrastructure:

```
PostgreSQL
      │
      ▼
Search Projection
      │
      ▼
OpenSearch
```

We should **not introduce OpenSearch on day one unless scale requires it**.

# 2.10 Brick 06 - Matching Engine

This is one of the most important domains.

### Main entities

```
MatchRule
MatchRuleSet
MatchCandidate
MatchScore
MatchRecommendation
MatchExplanation
MatchOverride
MatchEvaluation
```


### Tables

```
matching.match_rule_sets
matching.match_rules
matching.match_candidates
matching.match_scores
matching.match_recommendations
matching.match_explanations
matching.match_overrides
matching.match_evaluations
```


## Matching model

```
Candidate
    │
    ▼
Eligibility Filter
    │
    ▼
Hard Rules
    │
    ├── Age
    ├── Gender
    ├── Marital Status
    ├── Location
    └── Membership/Visibility
    │
    ▼
Compatibility Scoring
    │
    ├── Education
    ├── Career
    ├── Income
    ├── Lifestyle
    ├── Family
    ├── Preferences
    └── Horoscope
    │
    ▼
Weighted Score
    │
    ▼
Recommendation
```


### Example score

```
Age                 15%
Location            15%
Education           10%
Career              15%
Income              10%
Lifestyle           10%
Family              10%
Preferences         10%
Horoscope            5%
-------------------------
Total              100%
```

The weights must be configurable.

They should **never be hard-coded into controllers**.

# 2.11 Matching State

```
Candidate
   ↓
Evaluated
   ↓
Eligible
   ↓
Scored
   ↓
Recommended
   ↓
Viewed
   ↓
Shortlisted
   ↓
Interest Sent
   ↓
Connected
```

A match recommendation can also become:

```
Rejected
Expired
Blocked
Hidden
Withdrawn
```


# 2.12 Brick 07 - Interest

An Interest represents:

"I am interested in this member."

### Table

```
engagement.interests
```


### Fields

```
Id
SenderMemberId
ReceiverMemberId
Status
Message
CreatedAt
RespondedAt
ExpiresAt
```


### State machine

```
SENT
 │
 ├── ACCEPTED
 │      │
 │      ▼
 │    CONNECTED
 │
 ├── REJECTED
 │
 ├── WITHDRAWN
 │
 └── EXPIRED
```


### Rules

A member cannot:

-
send interest to self

-
send duplicate active interest

-
send interest to blocked member

-
send interest where privacy rules prohibit it

# 2.13 Brick 08 - Shortlist

Shortlisting is private.

```
Member A
   │
   └── Shortlist
          │
          ├── Member B
          ├── Member C
          └── Member D
```


### Table

```
engagement.shortlists
```

Important:

Shortlisting should not automatically notify the other member unless the business explicitly enables that feature.

# 2.14 Brick 09 - Communication / Chat

### Core entities

```
Conversation
ConversationParticipant
Message
MessageAttachment
MessageReadReceipt
TypingStatus
UserPresence
```


### Tables

```
communication.conversations
communication.conversation_participants
communication.messages
communication.message_attachments
communication.message_reads
communication.user_presence
```


### Conversation lifecycle

```
Created
   ↓
Active
   ↓
Paused
   ↓
Blocked
   ↓
Closed
```


### Chat gating

Chat may require:

```
Interest Accepted
       +
Subscription Permission
       +
Privacy Permission
       +
No Block
       +
No Moderation Restriction
```

This is important for Premium/Elite/Luxury plans.

# 2.15 Brick 10 - Tenant

The platform supports:

```
Platform
   │
   ├── Direct B2C
   │
   ├── Bureau A
   │     ├── Branch 1
   │     └── Branch 2
   │
   ├── Bureau B
   │     ├── Branch 1
   │     └── Branch 2
   │
   └── Franchise C
```


### Tables

```
tenant.tenants
tenant.tenant_settings
tenant.tenant_domains
tenant.tenant_users
```


### Tenant types

```
PLATFORM
BUREAU
FRANCHISE
PARTNER
```


# 2.16 Brick 11 - Branch

A tenant can have multiple branches.

```
Tenant
 │
 ├── Branch Hyderabad
 ├── Branch Karimnagar
 ├── Branch Warangal
 └── Branch Bengaluru
```


### Table

```
tenant.branches
```


### Branch relationships

```
Tenant
  │
  └── Branch
       │
       ├── Matchmakers
       ├── Staff
       ├── Members
       └── Leads
```


# 2.17 Brick 12 - Matchmaker

This is where the platform becomes a true **Marriage Bureau Platform**, rather than just another matrimony website.

### Entities

```
Matchmaker
MatchmakerAssignment
MatchmakerMember
MatchmakerRecommendation
MatchmakerNote
MatchmakerTask
MatchmakerFollowUp
```


### Tables

```
crm.matchmakers
crm.matchmaker_assignments
crm.matchmaker_notes
crm.matchmaker_tasks
crm.matchmaker_followups
crm.matchmaker_recommendations
```


### Assignment

```
Member
   │
   ▼
Assignment
   │
   ▼
Matchmaker
   │
   ├── Profile Review
   ├── Candidate Selection
   ├── Recommendation
   ├── Family Coordination
   ├── Follow-up
   └── Meeting Coordination
```


# 2.18 Brick 13 - CRM

### CRM entities

```
Lead
LeadSource
LeadStatus
LeadAssignment
CRMActivity
CRMNote
CRMTask
CRMFollowUp
CRMInteraction
```


### Tables

```
crm.leads
crm.lead_sources
crm.lead_assignments
crm.activities
crm.notes
crm.tasks
crm.followups
crm.interactions
```


### Lead lifecycle

```
New
 ↓
Contacted
 ↓
Qualified
 ↓
Profile Created
 ↓
Subscription Offered
 ↓
Subscribed
 ↓
Active
 ↓
Converted
```

or:

```
New → Contacted → Lost
```


# 2.19 Brick 14 - Subscription

Subscription controls commercial access.

### Entities

```
Plan
PlanFeature
Subscription
SubscriptionFeature
SubscriptionAddon
Coupon
Discount
```


### Tables

```
commerce.plans
commerce.plan_features
commerce.subscriptions
commerce.subscription_features
commerce.addons
commerce.subscription_addons
commerce.coupons
commerce.discounts
```


## Example plan model

```
FREE
BASIC
PREMIUM
ELITE
LUXURY
ULTRA_LUXURY
```

But the database must **not** contain business logic such as:

```
if plan == "Premium"
```

Instead:

```
Plan
  ↓
PlanFeature
  ↓
Feature
```

Example:

```
Feature:
CHAT_ENABLED

Feature:
CONTACT_UNLOCK

Feature:
ADVANCED_SEARCH

Feature:
MATCHMAKER_ASSISTANCE

Feature:
CONCIERGE_SERVICE
```

This makes plans configurable.

# 2.20 Brick 15 - Payment

Payment must be separated from Subscription.

```
Subscription
     │
     ▼
Order
     │
     ▼
Payment
     │
     ├── Success
     ├── Failed
     ├── Pending
     └── Refunded
```


### Tables

```
payment.orders
payment.order_items
payment.transactions
payment.payment_attempts
payment.payment_webhooks
payment.refunds
payment.invoices
payment.reconciliation_records
```

Payment webhook handling must be **idempotent**, which is explicitly required in the existing technical specification.

# 2.21 Brick 16 - Verification

Verification is multi-level.

```
Profile Verification
Email Verification
Phone Verification
Identity Verification
Photo Verification
Document Verification
Professional Verification
```


### Tables

```
verification.verifications
verification.verification_requests
verification.verification_documents
verification.verification_reviews
verification.verification_history
```


### Verification state

```
NOT_STARTED
    ↓
PENDING
    ↓
UNDER_REVIEW
    ├── APPROVED
    ├── REJECTED
    └── NEEDS_INFORMATION
```


# 2.22 Brick 17 - Privacy & Safety

This domain is critical because marriage profiles contain sensitive personal/family information.

### Entities

```
PrivacySetting
Consent
Block
Report
ModerationCase
ContactUnlock
VisibilityRule
```


### Tables

```
privacy.member_privacy_settings
privacy.consents
privacy.blocks
privacy.reports
privacy.moderation_cases
privacy.contact_unlocks
privacy.visibility_rules
```


## Privacy model

Example:

```
Profile
                    │
       ┌────────────┼─────────────┐
       ▼            ▼             ▼
    Public       Members       Premium
       │            │             │
    Basic        Photos         Contact
    Info         Visible         Info
```

Visibility should be determined by:

```
Viewer
+
Owner
+
Relationship
+
Subscription
+
Privacy Setting
+
Verification
+
Block Status
+
Tenant Policy
```


# 2.23 Brick 18 - Notification

### Channels

```
Email
SMS
Push
In-App
WhatsApp
```


### Tables

```
notification.templates
notification.notifications
notification.notification_preferences
notification.delivery_attempts
notification.notification_events
```


### Event example

```
InterestAccepted
      ↓
Notification Service
      ├── In-App
      ├── Push
      ├── Email
      └── SMS
```

The member's notification preferences decide which channels are enabled.

# 2.24 Brick 19 - Administration

### Admin entities

```
AdminUser
Role
Permission
Configuration
FeatureFlag
LookupValue
AuditLog
```

The platform should use:

```
RBAC + Policy-Based Authorization
```

rather than simply:

```
if user.Role == "Admin"
```

The source specification also requires role/permission management and policy/resource-based authorization.

# 2.25 Brick 20 - Reporting & Analytics

Reporting should not directly overload transactional tables.

### Operational reports

```
MemberReport
SubscriptionReport
RevenueReport
MatchReport
InterestReport
VerificationReport
CRMReport
```


### Analytics model

Later:

```
Transactional DB
       ↓
Events
       ↓
Analytics Pipeline
       ↓
Reporting Database / Warehouse
       ↓
Dashboards
```


# 2.26 Major Domain Relationship

Now we can combine the bricks.

```
┌─────────────┐
                         │    User     │
                         └──────┬──────┘
                                │
                                ▼
                         ┌─────────────┐
                         │   Member    │
                         └──────┬──────┘
                                │
              ┌─────────────────┼─────────────────┐
              ▼                 ▼                 ▼
        ┌──────────┐      ┌────────────┐    ┌─────────────┐
        │ Profile  │      │Preferences │    │ Verification│
        └────┬─────┘      └─────┬──────┘    └─────────────┘
             │                  │
             └────────┬─────────┘
                      ▼
                ┌───────────┐
                │  Search   │
                └─────┬─────┘
                      ▼
                ┌───────────┐
                │  Matching │
                └─────┬─────┘
                      │
             ┌────────┴────────┐
             ▼                 ▼
       ┌──────────┐      ┌───────────┐
       │ Shortlist│      │  Interest │
       └──────────┘      └─────┬─────┘
                               ▼
                         ┌───────────┐
                         │   Chat    │
                         └───────────┘

Tenant
  │
  └── Branch
       │
       └── Matchmaker
             │
             └── CRM
```


# 2.27 Major Commercial Relationship

```
┌─────────────┐
                 │    Member   │
                 └──────┬──────┘
                        │
                        ▼
                 ┌──────────────┐
                 │ Subscription │
                 └──────┬───────┘
                        │
                        ▼
                     Plan
                        │
                ┌───────┴────────┐
                ▼                ▼
          Plan Features       Add-ons
                │                │
                └───────┬────────┘
                        ▼
                      Order
                        │
                        ▼
                     Payment
                        │
             ┌──────────┼──────────┐
             ▼          ▼          ▼
          Invoice     Refund    Transaction
```


# 2.28 Core Database Schema Organization

I recommend database schemas rather than putting all tables into public.

```
identity
member
profile
preference
search
matching
engagement
communication
tenant
crm
commerce
payment
verification
privacy
notification
admin
audit
analytics
configuration
```

This gives clear ownership.

# 2.29 Cross-Domain Entity Diagram

```
┌────────────┐
│   Tenant   │
└─────┬──────┘
      │
      ▼
┌────────────┐       ┌──────────────┐
│   Branch   │───────│ Matchmaker   │
└─────┬──────┘       └──────┬───────┘
      │                     │
      │                     ▼
      │               ┌──────────┐
      └──────────────►│   CRM    │
                      └──────────┘

┌────────────┐
│    User    │
└─────┬──────┘
      │
      ▼
┌────────────┐
│   Member   │
└─────┬──────┘
      │
      ├──────────────► Profile
      │
      ├──────────────► Preferences
      │
      ├──────────────► Verification
      │
      ├──────────────► Privacy
      │
      ├──────────────► Subscription
      │
      └──────────────► Engagement
                           │
              ┌────────────┼────────────┐
              ▼            ▼            ▼
          Interest      Shortlist      Chat
              │
              ▼
          Matching
              │
              ▼
        Recommendations
```


# 2.30 Tenant Isolation Strategy

This must be decided at database level, not only in application code.

Every tenant-owned record should carry:

```
TenantId
```

For example:

```
Member
 ├── Id
 ├── TenantId
 └── ...
```

For global platform records:

```
TenantId = NULL
```

where appropriate.

### Logical isolation

```
Request
   ↓
Authenticated User
   ↓
Tenant Resolution
   ↓
Tenant Context
   ↓
EF Core Global Query Filter
   ↓
Database
```


### Critical rule

Never trust:

```
GET /members?tenantId=123
```

from the client.

The server must derive tenant context from authenticated identity/domain context.

# 2.31 Multi-Tenant Member Ownership

This requires an important business decision.

Recommended model:

```
Member
   │
   └── MemberTenant
```

instead of assuming:

```
Member → exactly one Tenant
```

Why?

Because one person may eventually interact with:

```
Platform
+
Bureau A
+
Bureau B
```

without creating three independent identities.

Therefore:

```
User
  │
  ▼
Member
  │
  ├── MemberTenant → Platform
  ├── MemberTenant → Bureau A
  └── MemberTenant → Bureau B
```

Each relationship can have:

```
MembershipStatus
Source
JoinedAt
BranchId
AssignedMatchmakerId
Visibility
```

This gives the platform much greater long-term flexibility.

# 2.32 Audit Model

Every important business action should be auditable.

### Table

```
audit.audit_logs
```

Example:

```
ActorUserId
TenantId
Action
EntityType
EntityId
OldValue
NewValue
IPAddress
UserAgent
Timestamp
CorrelationId
```

Example:

```
Matchmaker changed
Member Profile Visibility

Old:
PRIVATE

New:
MEMBERS_ONLY
```

This is especially important for admin and matchmaker operations.

# 2.33 Soft Delete

Do not physically delete most business records immediately.

Use:

```
IsDeleted
DeletedAt
DeletedBy
```

or preferably a status/deactivation strategy depending on domain.

Examples:

```
Member
Photo
Interest
CRM Note
Subscription
```

However, privacy/legal deletion requirements may require a separate **data-erasure/anonymization workflow**.

Therefore:

```
Soft Delete ≠ Legal Data Erasure
```


# 2.34 Common Base Fields

Most entities should inherit logically from:

```
EntityBase
```

with:

```
Id
CreatedAt
CreatedBy
UpdatedAt
UpdatedBy
```

Tenant entities additionally:

```
TenantId
```

Auditable entities:

```
Version
```

Soft-deletable entities:

```
IsDeleted
DeletedAt
DeletedBy
```

We should avoid blindly putting every field on every table.

# 2.35 Primary Key Strategy

Recommended:

```
Internal PK:
UUID / GUID
```

and separate public identifier:

```
PublicId
```

Example:

```
Id:
8c0d... internal

MemberCode:
MBR-HYD-000123
```

The user-facing identifier should not expose sequential database IDs.

# 2.36 Important Database Constraints

Examples:

### Member

```
UNIQUE(UserId)
```


### Interest

Prevent duplicate active interests:

```
(SenderMemberId, ReceiverMemberId, Active)
```


### Shortlist

```
UNIQUE(MemberId, ShortlistedMemberId)
```


### Conversation participant

```
UNIQUE(ConversationId, MemberId)
```


### Subscription

Appropriate uniqueness rules based on allowed simultaneous subscriptions.

### Tenant

```
UNIQUE(TenantCode)
```


### Branch

```
UNIQUE(TenantId, BranchCode)
```


# 2.37 Index Strategy

Important indexes include:

```
members.members
    TenantId
    UserId
    Gender
    DateOfBirth
    Status

member_profiles
    MemberId

preferences.member_preferences
    MemberId

engagement.interests
    SenderMemberId
    ReceiverMemberId
    Status

engagement.shortlists
    MemberId
    ShortlistedMemberId

matching.match_recommendations
    MemberId
    Score
    Status

crm.matchmaker_assignments
    MatchmakerId
    MemberId
    Status

commerce.subscriptions
    MemberId
    Status
    EndDate

payment.transactions
    OrderId
    GatewayTransactionId
    Status
```

Search indexes will be designed after actual query patterns are finalized.

# 2.38 Important State Machines

The platform will contain multiple independent state machines.

## Member

```
REGISTERED
   ↓
PROFILE_INCOMPLETE
   ↓
PROFILE_COMPLETE
   ↓
VERIFICATION_PENDING
   ↓
VERIFIED
   ↓
ACTIVE
   ↓
SUSPENDED / DEACTIVATED
```


## Interest

```
SENT
 ├── ACCEPTED
 ├── REJECTED
 ├── WITHDRAWN
 └── EXPIRED
```


## Subscription

```
PENDING
   ↓
ACTIVE
   ↓
EXPIRING
   ↓
EXPIRED

ACTIVE
   ↓
CANCELLED
```


## Payment

```
CREATED
   ↓
INITIATED
   ↓
PENDING
   ├── SUCCESS
   ├── FAILED
   └── CANCELLED
```


## Verification

```
NOT_STARTED
   ↓
PENDING
   ↓
UNDER_REVIEW
 ┌─┴──────────────┐
 ▼                ▼
APPROVED       REJECTED
                   │
                   ▼
             RESUBMISSION
```


# 2.39 Domain Events

We should use domain events internally even if the first implementation is a modular monolith.

Examples:

```
UserRegistered
UserVerified
MemberProfileCompleted
MemberProfileVerified

InterestSent
InterestAccepted
InterestRejected

ShortlistCreated

ConversationCreated
MessageSent

SubscriptionCreated
SubscriptionActivated
SubscriptionExpired

PaymentInitiated
PaymentSucceeded
PaymentFailed
PaymentRefunded

VerificationSubmitted
VerificationApproved
VerificationRejected

MatchRecommendationCreated
MatchmakerAssigned

MemberBlocked
MemberReported
```

This prepares the system for future event-driven architecture without prematurely creating microservices.

# 2.40 Example Event Flow

```
PaymentSucceeded
       │
       ▼
Subscription Module
       │
       ├── Activate Subscription
       │
       ├── Enable Features
       │
       ├── Create Invoice
       │
       ├── Notify Member
       │
       └── Update CRM
```

The payment gateway should **not directly manipulate subscription tables**.

Instead:

```
Payment
  ↓
Domain/Application Event
  ↓
Subscription Handler
```


# 2.41 Master Aggregate Boundaries

The important aggregate roots are:

```
User
Member
Profile
MemberPreferences
Conversation
Interest
Subscription
Order
Payment
Tenant
Branch
MatchmakerAssignment
Lead
VerificationCase
PrivacySettings
```

We should avoid creating one giant:

```
MemberAggregate
```

containing the entire platform.

That would eventually create concurrency and performance problems.

# 2.42 Recommended Logical Database

The first version of the database can be represented as:

```
┌──────────────┐
                         │    Tenant    │
                         └──────┬───────┘
                                │
                         ┌──────▼───────┐
                         │    Branch    │
                         └──────────────┘


┌────────────┐
│   Identity │
└─────┬──────┘
      │
      ▼
┌────────────┐
│   Member   │
└─────┬──────┘
      │
 ┌────┼─────────┬──────────┬─────────────┐
 ▼    ▼         ▼          ▼             ▼
Profile Prefs Verification Privacy      Photos
 │
 ├── Family
 ├── Education
 ├── Career
 ├── Lifestyle
 └── Horoscope

Member
  │
  ├────────► Search
  │
  ├────────► Matching
  │             │
  │             ▼
  │       Recommendations
  │
  ├────────► Interest
  │
  ├────────► Shortlist
  │
  └────────► Communication

Member
  │
  └────────► Subscription
                 │
                 ▼
                Plan
                 │
                 ▼
                Order
                 │
                 ▼
              Payment
                 │
          ┌──────┼───────┐
          ▼      ▼       ▼
       Invoice Refund Transaction

Tenant
  │
  └── Matchmaker
          │
          ▼
         CRM

All major domains
        │
        ▼
      Audit
```


# 2.43 Brick-to-Database Mapping

| Brick  | Primary Schema  | Major Tables  |
| Identity       | identity        | users, roles, permissions, sessions   |
| Member         | member          | members                               |
| Profile        | profile         | profiles, family, education, career   |
| Preferences    | preference      | member_preferences                    |
| Search         | search          | saved_searches, search_history        |
| Matching       | matching        | rules, scores, recommendations        |
| Interest       | engagement      | interests                             |
| Shortlist      | engagement      | shortlists                            |
| Chat           | communication   | conversations, messages               |
| Tenant         | tenant          | tenants                               |
| Branch         | tenant          | branches                              |
| Matchmaker     | crm             | matchmakers, assignments              |
| CRM            | crm             | leads, tasks, notes                   |
| Subscription   | commerce        | plans, subscriptions                  |
| Payment        | payment         | orders, transactions                  |
| Verification   | verification    | cases, reviews                        |
| Privacy        | privacy         | consents, blocks, reports             |
| Notification   | notification    | notifications, delivery               |
| Admin          | admin           | configurations, feature flags         |
| Analytics      | analytics       | reporting projections                 |

# 2.44 Recommended Build Order

Do **not** build all 20 bricks simultaneously.

Recommended dependency order:

```
01 Identity
      ↓
02 Tenant
      ↓
03 Branch
      ↓
04 Member
      ↓
05 Profile
      ↓
06 Preferences
      ↓
07 Verification
      ↓
08 Privacy
      ↓
09 Search
      ↓
10 Matching
      ↓
11 Interest
      ↓
12 Shortlist
      ↓
13 Communication
      ↓
14 Subscription
      ↓
15 Payment
      ↓
16 Matchmaker
      ↓
17 CRM
      ↓
18 Notification
      ↓
19 Administration
      ↓
20 Analytics
```

There are parallelization opportunities later, but this is the **logical dependency chain**.

# 2.45 Major Model - First Version

The entire platform now becomes:

```
PLATFORM
                            │
                    ┌───────┴────────┐
                    ▼                ▼
                 TENANT            DIRECT B2C
                    │
             ┌──────┴──────┐
             ▼             ▼
          BRANCH        MATCHMAKER
             │             │
             │            CRM
             │
             └──────┐
                    ▼
                  MEMBER
                    │
       ┌────────────┼─────────────┐
       ▼            ▼             ▼
    PROFILE     PREFERENCES    VERIFICATION
       │            │
       └──────┬─────┘
              ▼
           SEARCH
              │
              ▼
          MATCHING
              │
       ┌──────┼─────────┐
       ▼      ▼         ▼
    INTEREST SHORTLIST CHAT
                         │
                         ▼
                  RELATIONSHIP

Member
  │
  ▼
Subscription
  │
  ▼
Plan + Features
  │
  ▼
Order
  │
  ▼
Payment

All domains
    │
    ├── Privacy
    ├── Notification
    ├── Audit
    └── Analytics
```

This is the **Major Model v0.1**. We should not freeze it yet; Phase 2 still has some important business decisions to resolve.

# 2.46 Phase 2 Open Questions

Before we freeze the physical database, these decisions matter.

### A. Member ownership

Should one member be able to belong to:

**Option A**

```
One Member → One Tenant
```

or:

**Option B - Recommended**

```
One Member
   ↓
Multiple Tenant Memberships
```

This affects the entire multi-bureau architecture.

### B. Family access

Should parents/family members receive their own login?

Potential model:

```
Member
  │
  ├── Self
  ├── Father
  ├── Mother
  ├── Sibling
  └── Guardian
```

with controlled permissions.

### C. Contact information

Should phone/email be:

```
Always hidden
        ↓
Interest accepted
        ↓
Contact unlock
        ↓
Visible
```

or should Premium/Elite members have different rules?

### D. Horoscope

Should horoscope be:

```
Optional
```

or mandatory for particular tenant/bureau configurations?

### E. Matchmaker ownership

Can a member have:

```
One active matchmaker
```

or:

```
Primary Matchmaker
+
Backup Matchmaker
+
Branch Supervisor
```


### F. Cross-tenant matching

Can:

```
Bureau A Member
```

be recommended to:

```
Bureau B Member
```

?

This is a major commercial/privacy decision.

### G. Database tenancy

Do we want:

```
Shared Database
Shared Schema
TenantId
```

initially?

**Recommended:** Yes.

Later, enterprise tenants can potentially move to:

```
Database-per-Tenant
```

if required.

# 2.47 Phase 2 Deliverables Completed

At this point we have established:

-
✅ 20 domain bricks

-
✅ Domain boundaries

-
✅ Aggregate roots

-
✅ Core entities

-
✅ Logical database schemas

-
✅ Core tables

-
✅ Relationships

-
✅ Tenant model

-
✅ Member model

-
✅ Profile decomposition

-
✅ Preference model

-
✅ Search vs Matching separation

-
✅ Matching lifecycle

-
✅ Interest lifecycle

-
✅ Chat lifecycle

-
✅ Subscription model

-
✅ Payment model

-
✅ Verification lifecycle

-
✅ Privacy model

-
✅ CRM/Matchmaker model

-
✅ Notification model

-
✅ Audit model

-
✅ Soft-delete strategy

-
✅ Primary key strategy

-
✅ Index strategy

-
✅ Domain events

-
✅ Aggregate boundaries

-
✅ Master domain model

-
✅ Open business decisions

The existing project specification also calls for the eventual database work to cover PK/FK constraints, indexing, full-text search, audit, soft-delete, tenant isolation, migrations, seed/reference data, and categories spanning identity, profile, preferences, matching, communication, CRM, subscription/payment, tenant, audit and configuration.

## Next: Phase 3 - System Architecture

When you say continue, I'll move to **Phase 3 - Complete System Architecture**, where we turn this domain model into the actual .NET 8 + React architecture:

```
Browser / Mobile
       ↓
React + TypeScript
       ↓
API / BFF
       ↓
.NET 8 Modular Monolith
       ↓
Application Layer
       ↓
Domain Layer
       ↓
Infrastructure
       ↓
PostgreSQL

Supporting Infrastructure:
Redis
SignalR
Background Jobs
File Storage
Payment Gateway
Email/SMS/WhatsApp
Observability
CI/CD
```

and define the **C4 Context -> Container -> Component -> Deployment models**, Clean Architecture project structure, module boundaries, security architecture, authentication/authorization, caching, messaging, file storage, search, real-time chat, payment integration, observability, deployment topology, and ADRs.
