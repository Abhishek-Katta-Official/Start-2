# Planning Business Model flow PHASE: 1

> Confluence page 1278137, version 1, pulled 2026-11-30T18:15:53.406Z

https://chatgpt.com/s/t_6ac27df14e708191928390fe444d88b1

# Phase 1 - Business Requirements & Product Blueprint

I have read the material you provided. Your existing SDLC/Jira structure already establishes the lifecycle from **Discovery -> Requirements -> Architecture -> Development -> QA -> UAT -> Go-Live -> Hypercare**, with 26 major workstreams.

For your actual product, I would **not** start by treating everything as one large application.

Instead, we should design it as a **Major Model made from independent functional bricks**. Each brick will eventually have its own:

-
Business requirements

-
Domain model

-
Database model

-
APIs

-
React screens

-
Services

-
Events

-
Workflows

-
Security rules

-
Jira Epic/Stories

-
Flow diagrams

-
Test strategy

The final application becomes the combination of these bricks.

# 1. Product Vision

## Working Product Concept

**Premium Matrimony + Marriage Bureau + Assisted Matchmaking Platform**

The platform will support two major ways of finding a partner:

### Path A - Digital Matrimony

A user joins the platform directly and searches for suitable profiles.

```
Guest
  ↓
Register
  ↓
Create Profile
  ↓
Choose Plan
  ↓
Search Profiles
  ↓
View Matches
  ↓
Shortlist
  ↓
Send Interest
  ↓
Accept Interest
  ↓
Chat
  ↓
Contact / Meeting
  ↓
Marriage
```


### Path B - Marriage Bureau / Local Broker

A user chooses a local marriage bureau/matchmaker and receives assisted matchmaking.

```
Guest
  ↓
Find Local Bureau
  ↓
Select Branch / Matchmaker
  ↓
Subscribe to Bureau Service
  ↓
Profile Created
  ↓
Matchmaker Verification
  ↓
Matchmaker Searches Database
  ↓
Personalized Recommendations
  ↓
Interest
  ↓
Family Coordination
  ↓
Communication
  ↓
Meeting
  ↓
Marriage
```

This dual model is one of the most important differences between your platform and a normal matrimony website.

# 2. Core Business Model

I recommend thinking about the platform as **three interconnected businesses**.

```
MATRIMONY PLATFORM
                           │
          ┌────────────────┼────────────────┐
          │                │                │
          ▼                ▼                ▼
   DIGITAL MATRIMONY   BUREAU NETWORK   PREMIUM CONCIERGE
          │                │                │
          ▼                ▼                ▼
    Self Service       Assisted        Fully Assisted
    Matching           Matching        Luxury Service
```


## 2.1 Digital Matrimony

Normal users can:

-
Create profile

-
Upload photos

-
Define partner preferences

-
Search

-
Filter

-
Shortlist

-
Send interests

-
Receive interests

-
Chat

-
Subscribe

-
Unlock contact details

-
Request verification

-
Block/report

-
Get recommendations

## 2.2 Local Marriage Bureau

This is the major differentiator.

A user can choose:

"I don't want to search everything myself. I want a local marriage expert to find matches for me."

The system therefore needs:

```
Platform
   │
   ├── Tenant
   │     ├── Branch
   │     │     ├── Matchmaker
   │     │     ├── Support
   │     │     └── Finance
   │
   └── Independent Members
```

This fits your existing multi-tenant direction, where the system supports branches/franchises and assisted matchmaking.

# 3. Subscription Pyramid

I would design the pricing architecture so that **plans are configuration**, not hard-coded into the application.

For example:

| Tier  | Positioning  | Typical Facilities  |
| Free           | Explore                  | Basic profile/search              |
| Basic          | Entry                    | Search + limited interests        |
| Premium        | Serious matchmaking      | More visibility + communication   |
| Elite          | High-value matchmaking   | Priority recommendations          |
| Luxury         | Concierge                | Matchmaker assistance             |
| Ultra Luxury   | Private service          | Dedicated relationship manager    |
The actual prices should remain configurable.

```
ULTRA LUXURY
                     Dedicated Concierge
                             ▲
                             │
                          LUXURY
                    Personal Matchmaker
                             ▲
                             │
                           ELITE
                  Priority Matchmaking
                             ▲
                             │
                         PREMIUM
                 Advanced Communication
                             ▲
                             │
                           BASIC
                    Standard Matrimony
                             ▲
                             │
                           FREE
                     Explore Platform
```

This also aligns with the supplied requirement for subscriptions, add-ons and concierge services.

