# 09 - Chat

**Group:** Engagement
**Main entity:** `ChatMessage`
**REST route:** `/api/chat`
**MCP tool prefix:** `chat_`

## Responsibility

Real-time chat between members with accepted interests (SignalR), message history and moderation hooks.

Detailed requirements: [REQUIREMENTS.md](REQUIREMENTS.md)

## Projects

| Project | Contains | References |
|---------|----------|------------|
| `Matrimony.Chat.Domain` | `Entities/`, `Enums/`, `Repositories/` (repository interfaces) | SharedKernel |
| `Matrimony.Chat.Models` | `ValueObjects/` used by business logic | none |
| `Matrimony.Chat.DTOs` | `Responses/` (and later `Requests/`) returned to callers | none |
| `Matrimony.Chat.BusinessLogicServices` | `Interfaces/`, `Services/`, `Mappers/`, `ChatBusinessLogicRegistration` | Domain, Models, DTOs |
| `Matrimony.Chat.Infrastructure` | `Persistence/ChatDbContext` (schema `communication`, table `ChatMessages`), `Persistence/Configurations/`, `Persistence/Migrations/`, `Repositories/` (EF Core, SQL Server), `ChatInfrastructureRegistration` | Domain, DataLayer |
| `Matrimony.Chat.Api` | `Endpoints/`, `ChatApiRegistration` | BusinessLogicServices, DTOs, Infrastructure |
| `Matrimony.Chat.Mcp` | `Tools/`, `ChatMcpRegistration` | BusinessLogicServices, DTOs, Infrastructure |

## REST endpoints

| Method | Route | Service method |
|--------|-------|----------------|
| GET | `/api/chat` | `ListAsync` |
| GET | `/api/chat/{id}` | `FindAsync` |
| POST | `/api/chat` | `CreateAsync` |
| GET | `/api/chat/statistics` | `CalculateStatisticsAsync` |

## MCP tools

| Tool | Read-only | Service method |
|------|-----------|----------------|
| `chat_list` | Yes | `ListAsync` |
| `chat_find` | Yes | `FindAsync` |
| `chat_create` | No | `CreateAsync` |
| `chat_calculate_statistics` | Yes | `CalculateStatisticsAsync` |
