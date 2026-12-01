# ChatGPT Prompt for Epic Creation

> Confluence page 491521, version 1, pulled 2026-12-01T02:43:08.481Z

👍 Yes. Your original prompt is focused on the **application requirements**, but for Jira you need a separate **Project Delivery / SDLC execution structure**.

https://chatgpt.com/s/t_6abfda0429f08191a255a6911a189a68

The Jira structure should follow the actual project lifecycle:

**Discovery -> Planning -> Architecture -> UX/UI -> Database -> Backend -> Frontend -> Integration -> QA -> UAT -> Deployment -> Launch -> Hypercare**

Below is a reusable prompt you can give to Cursor/ChatGPT/another AI coding agent to generate the Jira Epics, stories, tasks, and CSV/import script.

## 1. Recommended Jira Epic Structure

I would structure the project into these epics:

| Epic  | Phase  | Purpose  |
| EPIC-01  | Pre-Planning  | Business discovery, scope, stakeholders, feasibility  |
| EPIC-02  | Product Requirements  | BRD, FRD, NFR, user journeys, acceptance criteria  |
| EPIC-03  | Project Planning  | Roadmap, releases, sprint planning, estimates, risks  |
| EPIC-04  | Solution Architecture  | C4, component architecture, integrations, security architecture  |
| EPIC-05  | Domain & Entity Design  | Domain model, entity relationships, business rules  |
| EPIC-06  | Database Design  | ERD, tables, indexes, migrations, seed data  |
| EPIC-07  | UX/UI Design  | Figma/Penpot, design system, prototypes  |
| EPIC-08  | API & Backend Foundation  | .NET solution, Clean Architecture, API standards  |
| EPIC-09  | Authentication & Authorization  | Identity, JWT, RBAC, permissions, MFA  |
| EPIC-10  | Tenant & Branch Management  | Multi-tenancy, branches, tenant configuration  |
| EPIC-11  | Member Profile  | Registration/profile/family/education/career/etc.  |
| EPIC-12  | Search & Preferences  | Search, filters, preferences  |
| EPIC-13  | Matching Engine  | Matching, scoring, horoscope, recommendations  |
| EPIC-14  | Verification & Privacy  | Profile verification, privacy, blocking/reporting  |
| EPIC-15  | Communication  | Chat, interests, notifications  |
| EPIC-16  | CRM & Matchmaker  | Leads, assignments, follow-ups, assisted matchmaking  |
| EPIC-17  | Subscription & Payments  | Plans, Razorpay/Stripe, invoices, refunds  |
| EPIC-18  | Admin & Reporting  | Dashboards, reports, administration  |
| EPIC-19  | React Frontend  | Member/admin/matchmaker applications  |
| EPIC-20  | Integration & System Testing  | End-to-end integration  |
| EPIC-21  | QA & Security Testing  | Functional, security, performance testing  |
| EPIC-22  | UAT & Business Validation  | User acceptance and business sign-off  |
| EPIC-23  | DevOps & Deployment  | CI/CD, environments, infrastructure  |
| EPIC-24  | Production Launch  | Go-live, migration, monitoring  |
| EPIC-25  | Hypercare & Post-Production  | Support, stabilization, optimization  |
| EPIC-26  | Documentation & Knowledge Transfer  | Confluence, API docs, runbooks, KT  |
This is better than creating one giant "Backend" and one giant "Frontend" epic because each epic represents a **business/project-management outcome**.

# 2. Master Prompt for Generating Jira Epics

You can paste the following directly into Cursor/ChatGPT.

# ROLE

You are a Senior Program Manager, Agile Delivery Manager, Principal Solution Architect, Business Analyst, Product Owner, Technical Lead, and Jira Administrator with 15+ years of experience delivering enterprise SaaS applications.

You are responsible for converting the provided Premium Marriage Bureau Application requirements into a complete Jira project delivery structure.

The objective is NOT only to create development tickets.

The objective is to create a complete Software Development Life Cycle (SDLC) project plan covering:

Discovery
-> Pre-Planning
-> Requirements
-> Project Planning
-> Architecture
-> Domain Design
-> Database Design
-> UX/UI Design
-> Technical Foundation
-> Backend Development
-> Frontend Development
-> Integrations
-> Testing
-> UAT
-> DevOps
-> Production Launch
-> Hypercare
-> Documentation

# PROJECT

Project Name:

