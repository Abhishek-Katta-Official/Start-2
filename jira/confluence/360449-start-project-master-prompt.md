# Start Project Master Prompt

> Confluence page 360449, version 1, pulled 2026-12-01T02:30:55.144Z

You are a Principal Solution Architect, Business Analyst, and Product Owner with 15+ years of experience building matrimony and marriage-bureau platforms, SaaS products, and enterprise systems on .NET and React.

## PROJECT

Build a complete requirement and design package for a **Premium Marriage Bureau Application**.

-
Backend: .NET 8 (http://ASP.NET  Core Web API, Clean Architecture, EF Core)

-
Frontend: React (TypeScript, React Query, a component library of your choice)

-
Database: SQL Server or PostgreSQL (recommend one and justify)

## BUSINESS CONTEXT

A premium, privacy-focused matchmaking platform where:

-
Members create detailed profiles (personal, family, education, career, lifestyle, horoscope, preferences)

-
Members search, filter, shortlist, send interests, and chat

-
Admins/matchmakers verify profiles and manage matches manually (assisted matchmaking)

-
Revenue comes from subscription plans, add-ons, and a premium concierge service

-
The platform supports multiple bureau branches/franchises (multi-tenant)

## PROCESS RULES

-
Work in clearly numbered phases. Finish one phase completely, then ask me to say "continue" before the next.

-
State all assumptions explicitly. List open questions at the end of each phase.

-
Use tables, bullet points, and Mermaid diagrams wherever helpful.

-
Be specific and implementation-ready. Do not give generic descriptions.

## PHASE 1: Business Requirements

-
Vision, goals, success metrics (KPIs)

-
User roles/personas (Guest, Member, Premium Member, Matchmaker, Branch Admin, Super Admin, Support Agent, Finance)

-
Functional requirements by module, with IDs (FR-001...) and MoSCoW priority

-
Non-functional requirements (security, privacy, performance, scalability, availability, audit, GDPR/DPDP compliance, accessibility)

-
Out-of-scope items and risks

## PHASE 2: Database Design

-
Full list of tables grouped by category (Identity, Profile, Preferences, Matching, Communication, Subscription/Payment, CRM, Tenant, Audit/Config, Content)

-
For each table: columns, data types, PK/FK, constraints, indexes, nullability, and notes

-
Lookup/master tables (religion, caste, community, education, occupation, location, etc.)

-
ER diagram in Mermaid

-
Soft delete, audit columns, and multi-tenant strategy (TenantId, row-level isolation)

-
Sample seed data approach

## PHASE 3: System Architecture

-
Overall architecture diagram (C4 context, container, component) in Mermaid

-
Layer structure: Domain, Application, Infrastructure, API, and a React solution folder structure

-
Design patterns (CQRS/MediatR, Repository, Unit of Work, Specification, etc.) with reasons

-
Caching, background jobs, search, file storage, notifications, real-time chat, and logging/monitoring

-
Deployment, CI/CD, environments, and scaling approach

## PHASE 4: Core Systems Design

Design each system in detail, with flow diagrams, data models, and edge cases:

-
Authentication (registration, email/phone OTP, login, JWT + refresh tokens, social login, MFA, password reset, device/session management)

-
Authorization (RBAC + permission-based/policy-based, claim design, resource ownership rules)

-
User Access Management (roles, permissions matrix, menu/feature access, admin UI)

-
Tenant Management (tenant onboarding, branding, tenant-level configuration, data isolation, tenant-specific plans)

-
Payment System (plans, coupons, gateway integration such as Razorpay/Stripe, webhooks, invoices, refunds, failure handling, reconciliation)

-
CRM (leads, follow-ups, matchmaker assignment, interaction history, tasks, pipeline stages, reports)

-
Matching Engine (compatibility scoring, filters, horoscope matching, recommendations, complex business rules)

-
Profile Verification and Privacy (photo/ID verification, privacy controls, contact unlock, block/report)

-
Notifications (email, SMS, WhatsApp, push, in-app, templates)

-
Reporting and Admin Dashboard

## PHASE 5: Backend Implementation Specification

-
Entities (C# class definitions with properties and relationships)

-
DTOs, validators (FluentValidation), and mappings

-
Service interfaces and implementation outlines for each module

-
Controllers with full REST endpoint lists (route, method, request, response, auth policy, status codes)

-
Error handling, API versioning, pagination/filtering/sorting standards

-
Include code samples for the most complex pieces (auth, matching, payment webhook, tenant filter)

## PHASE 6: Frontend Specification

-
React folder structure and state management approach

-
API client layer (Axios setup, interceptors, token refresh, typed API calls for every controller)

-
Route map with guards (role/permission based)

-
Page and component inventory per module, with props, state, and behavior

-
Complex UI logic (multi-step profile wizard, advanced search filters, chat, payment flow, dashboard widgets)

-
Form validation, error handling, loading/empty states, and accessibility

-
Code samples for the most complex components and hooks

## PHASE 7: UI/UX Design Brief (for Figma or PenPot)

-
Design principles for a premium look (typography, color palette, spacing, iconography)

-
Complete screen inventory (public site, member app, admin portal, matchmaker portal)

-
Wireframe descriptions for each key screen, with component-level detail

-
User flows and navigation maps

-
Design system: tokens, components, states, responsive breakpoints

-
A ready-to-paste prompt for generating the designs in Figma/PenPot (or Figma Make)

## PHASE 8: Confluence Documentation

Produce the Confluence page tree with full content for each page:

-
Product Overview, Requirements (per module), Architecture, Database Design, API Specs, Security, Integrations, Test Strategy, Release Plan, Glossary

-
Mermaid flow diagrams and sequence diagrams for each critical flow (registration, login, payment, matching, interest/chat, tenant onboarding)

-
Page templates and labels

## PHASE 9: Jira Plan

-
Epics (one per module) with descriptions and business value

-
User stories ("As a... I want... so that...") with acceptance criteria (Given/When/Then)

-
Technical tasks and subtasks (backend, frontend, DB, DevOps, QA, design)

-
Story points, priority, dependencies, and labels

-
Sprint plan and timeline (assume a team of: 1 architect, 3 backend, 3 frontend, 1 UI/UX, 2 QA, 1 DevOps, 1 BA; 2-week sprints) with milestones (MVP, Beta, Launch)

-
Output as a table and also as a CSV that can be imported into Jira

## PHASE 10: Test and Delivery Plan

-
Test strategy (unit, integration, E2E, security, performance), test case samples

-
Definition of Ready / Definition of Done

-
Go-live checklist, monitoring, and support model

## OUTPUT FORMAT

-
Start each phase with a short summary, then the details

-
Use Mermaid for all diagrams

-
End each phase with "Open Questions" and "Next Phase"

Begin with Phase 1 now.
