# CLAUDE.md

Project instructions for Claude Code. Claude reads this file automatically at the start of every session in this repository.

## Project Overview

Premium Matrimony + Marriage Bureau Platform. It supports two matchmaking paths: digital self-service matrimony (Path A) and assisted local marriage bureaus with matchmakers (Path B). See [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md).

## Tech Stack

- Backend: .NET 8 (ASP.NET Core minimal APIs), modular monolith
- AI access: MCP server using the official MCP C# SDK (version set once as `McpSdkVersion` in `Directory.Build.props`)
- Frontend: Expo SDK 58 (React 19, React Native 0.88, Expo Router, react-native-web), TypeScript, TanStack React Query, npm workspaces. Each portal runs on web (laptop, tablet, phone browsers), Android and iOS from one codebase.
- Data: PostgreSQL (JSONB), Redis
- Supporting: SignalR, Hangfire, Azure Blob Storage, Razorpay / Stripe, Email / SMS / WhatsApp

## Project Structure

- `Matrimony.sln`: single solution file
- `src/BuildingBlocks/Matrimony.SharedKernel/`: `Entity`, `IDomainEvent`, `ITenantScoped`
- `src/Host/Matrimony.Api/`: REST host, references every brick's `.Api` project
- `src/Host/Matrimony.Mcp/`: MCP host (Streamable HTTP at `/mcp`), references every brick's `.Mcp` project
- `src/Bricks/NN.<Brick>/`: one folder per product brick (20 total), each containing 7 projects, a `README.md` and a `REQUIREMENTS.md`:

| Project | Folders | References |
|---------|---------|------------|
| `Matrimony.<Brick>.Domain` | `Entities/`, `Enums/`, `Repositories/` (interfaces) | SharedKernel |
| `Matrimony.<Brick>.Models` | `ValueObjects/` | none |
| `Matrimony.<Brick>.DTOs` | `Responses/`, `Requests/` | none |
| `Matrimony.<Brick>.BusinessLogicServices` | `Interfaces/`, `Services/`, `Mappers/` | Domain, Models, DTOs |
| `Matrimony.<Brick>.Infrastructure` | `Repositories/` (implementations) | Domain |
| `Matrimony.<Brick>.Api` | `Endpoints/` | BusinessLogicServices, DTOs, Infrastructure |
| `Matrimony.<Brick>.Mcp` | `Tools/` | BusinessLogicServices, DTOs, Infrastructure |

The Api and Mcp projects both call the same BusinessLogicServices interfaces. Business logic lives only in BusinessLogicServices and Domain, never in endpoints or tools.

`REQUIREMENTS.md` in each brick folder is the source of truth for what the brick must do. Read it before changing a brick, and update it when requirements change.

### Frontend (npm workspaces at the repo root)

- `apps/public-portal/`: members and guests (discover, matches, interests, chat, profile)
- `apps/data-entry-portal/`: matchmakers and bureau staff entering and verifying member data
- `apps/metadata-portal/`: platform admins controlling both portals (master data, plans, feature gates, portal settings, tenants)
- `packages/config/` (`@matrimony/config`): colors, breakpoints, spacing, layout tokens
- `packages/ui/` (`@matrimony/ui`): responsive shared components (`NavigationShell`, `ScreenContainer`, `ResponsiveGrid`, `InfoCard`, `BrickStatisticsCard`) and `useDeviceClass`
- `packages/api-client/` (`@matrimony/api-client`): typed client for `Matrimony.Api` and React Query hooks

Each app: `src/app/` holds Expo Router screens (`_layout.tsx` wraps them in `NavigationShell`), `src/constants/` holds the API base URL, navigation items and query client. Packages ship TypeScript source (`"main": "src/index.ts"`); Metro and `tsc` consume it directly.

Responsive rule: `useDeviceClass()` returns `mobile` (< 768 px, bottom tab bar), `tablet` (768-1023 px, top links) or `laptop` (>= 1024 px, sidebar). Never hard-code widths in screens; use the shared components.

### Jira and Confluence (`jira/`)

- Jira project **SCRUM** (team-managed) and Confluence personal space hold the plan. `jira/README.md` explains every command.
- `jira/confluence/` is a local copy of the Confluence planning pages; `jira/snapshots/BOARD.md` is the current board. Refresh them before planning work.
- `REQUIREMENTS.md` files are generated from `jira/plan/brickRequirements.json` by `npm run jira:requirements`. Edit the JSON, not the Markdown.
- Jira write scripts are dry-run by default. Run with `--apply` only when the user asks for Jira to be changed, and every write is logged in `jira/updates/`.
- Credentials live only in the git-ignored `jira/.env`. Never print, commit or copy the token elsewhere.
- Stay within the free-plan rate limits: use the throttled client in `jira/scripts/atlassianClient.mjs`, never parallel requests.

## Commands

- Build backend: `dotnet build Matrimony.sln`
- Run API: `dotnet run --project src/Host/Matrimony.Api` (`http://localhost:5001`, Swagger at `/swagger`)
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
- Each brick owns its own PostgreSQL schema. Tenant-owned entities implement `ITenantScoped`.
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

- Repositories are in-memory (`InMemory<Entity>Repository`) until EF Core / PostgreSQL is added.
- The MCP server has no authentication or tenant resolution yet; keep it on localhost.
- In Development the API serves plain HTTP on port 5001 and allows CORS from the Expo web dev servers (`Cors:PortalOrigins` in `appsettings.Development.json`, ports 8081-8083).
- Portals read the API address from `EXPO_PUBLIC_API_URL` (default `http://localhost:5001`). Phones and emulators need the computer's LAN address instead of `localhost`.
