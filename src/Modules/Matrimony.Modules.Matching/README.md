# 06 - Matching

**Group:** Discovery & Matching
**Project:** `Matrimony.Modules.Matching`
**Route prefix:** `/api/matching`

## Responsibility

Match Engine: hard filters, compatibility score, horoscope match and matchmaker override. Produces personalized recommendations.

## Folder structure

| Folder | Contents |
|--------|----------|
| `Domain/` | Entities, value objects, domain events and business rules. No dependencies on other layers. |
| `Application/` | Use cases (commands/queries), DTOs, validators and interfaces for infrastructure. |
| `Infrastructure/` | EF Core / PostgreSQL persistence, external service clients, background jobs. |
| `Endpoints/` | Minimal API endpoints for this module. |
| `MatchingModule.cs` | `IModule` implementation: registers services and maps endpoints. |

## Rules

- Other modules must not reference this project directly. Communicate through public contracts or integration events.
- Keep data in this module's own database schema (`matching`).
