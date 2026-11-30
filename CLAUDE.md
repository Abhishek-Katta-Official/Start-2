# CLAUDE.md

Project instructions for Claude Code. Claude reads this file automatically at the start of every session in this repository.

## Project Overview

Premium Matrimony + Marriage Bureau Platform. It supports two matchmaking paths: digital self-service matrimony (Path A) and assisted local marriage bureaus with matchmakers (Path B). See [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md).

## Tech Stack

- Backend: .NET 10 (ASP.NET Core minimal APIs), modular monolith
- Data access: Entity Framework Core 10 on SQL Server (LocalDB `(localdb)\MSSQLLocalDB`, database `Matrimony`, in development); version set once as `EfCoreVersion` in `Directory.Build.props`
- AI access: MCP server using the official MCP C# SDK (version set once as `McpSdkVersion` in `Directory.Build.props`)
- Frontend: Expo SDK 58 (React 19, React Native 0.88, Expo Router, react-native-web), TypeScript, TanStack React Query, npm workspaces. Each portal runs on web (laptop, tablet, phone browsers), Android and iOS from one codebase.
- Data: SQL Server, Redis
- Supporting: SignalR, Hangfire, Azure Blob Storage, Razorpay / Stripe, Email / SMS / WhatsApp

## Project Structure

- `Matrimony.sln`: single solution file
- `src/BuildingBlocks/Matrimony.SharedKernel/`: `Entity`, `AuditableEntity`, `IDomainEvent`, `ITenantScoped`, `IAuditable`, `ISoftDeletable`, `ITenantContext`, `IUserContext`
- `src/BuildingBlocks/Matrimony.DataLayer/`: EF Core building blocks shared by every brick (base `MatrimonyDbContext`, `AuditingInterceptor`, soft-delete and tenant query filters, `AddBrickDbContext`, `ApplyMigrationsAsync`, design-time factory base)
- `scripts/database.ps1`: add, update, list, script, remove and drop migrations for every brick
- `src/Host/Matrimony.Api/`: REST host, references every brick's `.Api` project
- `src/Host/Matrimony.Mcp/`: MCP host (Streamable HTTP at `/mcp`), references every brick's `.Mcp` project
- `src/Bricks/NN.<Brick>/`: one folder per product brick (20 total), each containing 7 projects, a `README.md` and a `REQUIREMENTS.md`:

| Project | Folders | References |
|---------|---------|------------|
| `Matrimony.<Brick>.Domain` | `Entities/`, `Enums/`, `Repositories/` (interfaces) | SharedKernel |
| `Matrimony.<Brick>.Models` | `ValueObjects/` | none |
| `Matrimony.<Brick>.DTOs` | `Responses/`, `Requests/` | none |
| `Matrimony.<Brick>.BusinessLogicServices` | `Interfaces/`, `Services/`, `Mappers/` | Domain, Models, DTOs |
| `Matrimony.<Brick>.Infrastructure` | `Persistence/` (`<Brick>DbContext`, `Configurations/`, `Migrations/`, design-time factory), `Repositories/` (EF Core) | Domain, DataLayer |
| `Matrimony.<Brick>.Api` | `Endpoints/` | BusinessLogicServices, DTOs, Infrastructure |
| `Matrimony.<Brick>.Mcp` | `Tools/` | BusinessLogicServices, DTOs, Infrastructure |

The Api and Mcp projects both call the same BusinessLogicServices interfaces. Business logic lives only in BusinessLogicServices and Domain, never in endpoints or tools.

`REQUIREMENTS.md` in each brick folder is the source of truth for what the brick must do. Read it before changing a brick, and update it when requirements change.

`docs/requirements/` holds the requirements by **journey phase** (1 Onboarding, 2 Matchmaking Path, 3 Match Engine, 4 Engagement, 5 Connection, 6 Outcome, 7 Cross-cutting), generated from `jira/plan/journeyPhases.json` by `npm run jira:phases`. Each story has an ID (`JP<phase>-<nn>`), a Jira issue under its SDLC epic with label `phase-<n>`, and an `implemented` flag. Phases 1 and 2 are implemented end to end (portal -> API -> SQL Server).

