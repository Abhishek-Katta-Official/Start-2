# 15 - Payment

**Group:** Commerce
**Main entity:** `PaymentTransaction`
**REST route:** `/api/payments`
**MCP tool prefix:** `payment_`

## Responsibility

Checkout, payment gateway integration (Razorpay / Stripe), invoices, refunds and webhooks.

Detailed requirements: [REQUIREMENTS.md](REQUIREMENTS.md)

## Projects

| Project | Contains | References |
|---------|----------|------------|
| `Matrimony.Payment.Domain` | `Entities/`, `Enums/`, `Repositories/` (repository interfaces) | SharedKernel |
| `Matrimony.Payment.Models` | `ValueObjects/` used by business logic | none |
| `Matrimony.Payment.DTOs` | `Responses/` (and later `Requests/`) returned to callers | none |
| `Matrimony.Payment.BusinessLogicServices` | `Interfaces/`, `Services/`, `Mappers/`, `PaymentBusinessLogicRegistration` | Domain, Models, DTOs |
| `Matrimony.Payment.Infrastructure` | `Persistence/PaymentDbContext` (schema `payment`, table `PaymentTransactions`), `Persistence/Configurations/`, `Persistence/Migrations/`, `Repositories/` (EF Core, SQL Server), `PaymentInfrastructureRegistration` | Domain, DataLayer |
| `Matrimony.Payment.Api` | `Endpoints/`, `PaymentApiRegistration` | BusinessLogicServices, DTOs, Infrastructure |
| `Matrimony.Payment.Mcp` | `Tools/`, `PaymentMcpRegistration` | BusinessLogicServices, DTOs, Infrastructure |

## REST endpoints

| Method | Route | Service method |
|--------|-------|----------------|
| GET | `/api/payments` | `ListAsync` |
| GET | `/api/payments/{id}` | `FindAsync` |
| POST | `/api/payments` | `CreateAsync` |
| GET | `/api/payments/statistics` | `CalculateStatisticsAsync` |

## MCP tools

| Tool | Read-only | Service method |
|------|-----------|----------------|
| `payment_list` | Yes | `ListAsync` |
| `payment_find` | Yes | `FindAsync` |
| `payment_create` | No | `CreateAsync` |
| `payment_calculate_statistics` | Yes | `CalculateStatisticsAsync` |
