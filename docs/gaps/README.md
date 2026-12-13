# Gap analysis

What the requirement specifications ask for and what the code does not do yet. Each gap names the Jira story that will close it. Update a file when a gap is closed, and move the story in Jira (`jira/plan/backlog/*.json`, then `npm run jira:backlog-sync -- --apply`).

| File | Scope | Source of requirements |
|------|-------|------------------------|
| [identity-brick.md](identity-brick.md) | Brick 01 Identity & Access Management | [01-identity.md](../specs/01-identity.md), stories ID-01 to ID-22 |
| [member-brick.md](member-brick.md) | Brick 02 Member Management | [02-member.md](../specs/02-member.md), stories MEM-01 to MEM-26 |
| [profile-brick.md](profile-brick.md) | Brick 03 Profile | [03-profile.md](../specs/03-profile.md), stories PF-01 to PF-25 (Jira PRF-01 to PRF-39) |
| [preferences-brick.md](preferences-brick.md) | Brick 04 Preferences | [04-preferences.md](../specs/04-preferences.md), stories PREF-01 to PREF-27 |
| [search-brick.md](search-brick.md) | Brick 05 Search | [05-search.md](../specs/05-search.md), stories SRCH-01 to SRCH-33 |
| [matching-brick.md](matching-brick.md) | Brick 06 Matching | [06-matching.md](../specs/06-matching.md), stories MAT-01 to MAT-34 |
| [interest-brick.md](interest-brick.md) | Brick 07 Interest | [07-interest.md](../specs/07-interest.md), stories INT-01 to INT-39 |
| [shortlist-brick.md](shortlist-brick.md) | Brick 08 Shortlist | [08-shortlist.md](../specs/08-shortlist.md), stories SH-01 to SH-40 |
| [chat-brick.md](chat-brick.md) | Brick 09 Chat | [09-chat.md](../specs/09-chat.md), stories CHAT-01 to CHAT-15 |
| [tenant-brick.md](tenant-brick.md) | Brick 10 Tenant | [10-tenant.md](../specs/10-tenant.md), stories TEN-01 to TEN-15 |
| [branch-brick.md](branch-brick.md) | Brick 11 Branch | [11-branch.md](../specs/11-branch.md), stories BR-01 to BR-12 |
| [matchmaker-brick.md](matchmaker-brick.md) | Brick 12 Matchmaker | [12-matchmaker.md](../specs/12-matchmaker.md), stories MM-01 to MM-14 |
| [crm-brick.md](crm-brick.md) | Brick 13 Crm | [13-crm.md](../specs/13-crm.md), stories CRM-01 to CRM-14 |
| [subscription-brick.md](subscription-brick.md) | Brick 14 Subscription | [14-subscription.md](../specs/14-subscription.md), stories SUB-01 to SUB-17 |
| [payment-brick.md](payment-brick.md) | Brick 15 Payment | [15-payment.md](../specs/15-payment.md), stories PAY-01 to PAY-15 |
| [verification-brick.md](verification-brick.md) | Brick 16 Verification | [16-verification.md](../specs/16-verification.md), stories VER-01 to VER-14 |
| [privacy-safety-brick.md](privacy-safety-brick.md) | Brick 17 PrivacySafety | [17-privacy-safety.md](../specs/17-privacy-safety.md), stories PS-01 to PS-17 |
| [notification-brick.md](notification-brick.md) | Brick 18 Notification | [18-notification.md](../specs/18-notification.md), stories NTF-01 to NTF-14 |
| [admin-brick.md](admin-brick.md) | Brick 19 Admin | [19-admin.md](../specs/19-admin.md), stories ADM-01 to ADM-15 |
| [reporting-brick.md](reporting-brick.md) | Brick 20 Reporting | [20-reporting.md](../specs/20-reporting.md), stories RPT-01 to RPT-17 |
| [systems.md](systems.md) | System layer: Member Onboarding and Matchmaking | System Layer proposal, stories SYS1-01 to SYS2-14 |
| [data-entry-portal.md](data-entry-portal.md) | Data Entry Portal (Bureau Workbench) | Figma 03 Screens › Data Entry Portal, EPIC-11 and EPIC-16 stories |
| [metadata-portal.md](metadata-portal.md) | Metadata Portal (Control Center) | Figma 03 Screens › Metadata Portal, EPIC-09 and EPIC-18 stories |
| [experiences.md](experiences.md) | Public Portal Royal, Premium and Classic structures; motion system for all portals | [experiences.md](../specs/experiences.md), stories BL-18-15 to BL-18-17, BL-19-06 to BL-19-14, BL-07-08, BL-21-05 |

Status legend: **Done** (built and verified), **Partial** (built, some rules missing), **Missing** (not built).

Specifications live in [docs/specs/](../specs/). Where a spec differs from CLAUDE.md, CLAUDE.md wins.

Last reviewed: 2026-12-06. Every brick was re-checked against its spec and the code.
