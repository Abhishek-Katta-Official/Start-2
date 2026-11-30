# 04 - Preferences

**Group:** Identity & Member
**Project:** `Matrimony.Modules.Preferences`
**Route prefix:** `/api/preferences`

## Responsibility

Partner preferences: age, height, religion/caste, location, education, income. Feeds hard filters in the Matching Engine.

## Folder structure

| Folder | Contents |
|--------|----------|
| `Domain/` | Entities, value objects, domain events and business rules. No dependencies on other layers. |
| `Application/` | Use cases (commands/queries), DTOs, validators and interfaces for infrastructure. |
| `Infrastructure/` | EF Core / PostgreSQL persistence, external service clients, background jobs. |
| `Endpoints/` | Minimal API endpoints for this module. |
| `PreferencesModule.cs` | `IModule` implementation: registers services and maps endpoints. |

## Rules

- Other modules must not reference this project directly. Communicate through public contracts or integration events.
- Keep data in this module's own database schema (`preferences`).
