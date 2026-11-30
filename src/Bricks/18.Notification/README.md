# 18 - Notification

**Group:** Trust & Platform
**Main entity:** `NotificationMessage`
**REST route:** `/api/notifications`
**MCP tool prefix:** `notification_`

## Responsibility

Email, SMS, WhatsApp and in-app notifications; templates and delivery via background jobs (Hangfire).

Detailed requirements: [REQUIREMENTS.md](REQUIREMENTS.md)

## Projects

| Project | Contains | References |
|---------|----------|------------|
| `Matrimony.Notification.Domain` | `Entities/`, `Enums/`, `Repositories/` (repository interfaces) | SharedKernel |
| `Matrimony.Notification.Models` | `ValueObjects/` used by business logic | none |
| `Matrimony.Notification.DTOs` | `Responses/` (and later `Requests/`) returned to callers | none |
| `Matrimony.Notification.BusinessLogicServices` | `Interfaces/`, `Services/`, `Mappers/`, `NotificationBusinessLogicRegistration` | Domain, Models, DTOs |
| `Matrimony.Notification.Infrastructure` | `Persistence/NotificationDbContext` (schema `notification`, table `NotificationMessages`), `Persistence/Configurations/`, `Persistence/Migrations/`, `Repositories/` (EF Core, SQL Server), `NotificationInfrastructureRegistration` | Domain, DataLayer |
| `Matrimony.Notification.Api` | `Endpoints/`, `NotificationApiRegistration` | BusinessLogicServices, DTOs, Infrastructure |
| `Matrimony.Notification.Mcp` | `Tools/`, `NotificationMcpRegistration` | BusinessLogicServices, DTOs, Infrastructure |

## REST endpoints

| Method | Route | Service method |
|--------|-------|----------------|
| GET | `/api/notifications` | `ListAsync` |
| GET | `/api/notifications/{id}` | `FindAsync` |
| POST | `/api/notifications` | `CreateAsync` |
| GET | `/api/notifications/statistics` | `CalculateStatisticsAsync` |

## MCP tools

| Tool | Read-only | Service method |
|------|-----------|----------------|
| `notification_list` | Yes | `ListAsync` |
| `notification_find` | Yes | `FindAsync` |
| `notification_create` | No | `CreateAsync` |
| `notification_calculate_statistics` | Yes | `CalculateStatisticsAsync` |
