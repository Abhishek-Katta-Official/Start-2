# CRM brick: gaps

This file compares "13. CRM" ([docs/specs/13-crm.md](../specs/13-crm.md), part of "Start Project System Requirements Baseline — Modules 09 to 20" v1.0) with the code in `src/Bricks/13.Crm`. The spec's stories are CRM-01 to CRM-14 and its acceptance criteria CRM-001 to CRM-019. Today the brick is the generated scaffold only: no spec story is built.

Last reviewed: 2026-12-05.

## Decisions taken

| # | Decision | What the code does (or must do) |
|---|----------|--------------------|
| 1 | Stack | The spec targets .NET 8, PostgreSQL and React web. The project uses .NET 10, EF Core on SQL Server and Expo portals (CLAUDE.md wins, see [00-platform-baseline.md](../specs/00-platform-baseline.md) "Project adaptations"). |
| 2 | Routes | The spec uses `/api/v1/crm/...`. The project has no versioned routes, so the endpoints live under `/api/crm/...` (`CrmEndpoints.MapGroup("/api/crm")`). The scaffold maps the lead list directly on `/api/crm`; spec routes should become `/api/crm/leads`, `/api/crm/opportunities`, `/api/crm/campaigns`, `/api/crm/cases`, `/api/crm/tasks`, `/api/crm/imports`, `/api/crm/pipelines`, `/api/crm/audit`. |
| 3 | Error codes | Business failures should use `BusinessRuleException` with `crm.<reason>` codes (`crm.disqualify_reason_required`, `crm.lost_reason_required`, `crm.concurrent_change`), not upper-case spec names. None exist yet. |
| 4 | Vendors | Calls, SMS, email and WhatsApp for contact attempts and campaigns must go through `INotificationDispatcher` / `INotificationChannel`; imports and error files through `IFileStorage`; scheduled campaigns and SLA checks through `IBackgroundJobScheduler`. None are used yet. |
| 5 | Lifecycle naming | `REQUIREMENTS.md` section 8 still shows the older Confluence state machine (`New -> Contacted -> Qualified -> ProfileCreated -> SubscriptionOffered -> Subscribed -> Active -> Converted`), which merges the sales pipeline and the customer lifecycle. The spec (13.2) forbids that; the spec's two lifecycles should replace it in `jira/plan/brickRequirements.json`. |
| 6 | Cross-brick data | CRM must not read Member, Profile, Subscription or Payment tables. Conversion, consent, plan offers and payment references need SharedKernel contracts implemented by the owning bricks (see "Dependencies on other bricks"). |

## What exists today

| Area | Status | Evidence |
|------|--------|----------|
| Seven projects, host wiring | Done | `src/Bricks/13.Crm/*` (Domain, Models, DTOs, BusinessLogicServices, Infrastructure, Api, Mcp); `src/Host/Matrimony.Api/Composition/BrickServiceRegistration.cs:42`, `BrickEndpointMapping.cs:42`; `src/Host/Matrimony.Mcp/Composition/BrickServiceRegistration.cs:40`, `BrickToolRegistration.cs:40`. |
| DbContext and migration | Partial | `Matrimony.Crm.Infrastructure/Persistence/CrmDbContext.cs` (schema `crm`, one `DbSet<CrmLead>`), migration `20261130185611_InitialCreate` (table `crm.CrmLeads` with `Status`, `TenantId`, audit columns). The schema is shared with Matchmaker (see risks). |
| Lead entity | Partial (placeholder) | `Matrimony.Crm.Domain/Entities/CrmLead.cs`: only `TenantId` and `Status` (`Pending`/`Active`/`Archived`, `Enums/CrmLeadStatus.cs`). Derives from `AuditableEntity`, implements `ITenantScoped`, status stored as string (`CrmLeadConfiguration.cs`). No name, contact, source, owner, branch, consent or spec statuses. |
| Service, mapper, repository | Partial (placeholder) | `Services/CrmLeadService.cs` (create empty lead, find, list, statistics), `Mappers/CrmLeadMapper.cs`, `Repositories/CrmLeadRepository.cs`. |
| REST endpoints | Partial (placeholder) | `Matrimony.Crm.Api/Endpoints/CrmEndpoints.cs`: `GET /api/crm`, `GET /api/crm/{id}`, `POST /api/crm` (no body), `GET /api/crm/statistics`. No authorization. |
| MCP tools | Partial (placeholder) | `Matrimony.Crm.Mcp/Tools/CrmTools.cs`: `crm_list`, `crm_find`, `crm_create`, `crm_calculate_statistics`. |
| Permissions | Partial (wrong codes) | `src/Bricks/01.Identity/Matrimony.Identity.Domain/Catalogue/PermissionCatalogue.cs:143-144` seeds `CRM.FOLLOWUP.CREATE` and `CRM.NOTE.CREATE` (granted to matchmakers in `RoleCatalogue.cs:52`). None of the 18 spec permissions exist and no endpoint checks any CRM permission. |
| api-client | Partial | `packages/api-client/src/types/BrickRoute.ts` has `'crm'`; only the generic `createBrickClient` / `useBrickStatistics` statistics call. No `crmApi`, no types, no query keys. |
| Portal screens | Partial (placeholder) | `apps/data-entry-portal/src/app/leads.tsx` shows two `BrickStatisticsCard`s (CRM and Matchmaker counts); it is not in `apps/data-entry-portal/src/constants/navigationItems.ts`. `apps/data-entry-portal/src/mappers/workspaceMapper.ts:20` shows a static "Follow-ups due —" tile. Nothing in the Public Portal (enquiry form) or Metadata Portal (sources, stages). |
| Unit tests | Missing | No `tests/Matrimony.Crm.Tests` project. |