# 4. The "Brick Model"

This is the most important architectural decision for your project.

I recommend approximately **20 major product bricks**.

## Brick 01 - Identity

Responsible for:

-
Registration

-
Login

-
OTP

-
Password

-
MFA

-
Sessions

-
Devices

-
Social login

-
Account recovery

## Brick 02 - Member

Responsible for:

-
Member account

-
Personal information

-
Family

-
Education

-
Career

-
Lifestyle

-
Religion

-
Community

-
Horoscope

-
Photos

-
Documents

## Brick 03 - Profile

Responsible for:

-
Profile completeness

-
Publishing

-
Profile lifecycle

-
Profile visibility

-
Privacy

-
Verification status

## Brick 04 - Preferences

Responsible for:

```
Age
Gender
Location
Religion
Community
Education
Profession
Income
Lifestyle
Horoscope
Family preferences
Custom preferences
```


## Brick 05 - Search

Responsible for:

-
Basic search

-
Advanced search

-
Filtering

-
Sorting

-
Pagination

-
Saved searches

-
Search history

# 5. Matching Brick

## Brick 06 - Matching Engine

This should become its **own major subsystem**.

It should eventually support:

```
Hard Filters
     +
Preferences
     +
Compatibility
     +
Profile Similarity
     +
Horoscope
     +
Location
     +
Business Rules
     +
Matchmaker Override
     ↓
MATCH SCORE
```

Example:

```
MATCH ENGINE
                         │
       ┌─────────────────┼─────────────────┐
       │                 │                 │
       ▼                 ▼                 ▼
 Hard Filters      Preference Score   Compatibility
       │                 │                 │
       └─────────────────┼─────────────────┘
                         │
                         ▼
                  Horoscope Score
                         │
                         ▼
                   Business Rules
                         │
                         ▼
                 Matchmaker Override
                         │
                         ▼
                  FINAL MATCH SCORE
```

The supplied requirements already call for rule-based matching, compatibility scoring, horoscope matching, weighted scoring, recommendations and matchmaker overrides.

# 6. Communication Brick

## Brick 07 - Interest

```
Member A
   │
   │ Send Interest
   ▼
Interest
   │
   ├── Pending
   ├── Accepted
   ├── Rejected
   └── Expired
```


## Brick 08 - Shortlist

Users can:

-
Shortlist

-
Remove shortlist

-
Categorize candidates

-
Add private notes

## Brick 09 - Chat

```
Interest Accepted
       ↓
Conversation Created
       ↓
Messages
       ↓
Read Status
       ↓
Typing Status
       ↓
Attachments
       ↓
Block / Report
```

Chat should eventually become a separate technical subsystem because real-time communication has very different scaling requirements from normal REST APIs.

# 7. Bureau Brick

## Brick 10 - Tenant

A tenant represents a marriage bureau/franchise/company.

```
Platform
   │
   ├── Tenant A
   │     ├── Hyderabad Branch
   │     ├── Karimnagar Branch
   │     └── Warangal Branch
   │
   ├── Tenant B
   │     ├── Mumbai Branch
   │     └── Pune Branch
   │
   └── Tenant C
```


## Brick 11 - Branch

Each branch can have:

-
Branch manager

-
Matchmakers

-
Support staff

-
Finance staff

-
Local configuration

-
Local plans

-
Local branding

-
Local leads

-
Local members

## Brick 12 - Matchmaker

The matchmaker is a first-class business role.

```
Member
  ↓
Assigned Matchmaker
  ↓
Understand Requirements
  ↓
Search Candidate Database
  ↓
Generate Shortlist
  ↓
Review Compatibility
  ↓
Recommend Candidates
  ↓
Coordinate Interest
  ↓
Coordinate Families
  ↓
Meeting
```


# 8. CRM Brick

## Brick 13 - CRM

The CRM handles:

-
Leads

-
Lead sources

-
Follow-ups

-
Calls

-
Notes

-
Tasks

-
Matchmaker assignment

-
Customer interactions

-
Pipeline

-
Conversion

-
Retention

Your source specifically identifies leads, assignment, follow-ups, tasks, calls, notes, interactions and assisted matchmaking as CRM capabilities.

# 9. Revenue Bricks

## Brick 14 - Subscription

Responsible for:

```
Plans
  ↓
Features
  ↓
Pricing
  ↓
Subscription
  ↓
Renewal
  ↓
Upgrade
  ↓
Downgrade
  ↓
Expiry
```


## Brick 15 - Payment

Separate from subscription.