### Authentication, roles and cross-brick rules

- Sign-in is phone OTP (`/api/identity/otp/request` + `/verify`) issuing a JWT with claims `sub` (user id), `role` and `phone_number`. Roles: `Member`, `Matchmaker`, `BranchAdmin`, `PlatformAdmin` (`MatrimonyRoles`).
- Endpoints use `.RequireAuthorization(AuthorizationPolicies.SignedIn)` or `AuthorizationPolicies.Staff`. Read the caller with `ClaimsPrincipal.ReadUserId()` / `IsStaff()` (`ClaimsPrincipalReader`) and pass the id into the service; services never read HTTP context.
- The **user id is the shared key** between bricks (`OwnerUserId`, `UserId`). Bricks never reference each other; when one brick needs another's decision, define a contract in SharedKernel (e.g. `IFeatureGate`, implemented by the Subscription brick and used by Profile search). The frontend orchestrates multi-brick flows (e.g. subscribe bureau service, then assign the member).
- Business-rule failures throw `BusinessRuleException(code, message, details)`; the API host turns them into 400 problem details with `code` and `details`, and `@matrimony/api-client` turns those into `ApiError`.
- Development only: `Jwt:SigningKey` is in `appsettings.Development.json` and `Identity:Otp:ExposeCodeInResponse` returns the OTP so the portals can show it. Production must set the key through environment or secret storage and send OTPs by SMS.
- Seeded data (`SeedIdentifiers`): tenant Sri Lakshmi Marriage Bureau; branches Hyderabad, Karimnagar, Bengaluru; staff phones 9000000000 (PlatformAdmin), 9000000001 Lakshmi P., 9000000002 Kiran V., 9000000003 Anitha R. (Matchmakers); plans FREE, BASIC, PREMIUM, ELITE, LUXURY, ULTRA_LUXURY, BUREAU_SERVICE.

### Frontend (npm workspaces at the repo root)

- `apps/public-portal/`: members and guests (discover, matches, interests, chat, profile)
- `apps/data-entry-portal/`: matchmakers and bureau staff entering and verifying member data
- `apps/metadata-portal/`: platform admins controlling both portals (master data, plans, feature gates, portal settings, tenants)
- `packages/config/` (`@matrimony/config`): colors, breakpoints, spacing, layout tokens
- `packages/ui/` (`@matrimony/ui`): responsive shared components (`NavigationShell`, `ScreenContainer`, `ResponsiveGrid`, `InfoCard`, `BrickStatisticsCard`, `TextField`, `ChoiceChips`, `StepIndicator`, `FormCard`, `Notice`, `ProfileSummaryCard`, `OtpSignInPanel`) and `useDeviceClass`
- `packages/api-client/` (`@matrimony/api-client`): `configureApiBaseUrl`, session store (`sessionStore`, `useSession`), `requestJson` (adds the bearer token, throws `ApiError`), typed APIs (`identityApi`, `membersApi`, `profilesApi`, `preferencesApi`, `subscriptionsApi`, `bureauApi`) and `nullWhenNotFound`
- Public Portal screens: Discover, Sign in, Profile, Profile wizard (8 steps), Choose path, Plans, Search, Matches, Bureau. Data Entry Portal: Sign in (staff only), Dashboard, Verification queue, Members (assigned), Profiles (database search). Screens that need a session wrap their content in `RequireSession` / `RequireStaff`.

Each app: `src/app/` holds Expo Router screens (`_layout.tsx` wraps them in `NavigationShell`), `src/constants/` holds the API base URL, navigation items and query client. Packages ship TypeScript source (`"main": "src/index.ts"`); Metro and `tsc` consume it directly.

Responsive rule: `useDeviceClass()` returns `mobile` (< 768 px, bottom tab bar), `tablet` (768-1023 px, top links) or `laptop` (>= 1024 px, sidebar). Never hard-code widths in screens; use the shared components.

### Design system (`design/`)