## Coverage by spec section

### 13.2 Lifecycles

| Item | Status | Note |
|------|--------|------|
| Lead pipeline NEW → CONTACTED → QUALIFIED → CONSULTATION_SCHEDULED → PROPOSAL_SENT → NEGOTIATION → WON / LOST / DISQUALIFIED | Missing | `CrmLeadStatus` has `Pending`, `Active`, `Archived`; no transitions or rules. |
| Configurable stages with stable semantics | Missing | No `Pipeline` / `PipelineStage`. |
| Customer lifecycle CONVERTED → ONBOARDING → ACTIVE_CUSTOMER → RENEWAL_DUE → RETAINED / CHURNED, separate from pipeline | Missing | |

### 13.3 Entities

| Entity | Status | Note |
|--------|--------|------|
| Lead | Partial | `CrmLead.cs` has `Id`, `TenantId`, `Status` and audit fields only. Missing `BranchId`, `LeadNumber`, names, email, phone, country code, preferred channel, enquiry type, `Source`, `AssignedOwnerUserId`, consent fields, `LastContactedAtUtc`, `ConvertedMemberId`, `DuplicateOfLeadId`, `RowVersion`. |
| LeadContact (protected value, masked in lists) | Missing | |
| LeadActivity | Missing | |
| LeadAssignmentHistory | Missing | |
| Opportunity | Missing | |
| Pipeline / PipelineStage | Missing | |
| Campaign, CampaignTouch | Missing | |
| CustomerCase | Missing | |
| CRMTask | Missing | |
| CRMConsent | Missing | |
| CRMImportJob | Missing | |
| Outbox (LeadCreated, LeadQualified, LeadConverted, OpportunityWon, OpportunityLost, CustomerCaseOpened, CustomerCaseResolved) | Missing | No `CrmOutboxMessages`, no event subscriber contract. |

### 13.4 Business rules

| Rule | Status |
|------|--------|
| Normalize phone/email for duplicate detection | Missing |
| Detect possible duplicates, never auto-merge uncertain people | Missing |
| Branch/tenant scope on every lead, activity, opportunity, case | Missing (tenant filter only through `ITenantScoped`, and `PlatformTenantContext` is still a placeholder; no `BranchId`, no `IStaffScopeReader` check) |
| Contact attempts respect channel consent, opt-out, suppression, quiet hours | Missing |
| Disqualification requires reason code | Missing |
| Conversion creates/links Member through Member contract, idempotent, retries never create duplicates | Missing (no SharedKernel contract) |
| No copying prospect fields into Profile without confirmation and field mapping | Missing (nothing copies today, but there is no confirmation flow either) |
| WON triggers Subscription/Payment workflow; CRM never marks money collected | Missing |
| Forecast probability/value is not revenue | Missing |
| Campaign audience uses approved fields and consent; recheck consent immediately before delivery | Missing |
| Cases have category, priority, owner, SLA, resolution | Missing |
| Safety reports route to PrivacySafety | Missing |
| Payment disputes reference Payment; CRM cannot edit payment facts | Missing |

### 13.5 APIs