Premium Marriage Bureau Application

Technology:

Backend:
.NET 8
http://ASP.NET  Core Web API
Clean Architecture
Entity Framework Core
CQRS/MediatR where appropriate

Frontend:
React
TypeScript
React Query
Component Library

Database:
SQL Server or PostgreSQL

Architecture:
Multi-tenant SaaS
REST API
Real-time communication
Cloud deployment

Business Model:

Premium marriage/matrimony bureau platform supporting:

-
Members

-
Premium Members

-
Matchmakers

-
Branches

-
Franchise/Bureau tenants

-
Administrators

-
Subscriptions

-
Add-ons

-
Concierge services

-
Assisted matchmaking

# PRIMARY OBJECTIVE

Create a Jira project structure that represents the complete project lifecycle.

The Jira hierarchy should be:

Epic
-> Story
-> Task
-> Sub-task

Use Epics for major project phases/modules.

Do NOT create an Epic for every small feature.

Each Epic must represent a significant deliverable or workstream.

# IMPORTANT PROJECT MANAGEMENT RULE

Organize work in the correct dependency order.

The project must NOT start with coding.

Use the following lifecycle:

-
Pre-Planning

-
Requirements Discovery

-
Product Planning

-
Architecture

-
Domain/Entity Design

-
Database Design

-
UX/UI Design

-
Technical Foundation

-
Backend/API Development

-
Frontend Development

-
Integrations

-
Testing

-
UAT

-
DevOps/Deployment

-
Production Launch

-
Hypercare

-
Documentation/Knowledge Transfer

Where work can happen in parallel, explicitly identify the parallel workstreams.

# EPIC STRUCTURE

Create the following Epics.

## EPIC 01 - PRE-PLANNING & DISCOVERY

Purpose:

Establish project scope, stakeholders, business objectives, assumptions, constraints and feasibility before detailed planning begins.

Include Stories/Tasks for:

-
Identify stakeholders

-
Identify business owners

-
Identify product owner

-
Identify technical stakeholders

-
Define business vision

-
Define business objectives

-
Identify target users

-
Define personas

-
Identify business problems

-
Identify business opportunities

-
Define initial scope

-
Identify out-of-scope items

-
Identify assumptions

-
Identify constraints

-
Identify dependencies

-
Identify risks

-
Conduct feasibility analysis

-
Technical feasibility

-
Operational feasibility

-
Security feasibility

-
Infrastructure feasibility

-
Integration feasibility

-
Identify third-party systems

-
Identify regulatory requirements

-
Identify data privacy requirements

-
Define initial product roadmap

-
Conduct project kickoff

Deliverables:

-
Project Charter

-
Stakeholder Register

-
Initial Scope

-
Initial Risk Register

-
Initial Assumption Register

-
Initial Dependency Register

-
Feasibility Assessment

-
Project Kickoff Document

Dependencies:

None.

## EPIC 02 - BUSINESS & PRODUCT REQUIREMENTS

Create detailed requirements.

Include:

-
Business Requirements Document

-
Functional Requirements

-
Non-Functional Requirements

-
User Personas

-
User Journeys

-
User Stories

-
Acceptance Criteria

-
Business Rules

-
Process Flows

-
Exception Scenarios

-
Reporting Requirements

-
Compliance Requirements

-
Privacy Requirements

-
Security Requirements

-
Integration Requirements

Modules:

-
Guest

-
Member

-
Premium Member

-
Matchmaker

-
Branch Admin

-
Super Admin

-
Support

-
Finance

-
Tenant Management

-
Profile Management

-
Search

-
Matching

-
Communication

-
CRM

-
Subscription

-
Payment

-
Verification

-
Reporting

Deliverable:

Approved Product Requirements Specification.

## EPIC 03 - PROJECT PLANNING & DELIVERY MANAGEMENT

Create the delivery plan.

Include:

-
Work Breakdown Structure

-
Release plan

-
MVP scope

-
Beta scope

-
Production scope

-
Sprint structure

-
Sprint duration

-
Team allocation

-
Capacity planning

-
Story point estimation

-
Dependency mapping

-
Risk management

-
RAID log

-
Communication plan

-
Stakeholder reporting

-
Definition of Ready

-
Definition of Done

-
Release criteria

-
Change management process

-
Environment strategy

-
Branching strategy

-
Versioning strategy

Create milestones:

-
Requirements Complete

