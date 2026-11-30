# 14 - Subscription

**Group:** Commerce
**Main entity:** `PlanSubscription`
**REST route:** `/api/subscriptions`
**MCP tool prefix:** `subscription_`

## Responsibility

Plans (Free to Luxury) and bureau service subscriptions; feature gates enforced across every brick.

Detailed requirements: [REQUIREMENTS.md](REQUIREMENTS.md)

## Projects

| Project | Contains | References |
|---------|----------|------------|
| `Matrimony.Subscription.Domain` | `Entities/`, `Enums/`, `Repositories/` (repository interfaces) | SharedKernel |
| `Matrimony.Subscription.Models` | `ValueObjects/` used by business logic | none |
| `Matrimony.Subscription.DTOs` | `Responses/` (and later `Requests/`) returned to callers | none |
| `Matrimony.Subscription.BusinessLogicServices` | `Interfaces/`, `Services/`, `Mappers/`, `SubscriptionBusinessLogicRegistration` | Domain, Models, DTOs |
| `Matrimony.Subscription.Infrastructure` | `Persistence/SubscriptionDbContext` (schema `commerce`, table `PlanSubscriptions`), `Persistence/Configurations/`, `Persistence/Migrations/`, `Repositories/` (EF Core, SQL Server), `SubscriptionInfrastructureRegistration` | Domain, DataLayer |
| `Matrimony.Subscription.Api` | `Endpoints/`, `SubscriptionApiRegistration` | BusinessLogicServices, DTOs, Infrastructure |
| `Matrimony.Subscription.Mcp` | `Tools/`, `SubscriptionMcpRegistration` | BusinessLogicServices, DTOs, Infrastructure |

## REST endpoints

| Method | Route | Service method |
|--------|-------|----------------|
| GET | `/api/subscriptions` | `ListAsync` |
| GET | `/api/subscriptions/{id}` | `FindAsync` |
| POST | `/api/subscriptions` | `CreateAsync` |
| GET | `/api/subscriptions/statistics` | `CalculateStatisticsAsync` |

## MCP tools

| Tool | Read-only | Service method |
|------|-----------|----------------|
| `subscription_list` | Yes | `ListAsync` |
| `subscription_find` | Yes | `FindAsync` |
| `subscription_create` | No | `CreateAsync` |
| `subscription_calculate_statistics` | Yes | `CalculateStatisticsAsync` |