Every spec endpoint is Missing. The only routes are the scaffold ones on `/api/crm` (list, find, empty create, statistics). Missing: leads CRUD, `assign`, `qualify`, `disqualify`, `convert`, lead activities, opportunities (`stage`, `won`, `lost`), campaigns (`schedule`, `pause`, `launch`, `results`), cases (`assign`, `resolve`), tasks (`complete`), imports, pipelines, audit.

### 13.6 Frontend and permissions

| Item | Status |
|------|--------|
| CRM dashboard (funnel, new enquiries, assigned/overdue follow-ups, pipeline, conversion, branch workload) | Missing (placeholder count cards in `apps/data-entry-portal/src/app/leads.tsx`) |
| Lead detail (masked contact, consent, activity, next action, owner, duplicate warnings, convert) | Missing |
| Campaign screen (audience preview, suppression count, consent validation, schedule/pause, delivery summary) | Missing |
| Public Portal enquiry form (REQUIREMENTS.md section 3) | Missing |
| Metadata Portal lead sources and stages (REQUIREMENTS.md section 3) | Missing |
| 18 permissions `CRM.LEAD.*`, `CRM.CONTACT.*`, `CRM.ACTIVITY.CREATE`, `CRM.OPPORTUNITY.MANAGE`, `CRM.CAMPAIGN.*`, `CRM.CASE.MANAGE`, `CRM.TASK.MANAGE`, `CRM.IMPORT`, `CRM.PIPELINE.CONFIGURE`, `CRM.REPORT.VIEW`, `CRM.AUDIT.VIEW` | Missing (Identity seeds only the non-spec `CRM.FOLLOWUP.CREATE`, `CRM.NOTE.CREATE`) |

### 13.7 Acceptance criteria

| ID | Criterion | Status |
|----|-----------|--------|
| CRM-001 | Valid lead created | Missing (`POST /api/crm` creates an empty record with no validation) |
| CRM-002 | Normalized duplicate warning | Missing |
| CRM-003 | Uncertain duplicate not auto-merged | Missing |
| CRM-004 | Assignment audited | Missing |
| CRM-005 | Branch scope enforced | Missing |
| CRM-006 | Opted-out lead suppressed | Missing |
| CRM-007 | Consent checked immediately before campaign | Missing |
| CRM-008 | Conversion creates at most one Member | Missing |
| CRM-009 | Conversion retry safe | Missing |
| CRM-010 | Profile not populated without confirmation | Missing |
| CRM-011 | Opportunity transition validates required fields | Missing |
| CRM-012 | WON triggers Subscription/Payment contract | Missing |
| CRM-013 | Forecast not counted as revenue | Missing |
| CRM-014 | LOST requires reason | Missing |
| CRM-015 | Case SLA works | Missing |
| CRM-016 | Safety reports route to PrivacySafety | Missing |
| CRM-017 | Import validates and secures errors | Missing |
| CRM-018 | Export permissioned and audited | Missing |
| CRM-019 | Tenant isolation enforced | Partial (`CrmLead : ITenantScoped` gets the global tenant query filter from `MatrimonyDbContext`, but tenant resolution is a placeholder (JP7-06) and the endpoints are anonymous) |

## Gaps

### P0: foundations and the lead workflow (MVP: leads, sources, assignment, follow-ups, notes, pipeline)