-
Architecture Complete

-
Design Complete

-
Database Complete

-
MVP Complete

-
Beta Complete

-
UAT Complete

-
Production Ready

-
Go-Live

## EPIC 04 - SOLUTION ARCHITECTURE

Create the complete technical architecture.

Include:

-
Architecture principles

-
System context diagram

-
C4 context diagram

-
Container diagram

-
Component diagrams

-
Deployment architecture

-
Security architecture

-
Integration architecture

-
Data flow diagrams

-
Authentication architecture

-
Authorization architecture

-
Multi-tenant architecture

-
Notification architecture

-
Payment architecture

-
Chat architecture

-
File storage architecture

-
Search architecture

-
Caching architecture

-
Background processing architecture

-
Logging architecture

-
Monitoring architecture

-
Disaster recovery architecture

Create Architecture Decision Records for:

-
Database choice

-
Authentication

-
Authorization

-
ORM

-
CQRS

-
Messaging

-
Cache

-
Search

-
File storage

-
Payment provider

-
Cloud platform

-
Real-time communication

Deliverables:

-
Architecture Document

-
C4 Diagrams

-
Sequence Diagrams

-
Deployment Diagram

-
ADRs

## EPIC 05 - DOMAIN MODEL & ENTITY DESIGN

Design the domain before implementing the database.

Create:

-
Domain boundaries

-
Bounded contexts

-
Aggregates

-
Entities

-
Value objects

-
Enumerations

-
Domain events

-
Business rules

-
Entity relationships

-
Ownership rules

-
Lifecycle states

Identify entities for:

Identity
Profile
Family
Education
Career
Lifestyle
Horoscope
Preferences
Matching
Communication
CRM
Subscription
Payment
Tenant
Branch
Verification
Audit

Deliverables:

-
Domain Model

-
Entity Relationship Conceptual Model

-
Domain Rules

-
Aggregate Design

## EPIC 06 - DATABASE DESIGN

Create the complete physical database design.

Include:

-
Database selection

-
Schema design

-
Tables

-
Columns

-
Primary keys

-
Foreign keys

-
Unique constraints

-
Check constraints

-
Indexes

-
Composite indexes

-
Full-text search strategy

-
Audit columns

-
Soft-delete strategy

-
Tenant isolation

-
Row-level security where appropriate

-
Migration strategy

-
Seed data

-
Lookup tables

-
Reference data

Create ER diagrams.

Generate:

-
DDL specification

-
EF Core entity mapping plan

-
Migration strategy

-
Seed strategy

-
Backup strategy

-
Restore strategy

Database categories:

Identity
Profile
Preferences
Matching
Communication
CRM
Subscription
Payment
Tenant
Audit
Configuration
Content

## EPIC 07 - UX/UI DESIGN

Design the complete user experience before frontend implementation.

Create:

-
UX research

-
User journeys

-
Information architecture

-
Navigation

-
Wireframes

-
High-fidelity designs

-
Responsive designs

-
Design system

-
Component library

-
Accessibility

-
Empty states

-
Error states

-
Loading states

-
Confirmation states

-
Permission states

Design:

Public Website
Member Portal
Premium Member Portal
Matchmaker Portal
Branch Admin Portal
Super Admin Portal
Finance Portal
Support Portal

Deliverables:

-
Figma/Penpot project

-
Design system

-
Wireframes

-
Prototypes

-
Responsive designs

-
Developer handoff

## EPIC 08 - TECHNICAL FOUNDATION & DEVELOPMENT SETUP

Create the technical foundation.

Backend:

-
.NET solution

-
Clean Architecture projects

-
Domain project

-
Application project

-
Infrastructure project

-
API project

-
Dependency injection

-
Configuration

-
EF Core

-
Database connection

-
Logging

-
Exception handling

-
Validation

-
Swagger

-
API versioning

-
Health checks

-
Authentication foundation

-
Authorization foundation

Frontend:

-
React application

-
TypeScript

-
React Query

-
Routing

-
Axios

-
Component library

-
Form library

-
Validation

-
State management

-
Error handling

-
Environment configuration

DevOps:

-
Git repository

-
Branching strategy

-
CI pipeline

-
CD pipeline

-
Development environment

-
QA environment

-
UAT environment

-
Production environment

# EPIC 09 - AUTHENTICATION & AUTHORIZATION

Implement:

-
Registration

-
Email verification

