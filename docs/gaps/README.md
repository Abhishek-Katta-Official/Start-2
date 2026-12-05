# Gap analysis

What the requirement specifications ask for and what the code does not do yet. Each gap names the Jira story that will close it. Update a file when a gap is closed, and move the story in Jira (`jira/plan/backlog/*.json`, then `npm run jira:backlog-sync -- --apply`).

| File | Scope | Source of requirements |
|------|-------|------------------------|
| [identity-brick.md](identity-brick.md) | Brick 01 Identity & Access Management | Confluence "Identity brick" (requirement specification 01.01), stories ID-01 to ID-22 |
| [member-brick.md](member-brick.md) | Brick 02 Member Management | Confluence "Member Management" (Brick 02), stories MEM-01 to MEM-26 |
| [profile-brick.md](profile-brick.md) | Brick 03 Profile | Confluence "Brick 03 — Profile" detailed requirements, stories PRF-01 to PRF-39 |
| [preferences-brick.md](preferences-brick.md) | Brick 04 Preferences | Confluence "Brick 04 — Preferences" detailed requirements, stories PREF-01 to PREF-27 |
| [search-brick.md](search-brick.md) | Brick 05 Search | "05. Search — Detailed Functional & Technical Requirements", stories SRCH-01 to SRCH-33 |
| [matching-brick.md](matching-brick.md) | Brick 06 Matching | "06. Matching — Detailed Functional & Technical Requirements", stories MAT-01 to MAT-34 |
| [shortlist-brick.md](shortlist-brick.md) | Brick 08 Shortlist | "08. Shortlist — Detailed System Requirements", stories SH-01 to SH-40 |
| [systems.md](systems.md) | System layer: Member Onboarding and Matchmaking | System Layer proposal, stories SYS1-01 to SYS2-14 |
| [data-entry-portal.md](data-entry-portal.md) | Data Entry Portal (Bureau Workbench) | Figma 03 Screens › Data Entry Portal, EPIC-11 and EPIC-16 stories |
| [metadata-portal.md](metadata-portal.md) | Metadata Portal (Control Center) | Figma 03 Screens › Metadata Portal, EPIC-09 and EPIC-18 stories |

Status legend: **Done** (built and verified), **Partial** (built, some rules missing), **Missing** (not built).

Last reviewed: 2026-12-05.
