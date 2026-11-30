# 15 - Payment

**Group:** Commerce
**Project:** `Matrimony.Modules.Payment`
**Route prefix:** `/api/payments`

## Responsibility

Checkout, payment gateway integration (Razorpay / Stripe), invoices, refunds and webhooks.

## Folder structure

| Folder | Contents |
|--------|----------|
| `Domain/` | Entities, value objects, domain events and business rules. No dependencies on other layers. |
| `Application/` | Use cases (commands/queries), DTOs, validators and interfaces for infrastructure. |
| `Infrastructure/` | EF Core / PostgreSQL persistence, external service clients, background jobs. |
| `Endpoints/` | Minimal API endpoints for this module. |
| `PaymentModule.cs` | `IModule` implementation: registers services and maps endpoints. |

## Rules

- Other modules must not reference this project directly. Communicate through public contracts or integration events.
- Keep data in this module's own database schema (`payments`).
