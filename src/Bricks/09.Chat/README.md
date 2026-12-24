# 09 - Chat

**Group:** Engagement
**Main entity:** `ChatMessage`
**REST route:** `/api/chat`
**MCP tool prefix:** `chat_`

## Responsibility

Private conversations between connected members: messages, history, delivered and read state, live delivery and moderation hooks.

Detailed requirements: [REQUIREMENTS.md](REQUIREMENTS.md)

## Projects

| Project | Contains | References |
|---------|----------|------------|
| `Matrimony.Chat.Domain` | `Entities/`, `Enums/`, `Repositories/` (repository interfaces) | SharedKernel |
| `Matrimony.Chat.Models` | `ValueObjects/` used by business logic | none |
| `Matrimony.Chat.DTOs` | `Responses/` (and later `Requests/`) returned to callers | none |
| `Matrimony.Chat.BusinessLogicServices` | `Interfaces/`, `Services/`, `Mappers/`, `ChatBusinessLogicRegistration` | Domain, Models, DTOs |
| `Matrimony.Chat.Infrastructure` | `Persistence/ChatDbContext` (schema `communication`, table `ChatMessages`), `Persistence/Configurations/`, `Persistence/Migrations/`, `Repositories/` (EF Core, SQL Server), `ChatInfrastructureRegistration` | Domain, DataLayer |
| `Matrimony.Chat.Api` | `Controllers/`, `ChatApiRegistration` | BusinessLogicServices, DTOs, Infrastructure |
| `Matrimony.Chat.Mcp` | `Tools/`, `ChatMcpRegistration` | BusinessLogicServices, DTOs, Infrastructure |

## REST endpoints

Every route needs a signed-in user; delegates add `memberUserId`.

| Method | Route | Purpose |
|--------|-------|---------|
| POST, GET | `/api/chat/conversations` | Open a conversation, list mine |
| GET | `/api/chat/conversations/{id}` | One conversation |
| GET, POST | `/api/chat/conversations/{id}/messages` | History (`before`, `after`, `limit`), send |
| PUT, DELETE | `/api/chat/messages/{id}` | Edit (15 minutes) or delete my message |
| POST | `/api/chat/conversations/{id}/read`, `/delivered` | Move my read or delivered sequence |
| PUT | `/api/chat/conversations/{id}/preferences` | Mute, archive, pin |
| POST | `/api/chat/conversations/{id}/close`, `/reports` | Close, report |
| GET | `/api/chat/statistics` | Staff only |

## Live delivery

Events are saved in `ChatOutboxMessages` with the change and dispatched after commit. `ChatRealtimeSubscriber` sends a hint to both participants through `IRealtimePublisher`; hints never carry text or names.

| Topic | Payload | Client reaction |
|-------|---------|-----------------|
| `chat.message_sent` | `conversationId`, `sequence` | Fetch messages after the last held sequence and merge by sequence |
| `chat.messages_delivered` | `conversationId`, `upToSequence` | Refresh the conversation (Sent becomes Delivered) |
| `chat.conversation_changed` | `conversationId` with `status`, or `revisedSequence` after an edit or delete | Refresh the conversation and its messages |

When the connection comes back the client fetches after its last sequence. While it is not connected, the thread polls every 4 seconds and the list every 10 seconds.

## MCP tools

| Tool | Read-only |
|------|-----------|
| `chat_calculate_statistics` | Yes |