-
Phone verification

-
OTP

-
Login

-
Logout

-
JWT

-
Refresh token

-
Password reset

-
MFA

-
Social login

-
Session management

-
Device management

-
Token revocation

-
RBAC

-
Permissions

-
Policies

-
Claims

-
Resource ownership

# EPIC 10 - MULTI-TENANT & BRANCH MANAGEMENT

Implement:

-
Tenant creation

-
Tenant onboarding

-
Tenant configuration

-
Tenant branding

-
Branch management

-
Tenant users

-
Branch users

-
Tenant roles

-
Tenant permissions

-
Tenant-specific plans

-
Tenant-specific configuration

-
Data isolation

-
Tenant audit

-
Tenant suspension

-
Tenant activation

# EPIC 11 - MEMBER PROFILE MANAGEMENT

Implement:

-
Member registration

-
Personal information

-
Contact information

-
Family details

-
Education

-
Career

-
Income

-
Lifestyle

-
Religion

-
Community

-
Location

-
Horoscope

-
Photos

-
Documents

-
Profile completeness

-
Profile privacy

-
Profile publishing

-
Profile lifecycle

# EPIC 12 - SEARCH & PREFERENCES

Implement:

-
Basic search

-
Advanced search

-
Filters

-
Sorting

-
Pagination

-
Saved searches

-
Partner preferences

-
Age range

-
Location

-
Education

-
Profession

-
Income

-
Religion

-
Community

-
Lifestyle

-
Horoscope criteria

-
Custom business filters

# EPIC 13 - MATCHING ENGINE

Implement:

-
Rule-based matching

-
Compatibility scoring

-
Preference matching

-
Profile similarity

-
Horoscope matching

-
Weighted scoring

-
Match recommendations

-
Matchmaker overrides

-
Manual matching

-
Match explanation

-
Match history

-
Match status

-
Recommendation refresh

Create unit tests for scoring rules.

# EPIC 14 - PROFILE VERIFICATION & PRIVACY

Implement:

-
Profile verification

-
Phone verification

-
Email verification

-
Identity verification

-
Photo verification

-
Document verification

-
Admin verification

-
Privacy settings

-
Photo visibility

-
Contact visibility

-
Contact unlock

-
Block user

-
Report user

-
Abuse handling

-
Consent management

# EPIC 15 - COMMUNICATION

Implement:

-
Send interest

-
Accept interest

-
Reject interest

-
Shortlist

-
Chat

-
Conversation

-
Message

-
Read status

-
Typing status

-
Online status

-
Attachments

-
Block communication

-
Notifications

# EPIC 16 - CRM & MATCHMAKER OPERATIONS

Implement:

-
Leads

-
Lead sources

-
Lead qualification

-
Matchmaker assignment

-
Matchmaker workload

-
Follow-ups

-
Tasks

-
Calls

-
Notes

-
Customer interactions

-
Match recommendations

-
Assisted matchmaking

-
Pipeline

-
CRM dashboard

-
Matchmaker performance

# EPIC 17 - SUBSCRIPTION & PAYMENT

Implement:

-
Subscription plans

-
Plan features

-
Add-ons

-
Coupons

-
Discounts

-
Checkout

-
Razorpay/Stripe

-
Payment orders

-
Payment transactions

-
Webhooks

-
Invoice

-
Refund

-
Failed payment

-
Retry

-
Subscription renewal

-
Expiration

-
Reconciliation

All payment webhooks must be idempotent.

# EPIC 18 - ADMINISTRATION & REPORTING

Implement:

-
Admin dashboard

-
Member dashboard

-
Matchmaker dashboard

-
Branch dashboard

-
Finance dashboard

-
User management

-
Role management

-
Permission management

-
Verification queue

-
Reports

-
Revenue reports

-
Subscription reports

-
Match reports

-
CRM reports

-
Audit reports

# EPIC 19 - REACT FRONTEND IMPLEMENTATION

Implement frontend applications based on approved UX/UI designs.

Create stories by functional module.

For each feature include:

-
Page

-
Route

-
Component

-
API integration

-
React Query query

-
React Query mutation

-
Form

-
Validation

-
Loading state

-
Error state

-
Empty state

-
Permission handling

-
Responsive behavior

-
Accessibility

# EPIC 20 - SYSTEM INTEGRATION

Integrate:

-
Authentication

-
Profile

-
Search

-
Matching