- `design/tokens/tokens.json` is the single source of truth for the premium look (wine `#3F0C25`/`#6B1A3F`, champagne gold `#B8893B`, ivory `#FBF8F4`; Playfair Display headlines, Inter body). `design/tokens/screens.json` describes every designed screen.
- `npm run design:build` regenerates `packages/config/src/*` (never edit those files by hand) and the Figma plugin bundle `design/figma-plugin/dist/code.js`.
- The Figma file is created by the development plugin in `design/figma-plugin/` (the REST API cannot draw). Free plan: 3 pages per file, so the plugin uses 01 Foundations, 02 Components, 03 Screens with one section per portal.
- `npm run design:pull` exports screen PNGs to `design/figma/exports/` with at most 2 Figma API calls and a 24-hour cache. Don't use `--force` unless the design changed; the free plan has a small monthly API budget.
- UI code uses `typography`, `colors`, `radius`, `shadows` and `gradients` from `@matrimony/config` and the components in `@matrimony/ui` (`HeroBanner`, `PremiumButton`, `StatusBadge`, `InfoCard`, `NavigationShell`). No raw hex values or font names in apps.

### Jira and Confluence (`jira/`)

- Jira project **SCRUM** (team-managed) and Confluence personal space hold the plan. `jira/README.md` explains every command.
- `jira/confluence/` is a local copy of the Confluence planning pages; `jira/snapshots/BOARD.md` is the current board. Refresh them before planning work.
- `REQUIREMENTS.md` files are generated from `jira/plan/brickRequirements.json` by `npm run jira:requirements`. Edit the JSON, not the Markdown.
- Jira write scripts are dry-run by default. Run with `--apply` only when the user asks for Jira to be changed, and every write is logged in `jira/updates/`.
- Credentials for Jira, Confluence and Figma live only in the git-ignored `appsettings.Secrets.json` at the repo root (template: `appsettings.Secrets.example.json`), read by `scripts/readSecrets.mjs`. Never print, commit or copy the tokens elsewhere, and never put them in the hosts' `appsettings*.json`.
- Stay within the free-plan rate limits: use the throttled client in `jira/scripts/atlassianClient.mjs`, never parallel requests.

## Commands

- Build backend: `dotnet build Matrimony.sln`
- Run API: `dotnet run --project src/Host/Matrimony.Api` (`http://localhost:5001`, Swagger at `/swagger`; migrates the LocalDB database on startup in Development)
- Database: `./scripts/database.ps1 update | add <Name> [-Brick X] | list | script | remove | drop`
- Run MCP server: `dotnet run --project src/Host/Matrimony.Mcp` (`http://localhost:5002/mcp`)
- Install frontend: `npm install` (repo root)
- Run a portal in the browser: `npm run public`, `npm run data-entry`, `npm run metadata` (repo root)
- Run a portal on a device: `npm run android` / `npm run ios` inside `apps/<portal>`
- Typecheck all portals: `npm run typecheck` (repo root)
- Check Expo health: `npx expo-doctor` inside `apps/<portal>`
- Add a frontend dependency: `npx expo install <package>` inside `apps/<portal>` (never plain `npm install`, so versions match the Expo SDK)

## Coding Rules

- **One type per file.** Every class, interface, enum, record and struct goes in its own file, named after the type.
- **No comments.** No `//`, `/* */` or `///` XML doc comments in code or project files. Names must explain the code. MCP `[Description]` attributes are allowed because they are part of the tool contract, not comments.
- **Naming follows English parts of speech:**
  - Methods are verbs or verb phrases: `CreateAsync`, `FindAsync`, `CalculateStatisticsAsync`, `MapToResponse`, `Activate`.
  - Entities are nouns: `MemberProfile`, `InterestRequest`, `BureauBranch`.
  - Classes are nouns or noun phrases: `MemberProfileService`, `MemberProfileMapper`, `ProfileEndpoints`, `InMemoryMemberProfileRepository`.
  - Interfaces describing a capability are adjectives: `ITenantScoped`, `IVerifiable`. Interfaces for a service or repository use the noun: `IMemberProfileService`, `IMemberProfileRepository`.
  - Enums are nouns; enum values are adjectives or nouns: `MemberProfileStatus.Pending`, `Active`, `Archived`.
  - Booleans read as questions: `IsVerified`, `HasPhoto`, `CanChat`.
