# Reporting - Requirements

**Brick:** 20.Reporting (Trust & Platform)
**Status:** Draft, derived from the platform diagram. Review and correct before implementation.
**Owner:** _TBD_
**Last updated:** 2026-11-30

## 1. Purpose

Reports and analytics: registration funnel, conversions, revenue, matchmaker performance and success stories.

## 2. Actors

- Platform Admin
- Bureau Admin

## 3. Portal usage

| Portal | Usage |
|--------|-------|
| Public Portal | Not used |
| Data Entry Portal | Bureau reports |
| Metadata Portal | Platform-wide dashboards and report definitions |

## 4. User stories

| ID | Story |
|----|-------|
| US-20-01 | As a platform admin, I want to see the funnel from registration to paid plan. |
| US-20-02 | As a bureau admin, I want to see each matchmaker's results. |
| US-20-03 | As a platform admin, I want to export a report to Excel. |

## 5. Functional requirements

| ID | Requirement |
|----|-------------|
| FR-20-01 | Dashboards: registrations, verifications, interests, acceptances, chats, marriages. |
| FR-20-02 | Revenue by plan, tenant and period. |
| FR-20-03 | Matchmaker performance per tenant. |
| FR-20-04 | Scheduled reports by email; export to CSV / Excel. |

## 6. Business rules

| ID | Rule |
|----|------|
| BR-20-01 | Bureau admins only see their tenant's data. |
| BR-20-02 | Personal data is aggregated or masked in reports. |

## 7. Non-functional requirements

| ID | Requirement |
|----|-------------|
| NFR-20-01 | Reports run on a read replica or reporting schema so they don't slow down the app. |
| NFR-20-02 | Works on mobile, tablet and laptop screens, as web and as Android / iOS apps. |
| NFR-20-03 | Tenant isolation, audit logging and subscription feature gates apply to every operation. |

## 8. Data

- ReportDefinition: Id, Code, Name, Query, Schedule, Recipients

## 9. Integration events

- Consumes events from all bricks to build reporting tables.

## 10. Acceptance criteria

_Add Given / When / Then scenarios per user story._

## 11. Open questions

- [ ] Which KPIs matter most at launch?
- [ ] Use a BI tool (e.g. Power BI) instead of in-app dashboards?
