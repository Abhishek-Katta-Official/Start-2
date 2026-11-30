# CLAUDE.md

Project instructions for Claude Code. Claude reads this file automatically at the start of every session in this repository.

## Project Overview

Premium Matrimony + Marriage Bureau Platform. It supports two matchmaking paths: digital self-service matrimony (Path A) and assisted local marriage bureaus with matchmakers (Path B). See [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md).

## Tech Stack

- Backend: .NET 8 (ASP.NET Core minimal APIs), modular monolith, Clean Architecture
- Frontend (planned): React + TypeScript, React Query, MUI
- Data: PostgreSQL (JSONB), Redis
- Supporting: SignalR, Hangfire, Azure Blob Storage, Razorpay / Stripe, Email / SMS / WhatsApp

## Project Structure

- `Matrimony.sln`: single solution file
- `src/BuildingBlocks/Matrimony.SharedKernel/`: shared abstractions (`IModule`, `Entity`, `IDomainEvent`, `ITenantScoped`)
- `src/Host/Matrimony.Api/`: REST API host that registers every module
- `src/Host/Matrimony.Mcp/`: MCP server host (Streamable HTTP at `/mcp`) that registers every module and its MCP tools
- `src/Modules/Matrimony.Modules.<Brick>/`: one project per product brick (20 total), each with `Domain/`, `Application/`, `Infrastructure/`, `Endpoints/` and a `README.md`
- `src/Mcp/Matrimony.Mcp.<Brick>/`: one MCP tools project per brick (20 total), referencing only its own module
- `docs/ARCHITECTURE.md`: user journey, brick list and layered architecture

## Commands

- Build: `dotnet build Matrimony.sln`
- Run API: `dotnet run --project src/Host/Matrimony.Api` (Swagger at `/swagger`)
- Run MCP server: `dotnet run --project src/Host/Matrimony.Mcp` (`http://localhost:5002/mcp`)

## Coding Conventions

- Modules reference only `Matrimony.SharedKernel`, never each other. Cross-module communication goes through contracts or integration events.
- Each module owns its own PostgreSQL schema.
- Tenant-owned entities implement `ITenantScoped`.
- To add a module: implement `IModule`, reference it from `Matrimony.Api.csproj`, and add it to the `modules` array in `Program.cs`.
- MCP tools: one `[McpServerToolType]` class per brick in `Tools/`, tool names prefixed with the brick (e.g. `identity_status`), mark non-mutating tools `ReadOnly = true`. Tools call the module's Application layer; no business logic in tools.
- MCP SDK version is set once in `Directory.Build.props` (`McpSdkVersion`).

## Rules for Claude

<!-- Specific instructions on how Claude should work in this repo. e.g.
- Always run tests before saying a task is done.
- Don't add new dependencies without asking.
- Keep changes minimal and focused.
-->

## Notes

<!-- Anything else Claude should know: gotchas, environment setup, external services, etc. -->
