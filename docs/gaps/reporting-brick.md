# Reporting brick: gaps

This file compares "20. Reporting" ([docs/specs/20-reporting.md](../specs/20-reporting.md), stories RPT-01 to RPT-17, acceptance RPT-001 to RPT-020) and the brick's `REQUIREMENTS.md` with the code in `src/Bricks/20.Reporting`.

Last reviewed: 2026-12-05.

Overall coverage: about 3%. The brick is still the generated scaffold. Every spec section is Missing; the existing pieces are Partial at best. 0 of 20 acceptance criteria are met; of the 17 stories only RPT-01 is started (scaffold). There is no `tests/Matrimony.Reporting.Tests`.

## Decisions taken

| # | Decision | What the code should do |
|---|----------|-------------------------|
| 1 | SQL Server replaces PostgreSQL | Schema `analytics`; materialized views become projection tables. |
| 2 | Routes | `/api/reporting/...` instead of `/api/v1/reporting`. |
| 3 | Error codes | `reporting.<reason>` through `BusinessRuleException`. |
| 4 | Portals | Platform dashboards in the Metadata Portal; tenant and branch dashboards in the Data Entry Portal; nothing in the Public Portal. |
| 5 | Vendors | Exports through `IFileStorage`, schedules through `IBackgroundJobScheduler`, delivery through `INotificationDispatcher`. |
| 6 | Ingestion | Through the SharedKernel event subscribers, never another brick's tables or the `/statistics` endpoints. |
| 7 | Status values | Replace the scaffold `Pending/Active/Archived` with `Draft/Published/Retired`. |

## What exists today

- Projects and wiring: `src/Bricks/20.Reporting/*`, registered in the hosts' `Composition/` classes; route listed in `packages/api-client/src/types/BrickRoute.ts`.
- Database: `ReportingDbContext.cs` on schema `analytics`, migration `20261130185638_InitialCreate`.
- Entity: `Domain/Entities/ReportDefinition.cs` (Status only).
- Endpoints: `Api/Endpoints/ReportingEndpoints.cs` with list, find, create and statistics.
- MCP tools: `Mcp/Tools/ReportingTools.cs`.
- Outside the brick: `BrickStatisticsCard` and `useBrickStatistics` show raw counts. The Metadata Portal Overview (`apps/metadata-portal/src/app/index.tsx`, `hooks/useOverview.ts`) does not use Reporting.

## Coverage by spec section

| Section | Status |
|---------|--------|
| 20.2 Architecture | Missing |
| 20.3 Report categories | Missing |
| 20.4 Entities | Partial: `ReportDefinition` placeholder only; the other 8 entities are missing |
| 20.5 Metric dictionary | Missing |
| 20.6 Data ingestion | Missing |
| 20.7 Privacy and export | Missing |
| 20.8 Report builder | Missing |
| 20.9 APIs | Partial: 4 scaffold routes; none of the 19 spec routes |
| 20.10 Frontend and permissions | Missing |

## Risky contradictions

- `ReportingEndpoints.cs` protects no route, including `POST /api/reporting`, and the API host has no fallback authorization policy. Anyone can read and write.
- The scaffold create endpoint and the `reporting_create` MCP tool let anyone write into what should be a read-only brick.
- `GET /statistics` is anonymous in most bricks (for example `PaymentEndpoints.cs` and `MemberEndpoints.cs`), so platform-wide counts are public.
- The Metadata Portal Overview counts full list responses on the client (`apps/metadata-portal/src/mappers/overviewMapper.ts`); its numbers have no metric definition, scope or freshness.
- Status values differ from the spec (`Pending/Active/Archived` against `Draft/Published/Retired`).

## P0 gaps

| Gap | Story / acceptance |
|-----|--------------------|
| Authorization on every route; remove the scaffold create route and tool | RPT-14, RPT-002, RPT-003 |
| `REPORT.*` permission catalogue (14 codes) in Identity | RPT-14 |
| Tenant and branch scope through `IStaffScopeReader` (also waits for JP7-06) | RPT-002, RPT-003 |
| `ReportingInboxMessage` and `ReportingProjection` tables with watermark | RPT-01, RPT-007 |
| Idempotent projectors on the Member, Profile, Preferences, Interest and Shortlist subscribers | RPT-02, RPT-007, RPT-008 |
| Immutable, versioned `MetricDefinition`, seeding the 7 example metrics | RPT-03, RPT-001, RPT-019 |
| Full `ReportDefinition` with the spec fields and versioning | RPT-01 |
| `ReportExecution` with validated filters, no SQL text, row and time limits | RPT-11, RPT-011, RPT-012 |
| Sensitive-field exclusion and small-cohort suppression | RPT-016, RPT-017 |
| `ReportingAccessAudit` | RPT-14 |

## P1 gaps

| Gap | Story / acceptance |
|-----|--------------------|
| Platform dashboard; rewire the Metadata Portal Overview to it | RPT-04 |
| Member, profile and interest funnel | RPT-08 |
| Data freshness endpoint and display | RPT-009 |
| Projection monitoring and repeatable rebuild | RPT-15, RPT-010 |
| Deletion and anonymisation propagation | RPT-018 |
| Subscription and Payment reports (blocked by those bricks) | RPT-09, RPT-004, RPT-005 |
| Tenant and branch dashboards | RPT-05, RPT-06 |
| Exports through `IFileStorage` with short-lived, re-authorised downloads | RPT-12, RPT-013, RPT-014 |
| Typed `reportingApi` and a report explorer | RPT-04 |
| Unit tests | RPT-17 |

## P2 gaps

| Gap | Story / acceptance |
|-----|--------------------|
| Schedules with a permission re-check at send time | RPT-13, RPT-015 |
| CRM and matchmaker reports | RPT-07 |
| Safety and verification summaries | RPT-10 |
| Chat and notification health reports | RPT-10 |
| Lineage and data quality | RPT-16, RPT-020 |
| Metric definition endpoint, cancel execution | RPT-11 |
| Outbound events (ProjectionUpdated and the others) | RPT-02 |
| Real MCP tools to replace the scaffold ones | RPT-11 |
| Performance and isolation tests | RPT-17 |

## Dependencies

- Identity: the `REPORT.*` permissions.
- Member, Profile, Preferences, Interest, Shortlist: events are usable now, but the envelopes have no SchemaVersion, TenantId or CorrelationId.
- Payment, Subscription, Crm, Matchmaker, Verification, PrivacySafety, Chat, Notification, Tenant, Branch: still scaffolds with no outbox; this blocks RPT-05..07, RPT-09, RPT-10 and RPT-004/005.
- Search and Matching: publish no view or search events.
- Admin: no approval step for financial metric definitions.

## Suggested implementation order

1. Security: permissions, authorization on every route, remove the scaffold write path, replace the entity.
2. Inbox, projections and freshness.
3. Metric catalogue.
4. Curated execution with scope, limits, suppression and audit.
5. Platform dashboard and funnel; rewire the Overview.
6. Monitoring, rebuild and deletion handling.
7. Exports.
8. Tenant and branch dashboards.
9. Commercial, CRM and safety reports as the owning bricks publish events.
10. Schedules, then performance tests.
