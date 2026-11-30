# 12 - Matchmaker

**Group:** Bureau Network
**Project:** `Matrimony.Modules.Matchmaker`
**Route prefix:** `/api/matchmakers`

## Responsibility

Matchmaker staff: assignment to branches and members, profile verification and curated match suggestions.

## Folder structure

| Folder | Contents |
|--------|----------|
| `Domain/` | Entities, value objects, domain events and business rules. No dependencies on other layers. |
| `Application/` | Use cases (commands/queries), DTOs, validators and interfaces for infrastructure. |
| `Infrastructure/` | EF Core / PostgreSQL persistence, external service clients, background jobs. |
| `Endpoints/` | Minimal API endpoints for this module. |
| `MatchmakerModule.cs` | `IModule` implementation: registers services and maps endpoints. |

## Rules

- Other modules must not reference this project directly. Communicate through public contracts or integration events.
- Keep data in this module's own database schema (`matchmakers`).
