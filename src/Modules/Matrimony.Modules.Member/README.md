# 02 - Member

**Group:** Identity & Member
**Project:** `Matrimony.Modules.Member`
**Route prefix:** `/api/members`

## Responsibility

The member account record: lifecycle status (active, paused, married, deleted), ownership (self, parent, sibling) and tenant affiliation.

## Folder structure

| Folder | Contents |
|--------|----------|
| `Domain/` | Entities, value objects, domain events and business rules. No dependencies on other layers. |
| `Application/` | Use cases (commands/queries), DTOs, validators and interfaces for infrastructure. |
| `Infrastructure/` | EF Core / PostgreSQL persistence, external service clients, background jobs. |
| `Endpoints/` | Minimal API endpoints for this module. |
| `MemberModule.cs` | `IModule` implementation: registers services and maps endpoints. |

## Rules

- Other modules must not reference this project directly. Communicate through public contracts or integration events.
- Keep data in this module's own database schema (`members`).
