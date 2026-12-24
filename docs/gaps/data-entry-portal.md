# Data Entry Portal — gap analysis

Purpose: brokers and bureau staff enter member information manually and can change any member data. Design: Figma 03 Screens › Data Entry Portal (Bureau Workbench).

## 1. Screens

| Screen | Route | Status | What is missing | Story |
|--------|-------|--------|-----------------|-------|
| Workspace | `/` | Partial | Follow-ups due and new leads (CRM not built); branch admin variant for the whole branch | BL-16-06, BL-16-02 |
| Members | `/members` | Done | Import spreadsheet and Export buttons from Figma; member codes are generated for display (`MBR-HYD-…`) until the code format is configurable | BL-11-10, BL-18-10 |
| Edit member | `/members/[userId]` | Partial | Photos & documents tab; Plan & engagement tab; permission scope (own, branch, all) on edits; resetting verification when a verified field changes | BL-11-07 |
| Register walk-in | `/register` | Partial | Consent time is not stored; no SMS invitation to the client | BL-11-05 |
| Verification | `/verification` | Partial | ID and photo checks (only profile review today) | JP1-14, BL-14-03 |
| History | `/history` | Done | "Branch" view shows all branches until branch scope is enforced | ID-15 |
| Leads | `/leads` | Missing | Placeholder only | BL-16-01 |
| Family meetings | `/meetings` | Missing | — | JP5-05 |
| Sell package and offline payment | `/payments`, `/members/[id]/billing` | Partial | `/payments` records and confirms offline payments and requests and approves refunds; selling a package from the member page is still missing | BL-17-07, BL-17-08 |
| Moderation queue | `/moderation` | Missing | — | BL-14-03, BL-14-04 |
| Support tools | `/support` | Missing | Lookup by phone and unlock exist in the Metadata Portal only | BL-18-07 |

## 2. Rules not enforced yet

- A matchmaker can open and edit any member; the permission matrix's "Own" and "Branch" scopes are not applied (BL-11-06, BL-11-07, ID-13, ID-15).
- Preferences for an assisted member can be saved by any matchmaker, not only the assigned one (BL-11-06).
- Done in cycle 4 (MM-04, MM-13): sending or answering interests and changing a shortlist for a member need that member's permission. `/desk` lists the matchmaker's members and `/desk/workload` the caseloads.
- Drafts, keyboard-first entry and duplicate checks on name plus date of birth are not built (BL-11-09).
