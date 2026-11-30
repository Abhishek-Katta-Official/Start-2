# 17 - PrivacySafety

**Group:** Trust & Platform
**Project:** `Matrimony.Modules.PrivacySafety`
**Route prefix:** `/api/privacy-safety`

## Responsibility

Photo/contact visibility rules, block and report, contact unlock policy and abuse handling.

## Folder structure

| Folder | Contents |
|--------|----------|
| `Domain/` | Entities, value objects, domain events and business rules. No dependencies on other layers. |
| `Application/` | Use cases (commands/queries), DTOs, validators and interfaces for infrastructure. |
| `Infrastructure/` | EF Core / PostgreSQL persistence, external service clients, background jobs. |
| `Endpoints/` | Minimal API endpoints for this module. |
| `PrivacySafetyModule.cs` | `IModule` implementation: registers services and maps endpoints. |

## Rules

- Other modules must not reference this project directly. Communicate through public contracts or integration events.
- Keep data in this module's own database schema (`privacy_safety`).