```
Subscription
     ↓
Checkout
     ↓
Payment Order
     ↓
Payment Gateway
     ↓
Webhook
     ↓
Transaction
     ↓
Invoice
     ↓
Subscription Activation
```

Potential gateway:

-
Razorpay - India-first

-
Stripe - international expansion

For the initial Indian launch, I would make **Razorpay the primary gateway abstraction**, while designing a provider interface so Stripe can be added later.

# 10. Trust & Safety Bricks

## Brick 16 - Verification

```
Phone
  ↓
Email
  ↓
Photo
  ↓
Identity
  ↓
Documents
  ↓
Admin Review
  ↓
Verified Profile
```


## Brick 17 - Privacy & Safety

Includes:

-
Profile visibility

-
Photo visibility

-
Contact visibility

-
Contact unlock

-
Block

-
Report

-
Abuse management

-
Consent

-
Privacy controls

These capabilities are explicitly part of the supplied requirements.

# 11. Platform Bricks

## Brick 18 - Notification

One abstraction supporting:

```
Email
SMS
WhatsApp
Push
In-App
```


## Brick 19 - Admin

Includes:

-
Users

-
Roles

-
Permissions

-
Verification queue

-
Tenants

-
Branches

-
Plans

-
Payments

-
Reports

-
Configuration

-
Audit

## Brick 20 - Reporting & Analytics

```
Member Analytics
Subscription Analytics
Revenue Analytics
Matching Analytics
CRM Analytics
Branch Analytics
Matchmaker Analytics
Operational Analytics
```


# 12. Major Business Flow

This is the first **master flow** I recommend using as the foundation for all later diagrams.

# 13. Master User Journey

The complete customer lifecycle becomes:

```
DISCOVER
                       │
                       ▼
                  Registration
                       │
                       ▼
                Profile Creation
                       │
                       ▼
              Verification Process
                       │
                       ▼
             Choose Matchmaking Path
                       │
           ┌───────────┴───────────┐
           ▼                       ▼
     Self-Service              Local Bureau
           │                       │
           ▼                       ▼
       Choose Plan           Choose Branch
           │                       │
           ▼                       ▼
        Search                 Matchmaker
           │                       │
           └───────────┬───────────┘
                       ▼
                 MATCH ENGINE
                       │
                       ▼
                Recommendations
                       │
                       ▼
                   Shortlist
                       │
                       ▼
                 Send Interest
                       │
                       ▼
               Interest Accepted
                       │
                       ▼
                     Chat
                       │
                       ▼
              Contact / Meeting
                       │
                       ▼
                Family Discussion
                       │
                       ▼
                 Relationship
                       │
                       ▼
                    MARRIAGE
```


# 14. Major System Model

The final system should eventually look conceptually like this:

```
┌─────────────────────┐
                         │     PUBLIC WEB      │
                         └──────────┬──────────┘
                                    │
                         ┌──────────▼──────────┐
                         │   MEMBER FRONTEND   │
                         └──────────┬──────────┘
                                    │
                 ┌──────────────────▼──────────────────┐
                 │              API GATEWAY             │
                 └──────────────────┬──────────────────┘
                                    │
       ┌────────────────────────────┼────────────────────────────┐
       │                            │                            │
       ▼                            ▼                            ▼
  IDENTITY                    MEMBER DOMAIN               TENANT DOMAIN
       │                            │                            │
       ▼                            ▼                            ▼
 AUTHORIZATION                PROFILE                    BRANCH
                                  │                       MATCHMAKER
                                  ▼
                            PREFERENCES
                                  │
                   ┌──────────────▼──────────────┐
                   │       MATCHING ENGINE       │
                   └──────────────┬──────────────┘
                                  │
              ┌───────────────────┼───────────────────┐
              ▼                   ▼                   ▼
          SEARCH              INTEREST              CHAT
              │                   │                   │
              └───────────────────┼───────────────────┘
                                  ▼
                           CRM / ASSISTED
                           MATCHMAKING
                                  │
             ┌────────────────────┼───────────────────┐
             ▼                    ▼                   ▼
       SUBSCRIPTION            PAYMENT          CONCIERGE
             │                    │                   │
             └────────────────────┼───────────────────┘
                                  ▼
                         NOTIFICATION ENGINE
                                  │
                   ┌──────────────┼──────────────┐
                   ▼              ▼              ▼
                 SMS            EMAIL         WHATSAPP
```


# 15. Important Architectural Principle

I strongly recommend that we **do not create the project as 26 microservices immediately**.

Your source has 26 Jira epics/workstreams, but that does **not** mean 26 deployable applications. The source itself separates major deliverables such as Authentication, Tenant Management, Profile, Search, Matching, Communication, CRM and Payments.

