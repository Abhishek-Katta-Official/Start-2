# Missing parts report: 2026-12-12

This report covers what the platform still lacks, brick by brick, with the most important items first. It is built from the 23 gap files in [docs/gaps/](../gaps/README.md), last reviewed 2026-12-05 and 2026-12-06. Those files were updated with today's payment and controller work. Each gap file lists the exact story IDs, spec sections and code evidence. This report is the summary and the order to work in.

Branch `System_update`, commit `1893ad9`.

## 1. Health today

| Check | Result |
|-------|--------|
| `dotnet build Matrimony.sln` | 0 warnings, 0 errors. Fixed today: a vulnerable `Microsoft.Bcl.Cryptography` package (NU1903) and a hidden `ChatMessage.DeletedOn` (CS0108). |
| `dotnet test Matrimony.sln` | 507 tests passed in 15 test projects |
| `npm run typecheck` | clean |
| `npm run check:rules` | 0 methods over 6 statements |
| `npm audit --omit=dev` | 0 vulnerabilities (minimatch override) |
| `npx expo-doctor` (3 portals) | 20/20 checks in each |
| REST API | 550 routes, all on controllers, Swagger with Bearer sign-in |

Open warning sources that aren't build warnings:

- **Git line endings.** Git prints "LF will be replaced by CRLF" for files written with LF. A `.gitattributes` (`* text=auto`, with `eol=crlf` for `*.cs`, `*.csproj` and `*.sln`) plus a one-time renormalise commit would remove the warning.
- **No CI.** Nothing runs build, test, typecheck and rules on push, so a warning can come back unnoticed. This is the single most useful missing piece of tooling.
- **`TreatWarningsAsErrors` is `false`** in `Directory.Build.props`. Setting it to `true` would make the "warnings are errors" rule automatic. It is safe now that the count is 0.

## 2. Coverage by brick

Coverage is the gap files' own estimate of how much of each spec is built.

| # | Brick | Coverage | State |
|---|-------|----------|-------|
| 01 | Identity | ~60 % | Strong core; MFA, rate limiting, user editing open |
| 02 | Member | ~80 % | Strong; five P0 items open (see 3.1) |
| 03 | Profile | ~60 % | Strong; locations, family members, custom fields open |
| 04 | Preferences | ~70 % | Strong; lookups, matchmaker exceptions open |
| 05 | Search | ~65 % | Strong; facets, field-level visibility, tests open |
| 06 | Matching | ~25-30 % | Engine done; execution APIs, configuration versioning open |
| 07 | Interest | ~55 % (est.) | Core done; abuse limits, tenant sharing, screens open |
| 08 | Shortlist | ~55 % | Core done; sharing, configuration hierarchy open |
| 09 | Chat | ~55 % | Polling chat works; real-time, attachments, notifications open |
| 10 | Tenant | ~55 % | Lifecycle done; branding, domains, configuration open |
| 11 | Branch | ~15 % (est.) | Scaffold plus lookups; 34 missing items |
| 12 | Matchmaker | ~10 % | Scaffold; 0 of 14 stories done |
| 13 | CRM | ~5 % (est.) | Scaffold; 67 missing items |
| 14 | Subscription | ~50 % | Plans and activation done; renewals, upgrades, usage open |
| 15 | Payment | ~60 % | Orders, plug-in gateway, scope, refunds and offline done; invoices, reconciliation open |
| 16 | Verification | ~5 % (est.) | Scaffold; 28 missing items |
| 17 | PrivacySafety | ~62 % | Backend done; all member and moderator UI open |
| 18 | Notification | ~5 % | Only the logging socket; no in-app inbox or templates |
| 19 | Admin | ~25 % | Configuration, history, back office; approvals, flags, audit open |
| 20 | Reporting | ~3 % | Scaffold only |
| S1 | Member Onboarding system | built | 10 gaps (configurable workflow, SLA, verification input) |
| S2 | Matchmaking & Engagement system | 0 % | Planned, not built (SYS2-01 to SYS2-14) |

In short, the member journey bricks (01-10, 14, 15, 17) are 50-80 % built. The bureau operations bricks (11 Branch, 12 Matchmaker, 13 CRM, 16 Verification) and the platform services (18 Notification, 20 Reporting) are still scaffolds. That second group is the largest missing part.

## 3. Missing parts, most important first

### 3.1 P0: correctness and security (fix before more features)

1. **Member: authorization holes on older endpoints.** This is Member P0-1. Statistics are now staff-only; the remaining routes need re-checking against the controller snapshot.
2. **Member: delegates can raise their own access** through link flags and invitations (P0-2).
3. **Member: no client-visible optimistic concurrency** (`If-Match` / version on PATCH) (P0-3).
4. **Suspended, closed or merged members still reach Matching, Chat and other bricks** (P0-5). Only Search and Interest check member status; Matching, Chat, Shortlist and Payment should use `IMemberStatusReader`.
5. **Admin: branch admins can revert history for any member,** with no branch check. Tenant admins hold `ADMIN.BACKOFFICE.DECIDE`, but back office needs the PlatformAdmin role.
6. **Identity: no rate limiting** on OTP, login and registration (ID-SEC items). Search and Preferences have the same gap on their heavy endpoints.
7. **Identity: MFA is missing** (ID-19), and so are its screens.
8. **Integration, authorization, concurrency and outbox tests.** Today's 507 tests are domain unit tests. No test drives the HTTP pipeline. The route snapshot tool used for the controller conversion could become the first one.
9. **The MCP server has no authentication** and runs every tool with platform-wide scope. It must stay on localhost until this is fixed.

### 3.2 P1: bureau operations (Path B is mostly unbuilt)

