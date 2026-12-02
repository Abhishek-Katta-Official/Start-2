# System layer

Bricks own business capabilities. Systems orchestrate business processes across bricks.

```
Portals (Expo, React Query)
API host (ASP.NET Core minimal APIs, JWT)
System layer   src/Systems/NN.<System>/    cross-brick workflows, own workflow records
Brick layer    src/Bricks/NN.<Brick>/      capabilities, entities, business rules
Infrastructure EF Core, SQL Server, file storage, jobs, notifications (integration sockets)
```

## Rules

1. A system never owns a brick's entities and never opens another brick's DbContext. It calls brick service interfaces (`BusinessLogicServices/Interfaces`) and SharedKernel contracts, so brick validation always runs.
2. Bricks never reference systems. Systems react to brick events through the SharedKernel subscriber contracts (`IProfileEventSubscriber`, `IMemberEventSubscriber`).
3. A system owns only its workflow records (cases, steps, transitions, issues) in its own schema.
4. Long workflows don't rely on one transaction. Each brick call commits on its own, the system re-evaluates afterwards, and a failed notification never rolls back a publication.
5. Systems enforce authorization and tenant/branch scope on their own endpoints, and still get every brick rule through the brick services they call.
6. Systems read field rules from the bricks' configuration and never duplicate them.

## Projects per system

| Project | Contains | References |
|---------|----------|------------|
| `Matrimony.<System>.Domain` | `Entities/`, `Enums/`, `Rules/` (workflow definition, evaluator, status rule), `Values/`, `Repositories/` | SharedKernel |
| `Matrimony.<System>.DTOs` | `Requests/`, `Responses/` | none |
| `Matrimony.<System>.BusinessLogicServices` | `Interfaces/`, `Services/`, `Helpers/`, `Mappers/`, event subscribers | Domain, DTOs, participating bricks' BusinessLogicServices, Integrations.Abstractions |
| `Matrimony.<System>.Infrastructure` | `Persistence/` (`<System>DbContext`, own schema, migrations), `Repositories/` | Domain, DataLayer |
| `Matrimony.<System>.Api` | `Endpoints/`, `<System>ApiRegistration` | BusinessLogicServices, DTOs, Infrastructure |

`scripts/database.ps1` covers `src/Systems` as well as the bricks, for example `./scripts/database.ps1 add <Name> -Brick MemberOnboarding`.

## Systems

| # | System | Status | Epic | Details |
|---|--------|--------|------|---------|
| 01 | Member Onboarding & Lifecycle | Built (workflow configuration pending) | EPIC-27, stories SYS1-01 to SYS1-18 | [member-onboarding.md](member-onboarding.md) |
| 02 | Matchmaking & Engagement | Planned | EPIC-28, stories SYS2-01 to SYS2-14 | [docs/gaps/systems.md](../gaps/systems.md) |
| 03 | Bureau Operations | Proposed | — | Tenant, Branch, Matchmaker, Member, CRM, Reporting |
| 04 | Subscription & Revenue | Proposed | — | Subscription, Payment, Member, Tenant, Notification, Reporting |
