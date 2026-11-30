# CLAUDE.md

Project instructions for Claude Code. Claude reads this file automatically at the start of every session in this repository.

## Project Overview

Premium Matrimony + Marriage Bureau Platform. It supports two matchmaking paths: digital self-service matrimony (Path A) and assisted local marriage bureaus with matchmakers (Path B). See [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md).

## Tech Stack

- Backend: .NET 8 (ASP.NET Core minimal APIs), modular monolith
- AI access: MCP server using the official MCP C# SDK (version set once as `McpSdkVersion` in `Directory.Build.props`)
- Frontend (planned): React + TypeScript, React Query, MUI
- Data: PostgreSQL (JSONB), Redis
- Supporting: SignalR, Hangfire, Azure Blob Storage, Razorpay / Stripe, Email / SMS / WhatsApp

## Project Structure

- `Matrimony.sln`: single solution file
- `src/BuildingBlocks/Matrimony.SharedKernel/`: `Entity`, `IDomainEvent`, `ITenantScoped`
- `src/Host/Matrimony.Api/`: REST host, references every brick's `.Api` project
- `src/Host/Matrimony.Mcp/`: MCP host (Streamable HTTP at `/mcp`), references every brick's `.Mcp` project
- `src/Bricks/NN.<Brick>/`: one folder per product brick (20 total), each containing 7 projects and a `README.md`:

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

## Commands

- Build: `dotnet build Matrimony.sln`
- Run API: `dotnet run --project src/Host/Matrimony.Api` (Swagger at `/swagger`)
- Run MCP server: `dotnet run --project src/Host/Matrimony.Mcp` (`http://localhost:5002/mcp`)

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

## Adding a brick

1. Create `src/Bricks/NN.<Brick>/` with the 7 projects above and a `README.md`.
2. Add `<Brick>BusinessLogicRegistration`, `<Brick>InfrastructureRegistration`, `<Brick>ApiRegistration`, `<Brick>Endpoints`, `<Brick>McpRegistration` and `<Brick>Tools`.
3. Reference `.Api` from `Matrimony.Api.csproj` and `.Mcp` from `Matrimony.Mcp.csproj`, then call `Add<Brick>Api()` / `Map<Brick>Endpoints()` and `Add<Brick>Mcp()` / `Add<Brick>Tools()` in each `Program.cs`.
4. Add all 7 projects to `Matrimony.sln` under the group's solution folder.

## Rules for Claude

<!-- Specific instructions on how Claude should work in this repo. e.g.
- Always run tests before saying a task is done.
- Don't add new dependencies without asking.
- Keep changes minimal and focused.
-->

## Notes

- Repositories are in-memory (`InMemory<Entity>Repository`) until EF Core / PostgreSQL is added.
- The MCP server has no authentication or tenant resolution yet; keep it on localhost.