| Brick | What is missing |
|-------|-----------------|
| 11 Branch | Branch users, operating hours, configuration with inheritance, status history and audit, branch transfers, `BRANCH.*` permissions, admin UI (BR-001..BR-012) |
| 12 Matchmaker | Matchmaker profiles and capacity, assignment and reassignment, delegations, tasks, recommendations and introductions, events, admin UI (MM-02..MM-12) |
| 13 CRM | Leads, opportunities, campaigns, customer cases, tasks, assignment and activity (CRM-002..CRM-017); Data Entry `/leads` is a placeholder |
| 16 Verification | The whole brick: `VerificationCase`, evidence, reviews, immutable results, consent, appeals, expiry, 10 verification types, 19 API routes, member verification centre. Data Entry Verification only reviews profiles today. |
| S2 Matchmaking system | The case journey across eligibility, discovery, shortlist, interest, meetings, outcomes and conversion (SYS2-01..14) |

### 3.3 P1: platform services every brick needs

| Brick | What is missing |
|-------|-----------------|
| 18 Notification | In-app inbox, templates with draft and publish, locales, consent and quiet hours, deduplication, retries and dead-letter, provider receipts. Real Email, SMS, WhatsApp and push adapters behind the socket. Every brick currently only writes a log line. |
| 20 Reporting | Read-only projections, metric dictionary, report builder, exports with privacy rules, schedules, dashboards (all of RPT-01..17) |
| 19 Admin | Approvals (maker-checker), feature flags, reference data (master data is read-only), support access with expiry, audit log, health, tenant and branch admin consoles |
| Background jobs | The `IBackgroundJobScheduler` socket still runs in process. Hangfire, from the tech stack, is not plugged in. |
| Cache | The `ICacheStore` socket is in-memory. Redis is not plugged in. |
| File storage | The `IFileStorage` socket is local disk. Azure Blob Storage is not plugged in. |
| Real-time | No SignalR. Chat polls. |

### 3.4 P2: gaps in bricks that are mostly built

- **Identity:** user create and edit (`PATCH /users/{id}`), contact editing, external login (ID-20), identity configuration screen, permission-aware menus and buttons.
- **Member:** reliable per-subscriber outbox delivery, deletion handed to PrivacySafety, status restore after a rejected closure, reason-code list, field configuration enforced on save, export and bulk actions, tenant-transfer approval, duplicate detection through Profile, drafts for bureau registration.
- **Profile:** `ProfileLocation` (current, native, birth, work), `ProfileFamilyMember`, custom field values.
- **Preferences:** dependent lookups and lookup APIs, configuration cache, matchmaker exception flow, section configuration.
- **Search:** facets, request and result history routes, field-level visibility in the projection, retry and dead-letter for projection refresh, security and performance tests.
- **Matching:** execution and algorithm-configuration APIs, configuration hierarchy and versioning, income dimension, recommendations moved to the new evaluator (MAT-23), `MATCHING.*` permissions.
- **Interest:** abuse prevention, tenant and branch sharing rules, member lifecycle events, mutual interest, detail and history screens.
- **Shortlist:** sharing and access grants, Platform → Tenant → Branch configuration, delegated family access, optimistic concurrency, add-to-list picker.
- **Chat:** real-time delivery, attachments, notifications, retention, tenant scope, staff tools.
- **Tenant:** branding, custom domains, tenant configuration, subscription integration, self-service UI, cross-tenant HTTP tests.
- **Subscription:** usage counters, upgrade and downgrade, renewal and dunning, trials, pause and resume, coupons, tenant scope, admin and member screens.
- **Payment:** invoices and tax (PAY-09/10), settlement reconciliation (PAY-11), status fetch when a webhook is missed, void of an authorisation, async refund completion from a `refund.processed` webhook, admin action audit, retry after a gateway outage. A full end-to-end test of refund approval and offline confirmation needs a second staff user in the same tenant; the seed data has none.
- **PrivacySafety:** member privacy centre, moderator console, report evidence upload, consent migration, retention and legal hold, incidents, field access policies, api-client functions.
- **Onboarding system:** configurable steps per tenant and branch, assignment rules and SLA, real verification input, several profiles per account, paid-publication enforcement, MCP tools.

### 3.5 Screens still missing

| Portal | Missing or partial |
|--------|--------------------|
| Data Entry | Leads (placeholder), Family meetings, Moderation queue, Support tools, Edit member's Photos & documents and Plan & engagement tabs, ID and photo verification, branch dashboard. Package selling from the member page is still open; offline payments and refunds are now on `/payments`. |
| Metadata | Identity configuration, Audit log, Notification templates, Reports, plan editing, master data editing, user create and invite, Portal UI reorder and preview. The Overview has no trends. |
| Public | Verification centre, privacy centre, notification inbox, mutual interests and history, shortlist sharing, subscription upgrade and renewal, real-time chat |

## 4. Suggested order

1. **Guard rails:** add CI (build, test, typecheck, rules), set `TreatWarningsAsErrors`, add `.gitattributes`, and turn the route snapshot into an HTTP authorization test.
2. **P0 security items** in 3.1: Member access escalation, status checks in every brick, rate limiting, branch-scoped revert.
3. **Notification brick:** inbox and templates. Chat, Interest, Shortlist, Search alerts, Subscription and Onboarding all wait on it.
4. **Verification brick.** Onboarding, the trust badges and the Data Entry Verification screen depend on it.
5. **Branch, then Matchmaker, then CRM,** which together make Path B, and then System 02 Matchmaking on top of them.
6. **Payment invoices and reconciliation,** and Subscription renewals and upgrades.
7. **Reporting,** after the other bricks publish the events it projects.
8. **Production sockets:** Hangfire, Redis, Azure Blob, a real SMS and email provider, and SignalR.
