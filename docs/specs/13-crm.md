# 13. CRM

Source: "Start Project System Requirements Baseline — Modules 09 to 20", version 1.0, 05 December 2026. Read [00-platform-baseline.md](00-platform-baseline.md) first for the common rules and the project adaptations.

```text
13.1 PURPOSE

CRM manages prospects, enquiries, sales opportunities, campaigns,
follow-ups and customer service cases for bureaus/platform sales. It can
hold prospect contact data before Member creation. After conversion,
Member/Identity are authoritative for membership/login; Subscription and
Payment are authoritative for plan/financial facts.

CRM must not become a second Profile or Member database.

13.2 LIFECYCLES

Lead pipeline (configurable stages with stable semantics): NEW ->
CONTACTED -> QUALIFIED -> CONSULTATION_SCHEDULED -> PROPOSAL_SENT ->
NEGOTIATION -> WON / LOST / DISQUALIFIED.

Customer lifecycle is separate: CONVERTED -> ONBOARDING ->
ACTIVE_CUSTOMER -> RENEWAL_DUE -> RETAINED / CHURNED.

Do not combine sales pipeline and customer service lifecycle into one
status.

13.3 ENTITIES

Lead: Id, TenantId, BranchId, LeadNumber, FirstName, LastName, Email,
Phone, CountryCode, PreferredContactChannel, EnquiryType, Source
(WEBSITE, PHONE, WALK_IN, REFERRAL, CAMPAIGN, PARTNER, OTHER), Status,
AssignedOwnerUserId, ConsentToContact, ConsentCapturedAtUtc,
ConsentSource, CreatedAtUtc, LastContactedAtUtc, ConvertedMemberId,
DuplicateOfLeadId, RowVersion.

LeadContact: Id, LeadId, ContactType, ProtectedValue, IsPrimary,
IsVerified, ConsentStatus. Mask in list views.

LeadActivity: Id, LeadId, ActivityType (CALL, EMAIL, SMS, MEETING, NOTE,
TASK, STATUS_CHANGE), ActorUserId, OccurredAtUtc, OutcomeCode, Summary,
NextActionAtUtc.

LeadAssignmentHistory: LeadId, FromUserId, ToUserId, AssignedByUserId,
Reason, AssignedAtUtc.

Opportunity: Id, LeadId, TenantId, BranchId, OpportunityNumber,
ServiceType, EstimatedValueMinorUnits, Currency, Stage, Probability,
ExpectedCloseDate, OwnerUserId, Status (OPEN, WON, LOST, CANCELLED),
WonAtUtc, LostReasonCode.

Pipeline/PipelineStage: TenantId, PipelineId, StageCode, Name,
DisplayOrder, StageType, RequiredFields, IsTerminal, IsActive, Version.

Campaign: Id, TenantId, Name, Channel, StartAtUtc, EndAtUtc,
BudgetMinorUnits, TargetSegmentDefinition (approved schema), Status
(DRAFT, SCHEDULED, ACTIVE, PAUSED, COMPLETED).

CampaignTouch: CampaignId, LeadId, TouchType, OccurredAtUtc, Outcome.

CustomerCase: Id, TenantId, BranchId, MemberId or LeadId, CaseNumber,
CaseType, Priority, Status, AssignedToUserId, Description,
ResolutionCode, OpenedAtUtc, DueAtUtc, ClosedAtUtc.

CRMTask: Id, LeadId/OpportunityId/CustomerCaseId, AssignedToUserId,
TaskType, DueAtUtc, Status, Outcome.

CRMConsent: Subject reference, purpose, channel, source, timestamp,
proof reference. PrivacySafety remains central consent authority.

CRMImportJob: Source, mapping version, row counts, errors reference,
status, actor and timestamps.

13.4 BUSINESS RULES

-   Normalize phone/email for duplicate detection.
-   Detect possible duplicates; do not auto-merge uncertain people.
-   Branch/tenant scope applies to every lead, activity, opportunity and
    case.
-   Contact attempts must respect channel consent, opt-out, suppression
    and quiet hours.
-   Lead disqualification requires reason code.
-   Lead conversion creates/links Member through Member contract and is
    idempotent.
-   Conversion retries must not create multiple Member records.
-   Do not copy prospect fields into Profile without member confirmation
    and field mapping.
-   WON triggers Subscription/Payment workflow; CRM does not mark money
    collected.
-   Forecast probability/estimated value is not accounting revenue.
-   Campaign audience uses approved fields and consent; recheck consent
    immediately before delivery.
-   Customer cases have category, priority, owner, SLA and resolution
    outcome.
-   Safety reports route to PrivacySafety, not ordinary CRM notes.
-   Payment disputes reference Payment case/transaction; CRM cannot edit
    payment facts.

13.5 APIS

Base: /api/v1/crm POST/GET /leads; GET/PUT /leads/{id} POST
/leads/{id}/assign; /qualify; /disqualify; /convert GET/POST
/leads/{id}/activities POST/GET /opportunities; PUT /opportunities/{id}
POST /opportunities/{id}/stage; /won; /lost POST/GET /campaigns; PUT
/campaigns/{id} POST /campaigns/{id}/schedule; /pause; /launch GET
/campaigns/{id}/results POST/GET /cases; PUT /cases/{id}; POST
/cases/{id}/assign; /resolve POST/GET /tasks; PUT /tasks/{id}; POST
/tasks/{id}/complete POST /imports; GET /imports/{id} GET/PUT /pipelines
GET /audit

13.6 FRONTEND/PERMISSIONS

CRM dashboard: funnel, new enquiries, assigned/overdue follow-ups,
opportunity pipeline, conversion and branch workload.

Lead detail: masked contact, consent, activity, next action, owner,
duplicate warnings, conversion action.

Campaign: audience preview, suppression count, consent validation,
schedule/pause, delivery summary.

Permissions: CRM.LEAD.CREATE, CRM.LEAD.VIEW, CRM.LEAD.UPDATE,
CRM.LEAD.ASSIGN, CRM.LEAD.CONVERT, CRM.LEAD.DISQUALIFY,
CRM.CONTACT.VIEW, CRM.CONTACT.EXPORT, CRM.ACTIVITY.CREATE,
CRM.OPPORTUNITY.MANAGE, CRM.CAMPAIGN.MANAGE, CRM.CAMPAIGN.LAUNCH,
CRM.CASE.MANAGE, CRM.TASK.MANAGE, CRM.IMPORT, CRM.PIPELINE.CONFIGURE,
CRM.REPORT.VIEW, CRM.AUDIT.VIEW.

13.7 ACCEPTANCE/JIRA

CRM-001 valid lead created. CRM-002 normalized duplicate warning.
CRM-003 uncertain duplicate not auto-merged. CRM-004 assignment audited.
CRM-005 branch scope enforced. CRM-006 opted-out lead suppressed.
CRM-007 consent checked immediately before campaign. CRM-008 conversion
creates at most one Member. CRM-009 conversion retry safe. CRM-010
Profile not populated without confirmation. CRM-011 opportunity
transition validates required fields. CRM-012 WON triggers
Subscription/Payment contract. CRM-013 forecast not counted as revenue.
CRM-014 LOST requires reason. CRM-015 case SLA works. CRM-016 safety
reports route to PrivacySafety. CRM-017 import validates and secures
errors. CRM-018 export permissioned/audited. CRM-019 tenant isolation
enforced.

Stories: CRM-01 leads; CRM-02 deduplication; CRM-03 assignment/activity;
CRM-04 consent; CRM-05 conversion; CRM-06 pipeline/opportunities; CRM-07
campaigns; CRM-08 communication integration; CRM-09 tasks; CRM-10
service cases; CRM-11 import/export; CRM-12 dashboards; CRM-13
permissions/audit; CRM-14 integration/security tests.
```
