# 20. REPORTING

Source: "Start Project System Requirements Baseline — Modules 09 to 20", version 1.0, 05 December 2026. Read [00-platform-baseline.md](00-platform-baseline.md) first for the common rules and the project adaptations.

```text
20.1 PURPOSE

Reporting provides authorized operational, product, commercial and
management insights using read-only projections from module-owned data.
It owns report definitions, metrics, dashboard projections, report
executions, exports and schedules.

Reporting is not transactional source of truth. Payment owns payment
facts; Subscription owns entitlement/subscription state; Member owns
membership state; Profile owns profile completeness; Interest owns
interest lifecycle.

20.2 ARCHITECTURE

Start with reporting schema/materialized views populated from versioned
events and controlled read interfaces. Keep reporting load separate from
operational transactions as volume grows. Use event-driven projections
with replay/rebuild, source watermark, data freshness and schema
version. PostgreSQL reporting schema is sufficient initially; warehouse
later if justified.

20.3 REPORT CATEGORIES

Platform operations: - Tenant/branch counts and status. - Registrations
and member lifecycle. - Profile completion. - Verification
queue/outcomes. - Search and Matching activity. - Interest funnel and
mutual connections. - Chat usage and safety reports
(aggregate/restricted). - Notification delivery health.

Tenant/branch: - Leads and conversion. - Member onboarding. - Matchmaker
workload and tasks. - Candidate presentations. - Interest summaries. -
Subscription status and usage. - Branch activity and SLA.

Commercial: - Successful captured payments, refunds, net collections. -
Subscription renewals/churn. - Plan mix and promotion usage. - Payment
success/failure. - Invoice/tax summaries. Financial definitions must be
approved; CRM opportunity forecast is not collected revenue.

Product: - Registration funnel. - Profile completion funnel. -
Search-to-profile view. - Profile view-to-interest. - Interest
acceptance and mutual connection. - Chat activation. - Shortlist
usage. - Retention/cohort activity. - Feature adoption by entitlement.

Safety/trust: - Reports by category/severity. - Moderation queue
aging. - Restriction outcomes. - Verification appeals. Access to
identifiable safety data is highly restricted.

20.4 ENTITIES

ReportDefinition: Id, ReportCode, Name, Description, Category,
OwnerModule, SemanticModelReference, ParametersSchema,
AllowedDimensions, AllowedMeasures, ScopePolicy, Status (DRAFT,
PUBLISHED, RETIRED), Version, PublishedAtUtc.

DashboardDefinition: Id, DashboardCode, Name, AudienceRole, ScopeType,
WidgetDefinitions, Version, Status.

ReportingProjection: ProjectionName, SourceEventType, SchemaVersion,
LastProcessedEventId, LastProcessedAtUtc, Status, LagSeconds,
RebuildVersion.

ReportExecution: Id, ReportDefinitionId, RequestedByUserId,
TenantId/BranchId scope, ParametersSnapshot, Status (QUEUED, RUNNING,
COMPLETED, FAILED, CANCELLED), StartedAtUtc, CompletedAtUtc, RowCount,
DurationMs, ResultReference.

ReportExport: Id, ExecutionId, Format (CSV, XLSX, PDF where supported),
StorageObjectKey, Status, ExpiresAtUtc, DownloadedAtUtc,
DownloadedByUserId.

ScheduledReport: ReportDefinitionId, OwnerUserId, Schedule, TimeZoneId,
DeliveryChannel, RecipientAllowlist, Status, NextRunAtUtc.

MetricDefinition: MetricCode, Name, Description, Numerator, Denominator,
Grain, TimeWindow, Inclusion/exclusion rules, OwnerModule, Version,
EffectiveFromUtc.

DataQualityIssue: Projection, IssueType, Severity, DetectedAtUtc,
AffectedRange, ResolutionStatus, Owner.

ReportingAccessAudit: User, report, scope, export/download, timestamp,
purpose.

20.5 METRIC DICTIONARY

Every metric must specify: - Business meaning. -
Numerator/denominator. - Inclusion/exclusion rules. - Time basis
(created, occurred, settled, effective). - Timezone. - Grain
(member/tenant/branch/day/month). - Source of truth. - Refresh
frequency. - Late event handling. - Historical restatement policy.

Examples: - New registrations: Member records created in period,
excluding test/deleted records under policy. - Active members: Member
lifecycle status at period end, not merely logins. - Interest acceptance
rate: accepted eligible requests divided by explicitly defined eligible
cohort; state treatment of pending/expired/withdrawn. - Payment success
rate: verified successful attempts divided by eligible completed
attempts; report pending separately. - Net collections: captured
successful payments minus successful refunds with currency and
settlement basis. - Profile completion: Profile’s authoritative
completeness value. - Matchmaker workload: active assignments/open tasks
at defined snapshot time.

Never display ambiguous metric without definition.

20.6 DATA INGESTION

-   Consume versioned events through inbox.
-   Deduplicate event identity.
-   Handle out-of-order and late events.
-   Replay/rebuild projections.
-   Record watermark and last successful processing time.
-   Monitor lag/failures.
-   Minimize copied sensitive fields.
-   Use pseudonymous IDs where possible.
-   Apply tenant/branch scope to every query.
-   Maintain lineage from metric to source module.
-   Propagate deletion/anonymization according to retention policy.

20.7 PRIVACY AND EXPORT

-   Role/scope authorization for every report.
-   Tenant sees only tenant data; branch sees only branch data.
-   Sensitive fields excluded by default.
-   Suppress small cohorts where re-identification is possible.
-   No private notes, chat content, verification documents or exact
    location unless specifically justified and authorized.
-   Export permission is separate from view permission.
-   Short-lived download URLs; private encrypted object.
-   Reauthorize download.
-   Expire/delete exports by retention policy.
-   Audit every execution/export/download.
-   Scheduled reports re-check recipient permission at send time.
-   Do not email highly sensitive attachments by default; use
    authenticated portal.

20.8 REPORT BUILDER

MVP uses curated reports and safe filters, not arbitrary SQL or
user-defined joins. Approved dimensions may include date, tenant,
branch, plan, lifecycle status, source, profile completion band,
matchmaker, lead stage, interest status and verification status.

Measures must be approved MetricDefinitions. Validate combinations,
prevent injection, enforce row/time limits, show freshness and applied
filters.

20.9 APIS

Base: /api/v1/reporting GET /dashboards GET /dashboards/{code} GET
/reports GET /reports/{code} POST /reports/{code}/execute GET
/executions/{id} POST /executions/{id}/cancel POST
/executions/{id}/exports GET /exports/{id} POST /exports/{id}/download
GET /metrics/{code}/definition GET /data-freshness GET/POST
/scheduled-reports PUT/DELETE /scheduled-reports/{id} GET
/admin/projections POST /admin/projections/{name}/rebuild GET
/admin/data-quality GET /admin/access-audit

20.10 FRONTEND/PERMISSIONS

Platform dashboard: tenant/branch, member lifecycle, revenue,
subscriptions, product funnel, verification/safety operations and data
freshness. Tenant dashboard: branch performance, lead conversion,
onboarding, matchmaker workload, renewals and SLA. Branch dashboard:
enquiries, active members, follow-ups, task status and service outcomes.
Report explorer: curated catalogue, filters, metric definitions,
freshness, exports, schedules and history.

Permissions: REPORT.DASHBOARD.VIEW, REPORT.VIEW.PLATFORM,
REPORT.VIEW.TENANT, REPORT.VIEW.BRANCH, REPORT.EXECUTE, REPORT.EXPORT,
REPORT.SCHEDULE, REPORT.DEFINITION.VIEW, REPORT.DEFINITION.MANAGE,
REPORT.METRIC.MANAGE, REPORT.PROJECTION.VIEW, REPORT.PROJECTION.REBUILD,
REPORT.DATA_QUALITY.VIEW, REPORT.ACCESS_AUDIT.VIEW.

20.11 ACCEPTANCE/JIRA

RPT-001 metric definition includes numerator/denominator/source. RPT-002
tenant cannot view another tenant. RPT-003 branch scope enforced.
RPT-004 financial report uses Payment facts. RPT-005 subscription report
uses Subscription. RPT-006 profile completion uses Profile. RPT-007
duplicate events do not double-count. RPT-008 out-of-order events
handled. RPT-009 freshness displayed. RPT-010 rebuild repeatable.
RPT-011 timeout/row limits enforced. RPT-012 arbitrary SQL prohibited.
RPT-013 export uses same access rules. RPT-014 download
short-lived/audited. RPT-015 scheduled report rechecks permission.
RPT-016 sensitive fields masked/excluded. RPT-017 small cohort
safeguards. RPT-018 deletion/anonymization propagated. RPT-019 metric
version and filters retained. RPT-020 data quality observable.

Stories: RPT-01 reporting schema/inbox; RPT-02 projection framework;
RPT-03 metric catalogue; RPT-04 platform dashboard; RPT-05 tenant
dashboard; RPT-06 branch dashboard; RPT-07 CRM/matchmaker reports;
RPT-08 member/profile/search/interest funnel; RPT-09
Subscription/Payment reports; RPT-10 safety/verification summaries;
RPT-11 report execution; RPT-12 export; RPT-13 schedules; RPT-14
privacy/access; RPT-15 projection monitoring/rebuild; RPT-16
lineage/data quality; RPT-17 performance/isolation tests.
```