For the first production version, I would use:

### Modular Monolith

```
.NET 8 API
                       │
       ┌───────────────┼────────────────┐
       │               │                │
 Identity          Member          Matching
 Module             Module           Module
       │               │                │
 Tenant             Search          Communication
 Module             Module           Module
       │               │                │
 Payment            CRM             Notification
 Module             Module           Module
       │               │                │
       └───────────────┼────────────────┘
                       │
                   PostgreSQL
```

Then independently extract high-load components later:

```
Modular Monolith
      │
      ├── Chat Service
      ├── Search Service
      ├── Matching Engine
      ├── Notification Service
      └── Payment Integration Service
```

This is much safer than prematurely creating dozens of distributed services.

# 16. Recommended Technology Direction

For this particular product, my preliminary recommendation is:

| Area  | Recommendation  |
| Backend           | .NET 8 http://ASP.NET  Core                        |
| Architecture      | Clean Architecture + Modular Monolith      |
| ORM               | EF Core                                    |
| Database          | **PostgreSQL**                             |
| Frontend          | React + TypeScript                         |
| Server state      | React Query                                |
| UI                | MUI or Ant Design                          |
| API               | REST                                       |
| Real-time         | SignalR                                    |
| Cache             | Redis                                      |
| Search            | PostgreSQL initially -> OpenSearch later    |
| Background jobs   | Hangfire                                   |
| Messaging         | Azure Service Bus / RabbitMQ when needed   |
| File storage      | Azure Blob Storage                         |
| Authentication    | http://ASP.NET  Core Identity + JWT/refresh        |
| Payments          | Razorpay abstraction + Stripe-ready        |
| Notifications     | Provider abstraction                       |
| Observability     | OpenTelemetry + centralized logging        |
| CI/CD             | GitHub Actions or Azure DevOps             |
| Cloud             | Azure                                      |

### Why PostgreSQL?

For this project I would choose **PostgreSQL over SQL Server** primarily because:

-
Excellent JSON/JSONB support for flexible profile attributes.

-
Strong relational capabilities.

-
PostgreSQL full-text capabilities are useful for the initial search implementation.

-
Excellent support for modern cloud deployments.

-
Lower infrastructure/licensing friction.

-
Strong ecosystem for future search/geospatial extensions.

However, **SQL Server is still completely viable**, especially if your organization is heavily invested in Microsoft/Azure.

# 17. Non-Functional Business Requirements

These need to be treated as product requirements, not afterthoughts.

| Area  | Target  |
| Availability       | 99.9%+                                  |
| API response       | P95 < 500 ms for normal operations      |
| Search             | P95 < 1 sec                             |
| Chat               | Near real-time                          |
| Authentication     | MFA capable                             |
| Data encryption    | At rest + transit                       |
| Audit              | Administrative actions auditable        |
| Tenant isolation   | Mandatory                               |
| Privacy            | Explicit member-controlled visibility   |
| Scalability        | Horizontal API scaling                  |
| Backup             | Automated                               |
| Recovery           | Defined RPO/RTO                         |
| Accessibility      | WCAG-oriented                           |
| Security           | OWASP-oriented                          |
| Compliance         | DPDP + applicable privacy obligations   |
| Observability      | Logs + metrics + traces                 |
| Payments           | Idempotent webhooks                     |
Your supplied material also explicitly requires security/privacy throughout the project and says payment webhooks must be idempotent.

# 18. MVP vs Full Platform

I would **not build everything in Version 1**.

## MVP

```
Identity
+
Member Profile
+
Preferences
+
Search
+
Basic Matching
+
Interest
+
Shortlist
+
Basic Chat
+
Subscription
+
Payment
+
Verification
+
Admin
```


## V1

Add:

```
Local Bureaus
+
Branches
+
Matchmakers
+
CRM
+
Assisted Matching
+
Advanced Matching
+
Notifications
+
Reporting
```


## V2

Add:

```
Luxury Concierge
+
Advanced Recommendation Engine
+
AI-assisted Matching
+
Advanced Analytics
+
Franchise Management
+
International Expansion
```


# 19. Major Flow Diagram Inventory

Because you specifically want **all flows**, I recommend we eventually create a diagram library rather than one giant unreadable diagram.

### Business flows

-
Guest -> Registration

-
Registration -> Profile

-
Profile -> Verification

-
Subscription

-
Upgrade/Downgrade

-
Search

-
Matching

-
Recommendation

-
Interest

-
Shortlist