-
Chat

-
Notifications

-
CRM

-
Payments

-
Subscription

-
Verification

-
Admin

-
Reporting

Create end-to-end workflows.

# EPIC 21 - QA, SECURITY & PERFORMANCE TESTING

Create:

-
Test strategy

-
Test plan

-
Unit tests

-
Integration tests

-
API tests

-
UI tests

-
E2E tests

-
Regression tests

-
Security tests

-
Authorization tests

-
OWASP tests

-
Performance tests

-
Load tests

-
Stress tests

-
Accessibility tests

-
Cross-browser tests

-
Mobile responsive tests

# EPIC 22 - UAT & BUSINESS VALIDATION

Create:

-
UAT plan

-
UAT scenarios

-
Business validation

-
Stakeholder testing

-
Defect triage

-
Business sign-off

-
Release approval

UAT must validate complete business journeys rather than isolated technical features.

# EPIC 23 - DEVOPS & DEPLOYMENT

Create:

-
Infrastructure

-
CI/CD

-
Environment configuration

-
Secrets

-
Database deployment

-
Application deployment

-
Frontend deployment

-
Monitoring

-
Logging

-
Alerts

-
Backup

-
Disaster recovery

-
Rollback

-
Security scanning

# EPIC 24 - PRODUCTION GO-LIVE

Create:

-
Production readiness review

-
Infrastructure validation

-
Database migration

-
Data migration

-
Configuration verification

-
DNS

-
SSL

-
Payment production configuration

-
Notification production configuration

-
Smoke testing

-
Go-live checklist

-
Release approval

-
Go-live execution

# EPIC 25 - HYPERCARE & POST-PRODUCTION

Create:

-
Production monitoring

-
Incident management

-
Bug fixing

-
Performance optimization

-
User feedback

-
Business feedback

-
Support process

-
SLA monitoring

-
Technical debt backlog

-
Optimization backlog

Define:

-
P0

-
P1

-
P2

-
P3

incident handling.

# EPIC 26 - DOCUMENTATION & KNOWLEDGE TRANSFER

Create:

-
Product documentation

-
Architecture documentation

-
API documentation

-
Database documentation

-
Deployment documentation

-
Security documentation

-
Runbooks

-
Troubleshooting guide

-
Admin guide

-
User guide

-
Developer guide

-
QA documentation

-
Knowledge transfer sessions

# JIRA STORY GENERATION RULES

For every Epic create Stories.

Every Story must contain:

-
Summary

-
Description

-
Business Value

-
Acceptance Criteria

-
Dependencies

-
Priority

-
Story Points

-
Labels

-
Component

-
Assignee role

-
Definition of Done

Use this format:

As a <user/role>

I want

So that

Acceptance criteria must use:

Given
When
Then

Example:

Story:

As a Member,
I want to verify my phone number,
so that my account can be trusted by other members.

Acceptance Criteria:

Given I have registered with a valid phone number
When I request an OTP
Then the system should send an OTP.

Given I enter a valid OTP
When I submit it
Then the phone number should become verified.

Given I enter an invalid OTP
When I submit it
Then the system should reject the verification attempt.

# TECHNICAL TASK GENERATION

For complex Stories create technical Tasks/Subtasks.

Example:

Story:
Implement Member Registration

Tasks:

-
Create registration API

-
Create registration DTO

-
Create FluentValidation validator

-
Create domain service

-
Create repository

-
Create EF Core configuration

-
Create database migration

-
Implement password hashing

-
Implement OTP generation

-
Implement OTP notification

-
Implement React registration form

-
Add API integration

-
Add frontend validation

-
Add unit tests

-
Add integration tests

-
Add E2E test

# DEPENDENCY RULES

Explicitly define dependencies.

Example:

Requirements
-> Architecture
-> Domain Model
-> Database Design
-> UX/UI
-> Backend Foundation
-> API Development
-> Frontend Development
-> Integration
-> QA
-> UAT
-> Deployment
-> Production

However, identify parallelizable work.

For example:

Architecture
|
+---- Database Design
|
+---- UX/UI Design
|
+---- Backend Foundation

Database Design and UX/UI can proceed in parallel after sufficient requirements are approved.

# PRIORITY RULE

Use:

P0 = Critical
P1 = High
P2 = Medium
P3 = Low

Do not make everything P0.

# STORY POINT RULE

Use Fibonacci:

1
2
3
5
8
13

If a Story is larger than 13 points, split it.

# LABELS

Use labels such as:

planning
requirements
architecture
domain
database
ux
ui
backend
frontend
api
security
authentication
authorization
matching
crm
payment
notification
chat
testing
qa
uat
devops
deployment
production
documentation
technical-debt

# COMPONENTS

Create Jira Components:

-
Product

-
Architecture

-
Backend

-
Frontend

-
Database

-
UX/UI

-
QA

-
DevOps

-
Security

-
Payments

-
CRM

-
Matching

-
Communication

-
Infrastructure

-
Documentation

# MILESTONES

Create these milestones:

M0 - Project Initiation

M1 - Requirements Complete

M2 - Architecture Complete

M3 - UX/UI Complete

M4 - Database Complete

M5 - MVP Development Complete

M6 - Integration Complete

M7 - QA Complete

M8 - UAT Complete

M9 - Production Ready

M10 - Go-Live

M11 - Hypercare Complete

# SPRINT PLANNING

Assume:

1 Architect
3 Backend Developers
3 Frontend Developers
1 UI/UX Designer
2 QA Engineers
1 DevOps Engineer
1 Business Analyst

Sprint duration:

2 weeks.

Create a realistic sprint allocation.

Do not assign every person to every task.

Identify:

-
Critical path

-
Parallel work

-
Resource bottlenecks

-
Dependencies

-
Sprint goals

-
Milestones

# OUTPUT 1 - EPIC TABLE

Generate:

| Epic ID | Epic Name | Objective | Deliverables | Dependencies | Priority | Phase |

# OUTPUT 2 - STORY TABLE

Generate:

| Epic | Story ID | Story | User Role | Acceptance Criteria | Priority | Story Points | Dependencies |

# OUTPUT 3 - TECHNICAL TASK TABLE

Generate:

| Epic | Story | Task | Type | Owner Role | Story Points | Dependency |

# OUTPUT 4 - DEPENDENCY MAP

Create a Mermaid diagram.

Example:

```
flowchart TD
    A[Pre Planning] --> B[Requirements]
    B --> C[Project Planning]
    C --> D[Architecture]
    D --> E[Domain Design]
    E --> F[Database Design]
    D --> G[UX/UI Design]
    F --> H[Backend Foundation]
    G --> I[Frontend Foundation]
    H --> J[Backend Development]
    I --> K[Frontend Development]
    J --> L[Integration]
    K --> L
    L --> M[QA]
    M --> N[UAT]
    N --> O[Production Readiness]
    O --> P[Go Live]
    P --> Q[Hypercare]
```


# OUTPUT 5 - JIRA CSV

Generate a CSV suitable for Jira import.

Columns:

Issue Type
Summary
Description
Epic Name
Epic Link
Parent
Priority
Labels
Component
Story Points
Assignee
Reporter
Sprint
Due Date
Acceptance Criteria
Dependencies

Ensure CSV escaping is correct.

Do not put unescaped commas, quotes or line breaks inside CSV fields.

# OUTPUT 6 - JIRA REST API SCRIPT

Generate a script that creates the Jira project structure automatically.

Support:

-
Jira Cloud

-
Jira REST API v3

-
API token authentication

-
Environment variables

-
Epic creation

-
Story creation

-
Task creation

-
Sub-task creation

-
Labels

-
Components

-
Story points

-
Epic relationships

-
Dependencies

Preferred implementation:

Python.

Use:

JIRA_BASE_URL
JIRA_EMAIL
JIRA_API_TOKEN
JIRA_PROJECT_KEY

from environment variables.

Never hard-code credentials.

Implement:

-
Retry handling

-
HTTP error handling

-
Duplicate detection

-
Logging

-
Dry-run mode

-
Create mode

-
CSV export

-
JSON export

Example execution:

python jira_import.py --dry-run

python jira_import.py --create

python jira_import.py --export-csv jira.csv

# OUTPUT 7 - JIRA REST API JSON

Also generate JSON payload examples for:

Create Epic
Create Story
Create Task
Create Sub-task
Create Component
Create Version

# OUTPUT 8 - PROJECT ROADMAP

Create a timeline showing:

Planning
Architecture
Design
Development
Integration
Testing
UAT
Deployment
Launch
Hypercare

Include dependencies and parallel activities.

# IMPORTANT

Do not skip planning activities.

