# Member brick — gap analysis

Every gap below has a Jira story under SCRUM-9: new follow-ups MEM-27 to MEM-33 (To Do), partial stories MEM-21, MEM-24 and MEM-26 (In Progress), and shared stories ID-15 and BL-20-02. When a gap is closed, set the story to Done in `jira/plan/backlog/06-member.json`, run `npm run jira:backlog` and `npm run jira:backlog-sync -- --apply`, and remove the row here.

Compares the Brick 02 Member Management specification (Confluence "Member Management", page 15499265) with the code in `src/Bricks/02.Member`, `packages/api-client`, `packages/ui` (shared `MemberWorkspace`) and the three portals. Stories MEM-01 to MEM-26 are under SCRUM-9 (EPIC-11) in `jira/plan/backlog/06-member.json`.

**Decisions taken for spec section 16:** one primary bureau with historical and secondary associations; members are created by themselves, a parent/guardian/representative or bureau staff; one login can manage many members and many logins can manage one member through explicit flags and grants; bureau transfers with history; one active branch per bureau; configurable platform, tenant and branch number sequences; staff register walk-ins as accounts without passwords (Identity `POST /api/identity/users`) and parents create unclaimed dependent accounts (`POST /api/identity/dependents`).

**Deliberate differences from the spec:** the entity is `MemberAccount` (CLAUDE.md forbids an entity named after its brick); routes are `/api/members/...` (no `/v1`); enum values are PascalCase strings (`FamilyManaged`, not `FAMILY_MANAGED`); `MemberUser.IdentityUserId` is nullable while an invitation is pending; the "one primary manager", "one primary bureau" and "one current branch" rules are enforced in the domain (filtered unique indexes can't be used because EF Core does not order the release-and-claim updates inside one save); the frontend is Expo Router with `@matrimony/ui` instead of React Router.

## 1. Summary of missing parts

| # | Missing part | Spec section | Story |
|---|--------------|--------------|-------|
| 1 | Editing a family member's profile from the Public Portal (the wizard edits the signed-in user's own profile; delegated managers can already call `/api/profiles/members/{userId}` and `/api/preferences/members/{userId}`) | 5.3, 7.3 | MEM-27 |
| 2 | Claiming an unclaimed family-managed account with the candidate's own login (today the candidate is linked through an invitation; the profile stays keyed to the dependent account) | 1.1 example, 16 Q8 | MEM-28 |
| 3 | Other bricks reacting to member events: Search, Matching and Chat should hide Suspended, Inactive, Closed and Merged members; Profile and Subscription merge strategies for `MemberMerged` | 5.7, 5.8 | MEM-29 |
| 4 | Member list column visibility settings and permission-controlled export | 7.4 | MEM-21 |
| 5 | Field configuration is applied only to the walk-in form (registration source, bureau reference); the other member forms still use fixed labels | 7.8 | MEM-24 |
| 6 | Committed integration, authorization and concurrency tests against SQL Server (verified with a 37-check API smoke run including 10 concurrent registrations, not yet in `tests/`) | 13 | MEM-26 |
| 7 | Duplicate detection using profile similarity (name, date of birth) through a Profile contract | 5.1 | MEM-30 |
| 8 | Controlled merge reversal (`ReversalReference` is stored but there is no recovery procedure) | 4.16 | MEM-31 |
| 9 | Saving an incomplete bureau registration as a draft (`RegistrationStatus.Initiated` / `Abandoned` are not used) | 4.9, 7.2 | MEM-32 |
| 10 | Tenant and branch scope on Profile and Preferences staff endpoints (Member enforces it; the others still check only the permission) | 10 | ID-15 |
| 11 | Frequent outbox sweep: the in-process job adapter dispatches right after each commit and once a day; a minute-level retry needs Hangfire | 5.8 | BL-20-02 |
| 12 | The account-owned "profile for my daughter" start flow (login = member) records consent from the UI but the server doesn't require it; new family memberships use the separate family registration, which does | 4.13 | MEM-33 |

## 2. Entities

| # | Entity | Status | Notes |
|---|--------|--------|-------|
| 1 | Member (`MemberAccount`) | Done | Existing accounts were numbered `MBR-000001…`, typed from Profile For and mapped Paused → Inactive, Married/Deactivated → Closed |
| 2 | MemberNumberSequence | Done | Global `MBR`, branch `HYD-MBR`, `KRM-MBR`, `BLR-MBR` seeded |
| 3 | MemberUser | Done | Invitations expire after 14 days |
| 4 | MemberTenant | Done | Backfilled for members that had chosen a seeded branch and for bureau-created members |
| 5 | MemberBranchHistory | Done | — |
| 6 | MemberStatusHistory | Done | No update or delete API |
| 7 | MemberRegistration | Done | Draft registrations not used (gap 9) |
| 8 | MemberSource | Done | — |
| 9 | MemberRelationship | Done | Reciprocal reading; verification is a staff flag |
| 10 | MemberAccessGrant | Done | — |
| 11 | MemberConsent | Done | — |
| 12 | MemberTag | Done | — |
| 13 | MemberTagAssignment | Done | — |
| 14 | MemberMergeHistory | Done | Reversal not built (gap 8) |
| 15 | MemberDeletionRequest | Done | Erasure itself belongs to PrivacySafety |

## 3. Screens

| Portal | Screen | Route | Status |
|--------|--------|-------|--------|
| Public | My memberships (dashboard) | `/memberships` | Done |
| Public | Register a family member (4 steps) | `/memberships/new` | Done |
| Public | Manage membership (shared workspace) | `/memberships/[memberId]` | Done |
| Public | Accept an invitation | `/invitation` | Done |
| Public | Profile start with consent | `/profile` | Done |
| Data Entry | Memberships (server-side search) | `/memberships` | Partial (gap 4) |
| Data Entry | Membership details (tabs and actions) | `/memberships/[memberId]` | Done |
| Data Entry | Register walk-in (bureau-assisted, duplicate check, configured fields) | `/register` | Done |
| Metadata | Member settings: sources, tags, number sequences, field configuration, closure reviews | `/member-settings` | Done |

Last reviewed: 2026-12-02.