-
Chat

-
Contact Unlock

-
Meeting

-
Marriage journey

-
Local Bureau selection

-
Matchmaker workflow

-
Concierge workflow

### Security flows

-
Login

-
OTP

-
MFA

-
Password reset

-
Refresh token

-
Session revocation

-
Device management

-
Authorization

### Payment flows

-
Checkout

-
Payment success

-
Payment failure

-
Webhook

-
Refund

-
Renewal

-
Expiry

-
Reconciliation

### Administrative flows

-
Tenant onboarding

-
Branch onboarding

-
Matchmaker assignment

-
Verification queue

-
User suspension

-
Report handling

-
Content moderation

### Technical flows

-
API request

-
Database transaction

-
Cache

-
Background job

-
Notification

-
Real-time chat

-
File upload

-
Search indexing

-
Matching calculation

-
Audit logging

These should become individual **brick diagrams** rather than forcing everything into one canvas.

# 20. The Architecture We Will Build Phase-by-Phase

The complete project should ultimately become:

```
MAJOR MATRIMONY MODEL
                                  │
        ┌─────────────────────────┼──────────────────────────┐
        │                         │                          │
        ▼                         ▼                          ▼
    BUSINESS                  PRODUCT                    TECHNICAL
     MODEL                    MODEL                       MODEL
        │                         │                          │
        ▼                         ▼                          ▼
 Personas                    Features                   Architecture
 Journeys                    Modules                    Domain
 Revenue                     Plans                      Database
 Branches                    Workflows                  APIs
 Concierge                   Rules                      React
        │                         │                          │
        └─────────────────────────┼──────────────────────────┘
                                  ▼
                           IMPLEMENTATION
                                  │
             ┌────────────────────┼────────────────────┐
             ▼                    ▼                    ▼
           Backend             Frontend              DevOps
             │                    │                    │
             └────────────────────┼────────────────────┘
                                  ▼
                               TESTING
                                  │
                                  ▼
                                UAT
                                  │
                                  ▼
                              PRODUCTION
```


# Open Questions - Phase 1

These are the business decisions we should eventually lock down:

-
**Is the primary business B2C matrimony, B2B marriage-bureau SaaS, or both?**

-
Can a member subscribe directly **and** simultaneously use a local bureau?

-
Should each bureau/franchise have completely independent member databases, or should branches access a shared platform-wide member pool?

-
Can a member change from one bureau to another?

-
Should matchmakers see all platform profiles or only profiles explicitly accessible to their tenant?

-
Should plans be global, tenant-specific, or both?

-
Will pricing differ by city/branch?

-
Should the platform support international users/currencies later?

-
Should horoscope matching be mandatory, optional, or community-specific?

-
Should family members have separate accounts/access?

-
Should parents be able to manage a member profile?

-
Should chat become available only after mutual interest?

-
Should contact details require payment/unlock?

-
Should premium users receive higher ranking/visibility?

-
What exactly distinguishes **Premium / Elite / Luxury / Ultra Luxury**?

-
Should concierge customers get a dedicated human relationship manager?

-
Should matchmakers be paid commission based on successful subscriptions/marriages?

-
Should the platform charge bureaus SaaS fees, commission, subscription fees, or a combination?

-
Should a marriage outcome be recorded in the system?

-
Which country is the initial launch market?

# Next Phase

**Phase 2 - Domain & Database Design**

In the next phase, I recommend we go **brick-by-brick**, rather than immediately dumping hundreds of tables.

We will build:

```
BRICK 01 Identity
      ↓
BRICK 02 Member
      ↓
BRICK 03 Profile
      ↓
BRICK 04 Preferences
      ↓
BRICK 05 Search
      ↓
BRICK 06 Matching
      ↓
BRICK 07 Interest
      ↓
BRICK 08 Shortlist
      ↓
BRICK 09 Chat
      ↓
BRICK 10 Tenant
      ↓
BRICK 11 Branch
      ↓
BRICK 12 Matchmaker
      ↓
BRICK 13 CRM
      ↓
BRICK 14 Subscription
      ↓
BRICK 15 Payment
      ↓
BRICK 16 Verification
      ↓
BRICK 17 Privacy/Safety
      ↓
BRICK 18 Notification
      ↓
BRICK 19 Administration
      ↓
BRICK 20 Analytics
```

For each brick, I'll define **business rules -> entities -> tables -> relationships -> APIs -> events -> state transitions -> edge cases -> Mermaid diagrams**, and then combine them into the **master ER/domain model**.

**Say **continue when you want me to start Phase 2.
