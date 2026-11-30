# Architecture

Premium Matrimony + Marriage Bureau Platform: .NET 8 + React + PostgreSQL.

## 1. Master User Journey

```
Discover (Guest) -> Registration (Identity) -> Profile Creation -> Verification (Phone/Photo/ID)
    -> Choose Matchmaking Path
         Path A - Digital Matrimony (Self-Service):
             Choose Plan (Free to Luxury) -> Search & Filter Profiles -> View Matches
         Path B - Local Marriage Bureau (Assisted):
             Choose Branch / Matchmaker -> Subscribe to Bureau Service
             -> Matchmaker Verifies Profile -> Matchmaker Searches DB
    -> MATCH ENGINE (Hard Filters + Score + Horoscope + Override)
    -> Personalized Recommendations -> Shortlist -> Send Interest -> Interest Accepted?
         No  -> Rejected / Expired
         Yes -> Chat (SignalR) -> Contact Unlock / Meeting -> Family Discussion
             -> Relationship -> MARRIAGE
```

**Cross-cutting on every step:** Privacy & Safety | Notifications | Audit Log | Tenant Isolation | Subscription Feature Gates

## 2. The 20 Product Bricks

Each brick is one folder under [src/Bricks/](../src/Bricks/) containing 7 projects.

| # | Brick folder | Group | Main entity | REST route | MCP tool prefix |
|---|--------------|-------|-------------|------------|-----------------|
| 01 | `01.Identity` | Identity & Member | `UserAccount` | `/api/identity` | `identity_` |
| 02 | `02.Member` | Identity & Member | `MemberAccount` | `/api/members` | `member_` |
| 03 | `03.Profile` | Identity & Member | `MemberProfile` | `/api/profiles` | `profile_` |
| 04 | `04.Preferences` | Identity & Member | `PartnerPreference` | `/api/preferences` | `preferences_` |
| 05 | `05.Search` | Discovery & Matching | `SavedSearch` | `/api/search` | `search_` |
| 06 | `06.Matching` | Discovery & Matching | `MatchCandidate` | `/api/matching` | `matching_` |
| 07 | `07.Interest` | Engagement | `InterestRequest` | `/api/interests` | `interest_` |
| 08 | `08.Shortlist` | Engagement | `ShortlistEntry` | `/api/shortlists` | `shortlist_` |
| 09 | `09.Chat` | Engagement | `ChatMessage` | `/api/chat` | `chat_` |
| 10 | `10.Tenant` | Bureau Network | `BureauTenant` | `/api/tenants` | `tenant_` |
| 11 | `11.Branch` | Bureau Network | `BureauBranch` | `/api/branches` | `branch_` |
| 12 | `12.Matchmaker` | Bureau Network | `MatchmakerStaff` | `/api/matchmakers` | `matchmaker_` |
| 13 | `13.Crm` | Bureau Network | `CrmLead` | `/api/crm` | `crm_` |
| 14 | `14.Subscription` | Commerce | `PlanSubscription` | `/api/subscriptions` | `subscription_` |
| 15 | `15.Payment` | Commerce | `PaymentTransaction` | `/api/payments` | `payment_` |
| 16 | `16.Verification` | Trust & Platform | `VerificationRequest` | `/api/verification` | `verification_` |
| 17 | `17.PrivacySafety` | Trust & Platform | `AbuseReport` | `/api/privacy-safety` | `privacy_safety_` |
| 18 | `18.Notification` | Trust & Platform | `NotificationMessage` | `/api/notifications` | `notification_` |
| 19 | `19.Admin` | Trust & Platform | `AuditEntry` | `/api/admin` | `admin_` |
| 20 | `20.Reporting` | Trust & Platform | `ReportDefinition` | `/api/reporting` | `reporting_` |

Entity names never repeat the brick name (e.g. `MemberProfile`, not `Profile`). A class named the same as its brick's namespace segment causes C# name-resolution errors.

## 3. System Architecture (Layered View)

```
Web browsers, Android, iOS (phone / tablet / laptop)  AI agents (Claude, etc.)
        |                                                     |
Public Portal | Data Entry Portal | Metadata Portal          |
(Expo: React Native + react-native-web, Expo Router)         |
        |                                                     |
Matrimony.Api  (REST + JWT + Tenant Resolution)       Matrimony.Mcp  (Streamable HTTP /mcp)
        |                                                     |
Matrimony.<Brick>.Api                                 Matrimony.<Brick>.Mcp
        \__________________________   ___________________________/
                                   \ /
                  Matrimony.<Brick>.BusinessLogicServices
                     /             |              \
     Matrimony.<Brick>.Domain   .Models        .DTOs
                     \
              Matrimony.<Brick>.Infrastructure  ->  PostgreSQL, Redis, external services
```