- Entity names must not equal the brick name (use `MemberProfile`, not `Profile`), to avoid namespace collisions.
- A brick never references another brick. Cross-brick communication goes through contracts or integration events.
- Each brick owns its own SQL Server schema, DbContext and migrations; never query another brick's tables. Tenant-owned entities implement `ITenantScoped`.

### Data layer rules

- Entities derive from `AuditableEntity` and never set audit, soft-delete or `TenantId` fields themselves; `AuditingInterceptor` does it.
- Map entities with an `IEntityTypeConfiguration<T>` class in `Persistence/Configurations/` (one per entity). Enums are stored as strings.
- Repositories query through the brick's DbContext and rely on the global query filters; use `IgnoreQueryFilters()` only for admin or audit features, and say why in the method name.
- After changing an entity or configuration, add a migration for that brick only: `./scripts/database.ps1 add <Name> -Brick <Brick>`, then `./scripts/database.ps1 update`.
- Files under `Persistence/Migrations/` are generated by EF Core and are exempt from the one-type-per-file and no-comments rules. Never edit an applied migration; add a new one.
- REST routes: `/api/<route>`. MCP tool names: `<brick>_<verb>` in snake_case (e.g. `profile_find`), with `ReadOnly = true` on tools that don't change data.

### Frontend rules

- The same rules apply to TypeScript: one exported component, hook, type or interface per file, no comments, and the same naming parts of speech.
- Components and types are PascalCase nouns (`NavigationShell`, `InfoCardProps`); hooks start with `use` (`useDeviceClass`); functions are camelCase verbs (`createBrickClient`, `requestJson`).
- Component props types live in their own file under `types/` (`<Component>Props.ts`).
- Screens use `@matrimony/ui` components and `@matrimony/config` tokens; no raw colors or breakpoints in app code.
- API calls go through `@matrimony/api-client`; never call `fetch` directly from screens.

## Adding a brick

1. Create `src/Bricks/NN.<Brick>/` with the 7 projects above, a `README.md` and a `REQUIREMENTS.md`.
2. Add `<Brick>BusinessLogicRegistration`, `<Brick>InfrastructureRegistration`, `<Brick>ApiRegistration`, `<Brick>Endpoints`, `<Brick>McpRegistration` and `<Brick>Tools`.
3. Reference `.Api` from `Matrimony.Api.csproj` and `.Mcp` from `Matrimony.Mcp.csproj`, then call `Add<Brick>Api()` / `Map<Brick>Endpoints()` and `Add<Brick>Mcp()` / `Add<Brick>Tools()` in each `Program.cs`.
4. Add all 7 projects to `Matrimony.sln` under `src/Bricks/NN.<Brick>`, and add `README.md` and `REQUIREMENTS.md` as solution items of that folder.
5. Add the route to `BrickRoute` in `packages/api-client`.

## Rules for Claude

<!-- Specific instructions on how Claude should work in this repo. e.g.
- Always run tests before saying a task is done.
- Don't add new dependencies without asking.
- Keep changes minimal and focused.
-->

## Notes

- The API host audits with the signed-in user (`HttpUserContext`); the MCP host and design-time tools use `SystemUserContext`. `PlatformTenantContext` is still a placeholder (every request sees all tenants) until tenant resolution (EPIC-10, story JP7-06).
- Payments are simulated: subscribing activates a plan immediately. Razorpay comes with EPIC-17 (story JP2-12).
- The portals keep the session in `localStorage` on web; on native it lives in memory until secure storage is added.
- The Confluence plan recommended PostgreSQL; the project uses SQL Server by decision.
- The MCP server has no authentication or tenant resolution yet; keep it on localhost.
- In Development the API serves plain HTTP on port 5001 and allows CORS from the Expo web dev servers (`Cors:PortalOrigins` in `appsettings.Development.json`, ports 8081-8083).
- Portals read the API address from `EXPO_PUBLIC_API_URL` (default `http://localhost:5001`). Phones and emulators need the computer's LAN address instead of `localhost`.