| Area | Status | Gap | Story / acceptance |
|------|--------|-----|-------|
| Endpoint authorization | Missing | All `/api/crm` endpoints and MCP tools are anonymous; anyone can list leads and create records. Add `CRM.*` permissions to the Identity catalogue (Identity's change) and protect every endpoint with `AuthorizationPolicies.Permission(...)` plus a branch/tenant scope check through `IStaffScopeReader`. | CRM-13, CRM-005, CRM-019 |
| Lead model | Partial | Replace the placeholder `CrmLead` with the spec's Lead (number sequence, names, normalized phone/email, source, enquiry type, preferred channel, owner, branch, consent capture, last contacted, converted member, duplicate-of, `RowVersion`), `LeadContact` (protected value, masked in lists, revealed only with `CRM.CONTACT.VIEW`) and request DTOs with validation. Backfill or drop the existing empty `CrmLeads` rows. | CRM-01, CRM-001 |
| Lead pipeline rules | Missing | `Domain/Rules` lead state machine NEW..WON/LOST/DISQUALIFIED, disqualify requires reason code, `qualify`/`disqualify` endpoints, `crm.*` error codes, `If-Match` concurrency. | CRM-01, CRM-06 |
| Duplicate detection | Missing | Normalize phone (country code) and email, warn on create/update with candidate list, never auto-merge; explicit `DuplicateOfLeadId` link by staff. | CRM-02, CRM-002, CRM-003 |
| Assignment and activity | Missing | `assign` endpoint with `LeadAssignmentHistory` (from, to, by, reason), `LeadActivity` timeline (call, email, SMS, meeting, note, task, status change) with next action; overdue follow-ups first on the dashboard (REQUIREMENTS acceptance). | CRM-03, CRM-004 |
| CRM tasks | Missing | `CrmTask` linked to lead/opportunity/case with due date, status, outcome, `complete`; overdue query. | CRM-09 |
| Outbox and audit | Missing | `CrmOutboxMessages` written in the same save for LeadCreated, LeadQualified, LeadConverted, etc., dispatched to a SharedKernel `ICrmEventSubscriber`; `GET /api/crm/audit` with `CRM.AUDIT.VIEW`. No contact values in events or logs. | CRM-13 |
| Data Entry Portal leads | Missing | Real Leads list (masked contacts, filters by stage/owner/branch), lead detail with activity, next action, duplicate warnings and assignment; add `/leads` to navigation; replace the static "Follow-ups due" tile. `crmApi`, `crmKeys`, types and hooks in `@matrimony/api-client`. | CRM-12, US-13-01 |
| Unit tests | Missing | Create `tests/Matrimony.Crm.Tests` for every domain rule (transitions, reasons, normalization, duplicate scoring, assignment). | CRM-14 |

### P1: conversion, consent, opportunities and cases

| Area | Status | Gap | Story / acceptance |
|------|--------|-----|-------|
| Conversion | Missing | `POST /api/crm/leads/{id}/convert` with an idempotency key, through a new SharedKernel contract implemented by Member (create or link member account, return the existing one on retry). Store `ConvertedMemberId`; start the customer lifecycle. Never copy fields into Profile; offer a member-confirmed mapping instead. | CRM-05, CRM-008, CRM-009, CRM-010 |
| Customer lifecycle | Missing | Separate `CustomerLifecycleStatus` (CONVERTED..RETAINED/CHURNED), driven by Subscription events (SubscriptionActivated, renewal due, expired) through SharedKernel subscriber contracts. | CRM-05 |
| Consent and suppression | Missing | `CrmConsent` evidence (purpose, channel, source, proof) for prospects; for members read PrivacySafety's consent. Block contact attempts on opt-out, suppression and quiet hours. | CRM-04, CRM-006 |
| Pipelines and opportunities | Missing | Configurable `Pipeline`/`PipelineStage` per tenant (stage type, required fields, terminal, version) with `CRM.PIPELINE.CONFIGURE`; `Opportunity` with `stage`, `won`, `lost` (reason required); WON raises OpportunityWon for Subscription/Payment, CRM never marks money collected; forecast shown apart from revenue. Metadata Portal screen for sources and stages. | CRM-06, CRM-011, CRM-012, CRM-013, CRM-014, US-13-02 |
| Customer cases | Missing | `CustomerCase` (member or lead, category, priority, owner, due date from SLA, resolution), `assign`, `resolve`, SLA breach job; safety reports handed to PrivacySafety; payment disputes reference a Payment id only. | CRM-10, CRM-015, CRM-016 |
| Communication integration | Missing | Log calls/SMS/email/WhatsApp attempts through `INotificationDispatcher`, consent rechecked at send time. | CRM-08 |
| Public enquiry form | Missing | Anonymous, rate-limited enquiry endpoint with consent capture for the assisted path (Public Portal). | CRM-01 |

### P2: campaigns, import/export and reporting

| Area | Status | Gap | Story / acceptance |
|------|--------|-----|-------|
| Campaigns | Missing | `Campaign` (DRAFT..COMPLETED) and `CampaignTouch`; approved-field audience definition, preview with suppression count, `schedule`/`pause`/`launch`/`results`, consent rechecked immediately before each delivery (background job). | CRM-07, CRM-007 |
| Import | Missing | `CrmImportJob` with mapping version, row validation, duplicate check, error file in private storage (`IFileStorage`), `CRM.IMPORT`. | CRM-11, CRM-017 |
| Export | Missing | Contact export gated by `CRM.CONTACT.EXPORT` and audited. | CRM-11, CRM-018 |
| Dashboards | Missing | Funnel, new enquiries, overdue follow-ups, pipeline, conversion and branch workload with `CRM.REPORT.VIEW`; feed Reporting through events. | CRM-12 |
| Journey extras | Missing | JP5/JP6 ask for `POST /api/crm/meetings` and `POST /api/crm/discussions` (family discussion notes, JP6-01). The spec puts meetings and notes under `LeadActivity`; decide whether member-level discussions belong to CRM or Matchmaker before building. | JP6-01 |
| Tenant isolation | Partial | Waits for tenant resolution (`PlatformTenantContext` placeholder, JP7-06). | CRM-019 |
| Security and integration tests | Missing | API-level authorization, branch-scope, idempotent conversion and tenant-isolation tests. | CRM-14 |

## Dependencies on other bricks

| Brick | Needed contract (SharedKernel) | Exists? |
|-------|--------------------------------|---------|
| 01 Identity | `CRM.*` permissions in `PermissionCatalogue` and role grants; staff scope through `IStaffScopeReader` | Scope reader yes; spec permissions no |
| 02 Member | Idempotent "create or link member from lead" contract returning the member user id | No |
| 03 Profile | Member-confirmed prefill of mapped fields (optional) | No |
| 10 Tenant / 11 Branch | Tenant resolution (JP7-06); branch existence through `IBranchDirectory` | Directory yes; tenant resolution no |
| 14 Subscription / 15 Payment | Event or command contract for OpportunityWon → plan offer; subscription events for the customer lifecycle; payment reference lookup for disputes | No |
| 17 PrivacySafety | Channel consent, opt-out and suppression reader; safety report hand-off | Only `IMemberConsentReader` (members, not prospects) and `IMemberBlockReader` |
| 18 Notification | Quiet hours and suppression decisions; delivery receipts | Only the `INotificationDispatcher` socket |
| 20 Reporting | Consumes CRM events | No |

## Risks and contradictions in the current code

1. **Anonymous access.** `CrmEndpoints.cs` has no `RequireAuthorization` and the API host sets no fallback policy (`ApplicationPipeline.cs` only calls `UseAuthorization`), so `GET /api/crm` and `POST /api/crm` are open to anyone. The MCP tools are unauthenticated too.
2. **Shared schema with Matchmaker.** `MatchmakerDbContext.SchemaName` is also `"crm"` (`src/Bricks/12.Matchmaker/Matrimony.Matchmaker.Infrastructure/Persistence/MatchmakerDbContext.cs:11`), and `jira/plan/brickRequirements.json` lists Matchmaker tables under `crm.*`. Migration history tables are separate (`__CrmDbContextMigrations`, `__MatchmakerDbContextMigrations`), so it works today, but it breaks "one schema per brick" and risks table-name collisions (for example both bricks want task and follow-up tables).
3. **Lifecycle contradiction.** REQUIREMENTS.md's state machine merges sales and customer statuses, which spec 13.2 forbids; the placeholder `Pending/Active/Archived` statuses match neither, and `/api/crm/statistics` reports "active/archived" counts that have no business meaning.
4. **Permission drift.** Identity seeds `CRM.FOLLOWUP.CREATE` and `CRM.NOTE.CREATE`, which are not in the spec's list; decide whether to map them to `CRM.ACTIVITY.CREATE` before roles are granted the spec codes.
5. **No branch on leads.** Without `BranchId`, branch scope (CRM-005) cannot be enforced, and existing rows will need a backfill rule when the column is added.

## Suggested implementation order

1. **Phase 1 (P0 foundation):** spec permissions in Identity, authorization on every route, move CRM tables away from the shared schema decision (or record it), new Lead/LeadContact model with branch and masking, lead state machine, assignment history, activities and tasks, outbox, unit tests. Data Entry Portal leads list and detail. (CRM-01, CRM-02, CRM-03, CRM-09, CRM-13; CRM-001..CRM-005, CRM-019)
2. **Phase 2 (P1):** consent evidence and suppression, conversion through a Member contract with idempotency, customer lifecycle, pipelines and opportunities with WON/LOST rules, customer cases with SLA, communication logging, Public Portal enquiry form, Metadata Portal stages and sources. (CRM-04, CRM-05, CRM-06, CRM-08, CRM-10; CRM-006, CRM-008..CRM-016)
3. **Phase 3 (P2):** campaigns with send-time consent checks, import and export, dashboards and Reporting feed, security and integration tests. (CRM-07, CRM-11, CRM-12, CRM-14; CRM-007, CRM-017, CRM-018)