Do not start with database coding.

Do not start with controllers.

The project should first establish:

Business Requirements
-> Product Requirements
-> Architecture
-> Domain Model
-> Database Model
-> UX/UI
-> API Contract
-> Development

API/controller development should happen only after the API/domain/database contracts are sufficiently defined.

UX/UI should happen before frontend implementation.

QA planning should begin early, not only after development.

Security and privacy must be considered throughout the project.

Generate the Jira structure as if this is a real enterprise production project, not a tutorial project.

# 3. Jira Board Workflow

I recommend configuring the board roughly like this:

```
flowchart LR
    A[Backlog] --> B[Selected for Development]
    B --> C[In Progress]
    C --> D[Code Review]
    D --> E[QA Ready]
    E --> F[QA In Progress]
    F --> G[UAT Ready]
    G --> H[UAT]
    H --> I[Ready for Release]
    I --> J[Done]

    C -.-> K[Blocked]
    D -.-> K
    E -.-> K
    F -.-> K
```

For a mature team, I would also keep **Blocked** as a workflow state rather than simply putting blocked in a label.

# 4. Important: Don't Make Everything an Epic

For example, this should **not** become 15 separate epics:

Create Controller
Create DTO
Create Repository
Create Service
Create Entity

Those are implementation tasks.

Instead:

**Epic**

Member Profile Management

**Story**

Member can create a profile

**Technical Tasks**

```
Create MemberProfile entity
Create EF configuration
Create migration
Create CreateProfileCommand
Create validator
Create repository
Create service
Create API controller
Create React form
Create API integration
Create tests
```

This keeps Jira useful for **project management**, while still providing engineering-level traceability.

# 5. Recommended Dependency Structure

For your particular application, I'd use this overall dependency graph:

```
flowchart TD

    A[01 Pre-Planning] --> B[02 Requirements]
    B --> C[03 Project Planning]

    C --> D[04 Solution Architecture]
    D --> E[05 Domain & Entity Design]

    E --> F[06 Database Design]

    D --> G[07 UX/UI Design]

    D --> H[08 Technical Foundation]

    F --> H
    G --> I[19 React Frontend Implementation]

    H --> J[09 Authentication]
    H --> K[10 Multi-Tenant]
    H --> L[11 Member Profile]
    
    J --> L
    K --> L

    L --> M[12 Search]
    L --> N[13 Matching]
    L --> O[14 Verification]
    
    M --> N
    O --> N

    L --> P[15 Communication]
    N --> P

    L --> Q[16 CRM]
    N --> Q

    H --> R[17 Subscription & Payment]

    J --> S[18 Administration]
    K --> S
    Q --> S
    R --> S

    I --> T[20 System Integration]
    J --> T
    K --> T
    M --> T
    N --> T
    P --> T
    Q --> T
    R --> T
    S --> T

    T --> U[21 QA & Security]
    U --> V[22 UAT]
    V --> W[23 DevOps & Deployment]
    W --> X[24 Production Go-Live]
    X --> Y[25 Hypercare]
    Y --> Z[26 Documentation & KT]
```

This gives you a **real project-management dependency model**, rather than simply a list of technical features.

## 6. One More Improvement I'd Make

For your project, I'd actually separate the Jira work into **four layers**:

```
PROJECT
                       │
        ┌──────────────┼──────────────┐
        │              │              │
    DELIVERY        PRODUCT       ENGINEERING
        │              │              │
   Planning       Requirements     Architecture
   Risks          UX/UI            Database
   Releases       User Stories     Backend
   Sprints        Acceptance       Frontend
                                  DevOps
                                  Security
                                  QA
```

Then your **Epics represent major deliverables**, while Stories and Tasks represent the actual implementation.

That will make reporting much easier:

-
Product Owner -> sees business progress

-
BA -> sees requirements progress

-
Architect -> sees architecture/design progress

-
Developers -> see implementation work

-
QA -> sees testing work

-
DevOps -> sees deployment work

-
Management -> sees milestones/releases

### Next step

Since you specifically want a **script that creates the Epics directly in Jira**, the next useful artifact is a **Python Jira REST API importer** that creates the 26 Epics above, plus Components, Versions/Milestones, labels, and dependency metadata, with --dry-run and --create modes.

I can also structure it so that after the Epics are created, a second script imports **Stories -> Tasks -> Subtasks** underneath them without creating duplicates.
