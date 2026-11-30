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

Each brick is one project under [src/Modules/](../src/Modules/).

| # | Brick | Group | Project | Route |
|---|-------|-------|---------|-------|
| 01 | Identity | Identity & Member | `Matrimony.Modules.Identity` | `/api/identity` |
| 02 | Member | Identity & Member | `Matrimony.Modules.Member` | `/api/members` |
| 03 | Profile | Identity & Member | `Matrimony.Modules.Profile` | `/api/profiles` |
| 04 | Preferences | Identity & Member | `Matrimony.Modules.Preferences` | `/api/preferences` |
| 05 | Search | Discovery & Matching | `Matrimony.Modules.Search` | `/api/search` |
| 06 | Matching Engine | Discovery & Matching | `Matrimony.Modules.Matching` | `/api/matching` |
| 07 | Interest | Engagement | `Matrimony.Modules.Interest` | `/api/interests` |
| 08 | Shortlist | Engagement | `Matrimony.Modules.Shortlist` | `/api/shortlists` |
| 09 | Chat | Engagement | `Matrimony.Modules.Chat` | `/api/chat` |
| 10 | Tenant | Bureau Network | `Matrimony.Modules.Tenant` | `/api/tenants` |
| 11 | Branch | Bureau Network | `Matrimony.Modules.Branch` | `/api/branches` |
| 12 | Matchmaker | Bureau Network | `Matrimony.Modules.Matchmaker` | `/api/matchmakers` |
| 13 | CRM | Bureau Network | `Matrimony.Modules.Crm` | `/api/crm` |
| 14 | Subscription | Commerce | `Matrimony.Modules.Subscription` | `/api/subscriptions` |
| 15 | Payment | Commerce | `Matrimony.Modules.Payment` | `/api/payments` |
| 16 | Verification | Trust & Platform | `Matrimony.Modules.Verification` | `/api/verification` |
| 17 | Privacy & Safety | Trust & Platform | `Matrimony.Modules.PrivacySafety` | `/api/privacy-safety` |
| 18 | Notification | Trust & Platform | `Matrimony.Modules.Notification` | `/api/notifications` |
| 19 | Admin | Trust & Platform | `Matrimony.Modules.Admin` | `/api/admin` |
| 20 | Reporting & Analytics | Trust & Platform | `Matrimony.Modules.Reporting` | `/api/reporting` |

## 3. System Architecture (Layered View)

```
Browser / Mobile (Member, Matchmaker, Admin)
        |
React + TypeScript (React Query, MUI) - Public Web / Member / Admin Portals
        |
API Gateway / BFF (REST + JWT + Tenant Resolution)       -> src/Host/Matrimony.Api
        |
.NET 8 Modular Monolith (Clean Architecture)             -> src/Modules/*

AI agents (Claude, etc.)
        |
MCP Server (Streamable HTTP, /mcp)                       -> src/Host/Matrimony.Mcp
        |
Per-brick MCP tools                                      -> src/Mcp/*
        |
.NET 8 Modular Monolith (same modules as the API)        -> src/Modules/*
```

### MCP layer

The MCP server is a second entry point into the same modules, for AI agents instead of browsers. It mirrors the API:

| REST API | MCP |
|----------|-----|
| `src/Host/Matrimony.Api` | `src/Host/Matrimony.Mcp` (port 5002, endpoint `/mcp`) |
| `Matrimony.Modules.<Brick>/Endpoints/` | `src/Mcp/Matrimony.Mcp.<Brick>/Tools/` |
| `IModule.MapEndpoints()` | `Add<Brick>Tools()` extension |
| Route prefix `/api/<route>` | Tool name prefix `<brick>_` (e.g. `identity_status`) |

Each `Matrimony.Mcp.<Brick>` project references only its own `Matrimony.Modules.<Brick>` project. Tools are thin wrappers over the module's Application layer, just like endpoints.

**Supporting services:** PostgreSQL (JSONB), Redis Cache, SignalR (Chat), Hangfire Jobs, Azure Blob Storage, Razorpay / Stripe, Email / SMS / WhatsApp.

## Solution layout

```
Matrimony.sln
src/
  BuildingBlocks/
    Matrimony.SharedKernel/      IModule, Entity, IDomainEvent, ITenantScoped
  Host/
    Matrimony.Api/               ASP.NET Core host: registers every module (REST)
    Matrimony.Mcp/               MCP server host: registers every module + MCP tools
  Mcp/
    Matrimony.Mcp.<Brick>/       one MCP tools project per brick
      Tools/<Brick>Tools.cs      [McpServerToolType] class
      <Brick>McpExtensions.cs    Add<Brick>Tools()
      README.md
  Modules/
    Matrimony.Modules.<Brick>/   one project per brick
      Domain/                    entities, value objects, domain events
      Application/               use cases, DTOs, validators
      Infrastructure/            EF Core, external clients, jobs
      Endpoints/                 minimal API endpoints
      <Brick>Module.cs           IModule implementation
      README.md
docs/
  ARCHITECTURE.md                this file
```

In the `.sln`, projects are grouped into solution folders that match the brick groups: *0. Building Blocks*, *0. Host*, *1. Identity & Member*, *2. Discovery & Matching*, *3. Engagement*, *4. Bureau Network*, *5. Commerce* and *6. Trust & Platform*. The MCP projects sit under *7. MCP*, with the same group subfolders.

## Module rules

1. A module references only `Matrimony.SharedKernel`. Modules never reference each other.
2. Modules communicate through public contracts or integration events, not by reaching into another module's data.
3. Each module owns its own PostgreSQL schema.
4. Entities that belong to a bureau implement `ITenantScoped`.
5. The hosts (`Matrimony.Api`, `Matrimony.Mcp`) are the only projects that reference all modules.
6. A `Matrimony.Mcp.<Brick>` project references only its own module. MCP tool names are prefixed with the brick name.
