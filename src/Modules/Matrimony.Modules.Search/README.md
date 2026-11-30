# 05 - Search

**Group:** Discovery & Matching
**Project:** `Matrimony.Modules.Search`
**Route prefix:** `/api/search`

## Responsibility

Self-service search and filter over profiles, saved searches, and the matchmaker's database search for the assisted path.

## Folder structure

| Folder | Contents |
|--------|----------|
| `Domain/` | Entities, value objects, domain events and business rules. No dependencies on other layers. |
| `Application/` | Use cases (commands/queries), DTOs, validators and interfaces for infrastructure. |
| `Infrastructure/` | EF Core / PostgreSQL persistence, external service clients, background jobs. |
| `Endpoints/` | Minimal API endpoints for this module. |
| `SearchModule.cs` | `IModule` implementation: registers services and maps endpoints. |

## Rules

- Other modules must not reference this project directly. Communicate through public contracts or integration events.
- Keep data in this module's own database schema (`search`).