**Supporting services:** PostgreSQL (JSONB), Redis Cache, SignalR (Chat), Hangfire Jobs, Azure Blob Storage, Razorpay / Stripe, Email / SMS / WhatsApp.

## 4. Brick layers

| Project | Folders | References |
|---------|---------|------------|
| `Matrimony.<Brick>.Domain` | `Entities/`, `Enums/`, `Repositories/` (interfaces) | SharedKernel |
| `Matrimony.<Brick>.Models` | `ValueObjects/` | none |
| `Matrimony.<Brick>.DTOs` | `Responses/`, `Requests/` | none |
| `Matrimony.<Brick>.BusinessLogicServices` | `Interfaces/`, `Services/`, `Mappers/` | Domain, Models, DTOs |
| `Matrimony.<Brick>.Infrastructure` | `Repositories/` (implementations) | Domain |
| `Matrimony.<Brick>.Api` | `Endpoints/` | BusinessLogicServices, DTOs, Infrastructure |
| `Matrimony.<Brick>.Mcp` | `Tools/` | BusinessLogicServices, DTOs, Infrastructure |

Both `Api` and `Mcp` call the same `BusinessLogicServices` interfaces, so REST and MCP behave identically.

- `<Brick>BusinessLogicRegistration.Add<Brick>BusinessLogic()` registers services.
- `<Brick>InfrastructureRegistration.Add<Brick>Infrastructure()` registers repositories.
- `<Brick>ApiRegistration.Add<Brick>Api()` and `<Brick>McpRegistration.Add<Brick>Mcp()` call both.
- `<Brick>Endpoints.Map<Brick>Endpoints()` maps REST routes; `<Brick>McpRegistration.Add<Brick>Tools()` registers MCP tools.

Repositories are in-memory for now (`InMemory<Entity>Repository`). Replace them with EF Core / PostgreSQL implementations in each Infrastructure project.

## 5. Frontend portals

Three Expo universal apps in an npm workspace. Each one runs in web browsers on laptops, tablets and phones, and as installable Android and iOS apps, from a single codebase.

| Portal | Folder | Users | Screens |
|--------|--------|-------|---------|
| Public Portal | `apps/public-portal` | Guests and members | Discover, Matches, Interests, Chat, Profile |
| Data Entry Portal | `apps/data-entry-portal` | Matchmakers and bureau staff | Dashboard, Members, Profiles, Verification, Leads |
| Metadata Portal | `apps/metadata-portal` | Platform admins | Overview, Master Data, Plans, Portal Settings, Tenants |

The Metadata Portal controls the other two: master data (lookup lists for forms and filters), plans and feature gates, portal branding and enabled features, and tenants.

| Package | Purpose |
|---------|---------|
| `packages/config` (`@matrimony/config`) | Colors, breakpoints, spacing and layout tokens |
| `packages/ui` (`@matrimony/ui`) | Responsive components shared by all portals |
| `packages/api-client` (`@matrimony/api-client`) | Typed client for `Matrimony.Api` plus React Query hooks |

Responsive layout comes from `useDeviceClass()`:

| Device class | Width | Navigation |
|--------------|-------|------------|
| `mobile` | < 768 px | Bottom tab bar |
| `tablet` | 768-1023 px | Header links |
| `laptop` | >= 1024 px | Sidebar |

## 6. Solution layout

```
Matrimony.sln
src/
  BuildingBlocks/
    Matrimony.SharedKernel/      Entity, IDomainEvent, ITenantScoped
  Host/
    Matrimony.Api/               REST host: references every Matrimony.<Brick>.Api
    Matrimony.Mcp/               MCP host: references every Matrimony.<Brick>.Mcp
  Bricks/
    01.Identity/
      Matrimony.Identity.Domain/
      Matrimony.Identity.Models/
      Matrimony.Identity.DTOs/
      Matrimony.Identity.BusinessLogicServices/
      Matrimony.Identity.Infrastructure/
      Matrimony.Identity.Api/
      Matrimony.Identity.Mcp/
      README.md
      REQUIREMENTS.md
    02.Member/ ... 20.Reporting/
apps/
  public-portal/
  data-entry-portal/
  metadata-portal/
packages/
  config/
  ui/
  api-client/
docs/
  ARCHITECTURE.md
package.json                     npm workspaces root
```

In the `.sln`, solution folders mirror the disk (`src/Bricks/NN.<Brick>`), and each brick folder shows its `README.md` and `REQUIREMENTS.md`. The frontend lives outside the `.sln`; open the repo folder in VS Code or Visual Studio's "Open Folder" to work on it.

## 7. Rules

1. A brick never references another brick. Cross-brick communication goes through contracts or integration events.
2. Each brick owns its own PostgreSQL schema.
3. Tenant-owned entities implement `ITenantScoped`.
4. Only the hosts reference every brick.
