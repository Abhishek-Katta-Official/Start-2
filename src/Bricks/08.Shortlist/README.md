# 08 - Shortlist

**Group:** Engagement
**Main entities:** `MemberShortlist`, `ShortlistEntry`
**REST route:** `/api/shortlists`
**MCP tool prefix:** `shortlist_`

## Responsibility

Members privately save, organise, compare and follow up the candidates they are considering. The candidate is never told. Detailed requirements: [REQUIREMENTS.md](REQUIREMENTS.md). Open work: [docs/gaps/shortlist-brick.md](../../../docs/gaps/shortlist-brick.md).

## Projects

| Project | Contains | References |
|---------|----------|------------|
| `Matrimony.Shortlist.Domain` | `Entities/` (`MemberShortlist`, `ShortlistEntry`, `ShortlistNote`, `ShortlistTag`, `ShortlistItemTag`, `ShortlistReminder`, `ShortlistActivity`, `ShortlistOutboxMessage`, `ShortlistSettings`), `Enums/`, `Rules/`, `Values/`, `Repositories/` | SharedKernel |
| `Matrimony.Shortlist.Models` | `ValueObjects/` | none |
| `Matrimony.Shortlist.DTOs` | `Requests/`, `Responses/` | none |
| `Matrimony.Shortlist.BusinessLogicServices` | `Interfaces/`, `Services/`, `Helpers/`, `Mappers/`, `ShortlistBusinessLogicRegistration` | Domain, Models, DTOs, Integrations.Abstractions |
| `Matrimony.Shortlist.Infrastructure` | `Persistence/ShortlistDbContext` (schema `engagement`), `Configurations/`, `Migrations/`, `Repositories/`, `ShortlistUnitOfWork` | Domain, DataLayer |
| `Matrimony.Shortlist.Api` | `Endpoints/`, `ShortlistApiRegistration` | BusinessLogicServices, DTOs, Infrastructure |
| `Matrimony.Shortlist.Mcp` | `Tools/`, `ShortlistMcpRegistration` | BusinessLogicServices, DTOs, Infrastructure |

## How it works

- Every member has one default list ("My Shortlist") and up to `MaxShortlists` named lists. A candidate appears at most once per list.
- Candidate data comes only through SharedKernel contracts: `IMatchProfileSource` (published profiles), `IMemberBlockReader` (blocks in both directions), `IInterestConnectionReader` (income and horoscope in comparison only when connected), `IMatchScoreReader` (compatibility, optional), `IMembershipTierReader` (free or paid size limit).
- Every change writes a `ShortlistActivity` and a `ShortlistOutboxMessage` in the same save. `ShortlistOutboxDispatcher` publishes to `IShortlistEventSubscriber`s after commit; payloads never contain note text.
- `ShortlistSchedule` sends due reminders every five minutes (`shortlist.reminder` in-app notification) and sweeps the outbox nightly at 02:30 UTC.
- On `MemberDeletionRequested` the member's lists and other members' entries for them are removed and open reminders cancelled.
- Stale writes return 409 `shortlist.concurrent_change`; rule failures return 400 with `shortlist.*` codes.

## REST endpoints

| Method | Route | Purpose |
|--------|-------|---------|
| GET, POST, DELETE | `/api/shortlists`, `/api/shortlists/{candidateUserId}` | Default list (older flat contract) |
| GET, POST | `/api/shortlists/lists` | List and create named shortlists |
| GET, PUT, DELETE | `/api/shortlists/lists/{id}` | Read, rename, delete |
| POST | `/api/shortlists/lists/{id}/archive`, `/restore` | Archive and restore (archive cancels reminders) |
| PUT | `/api/shortlists/lists/reorder`, `/lists/{id}/items/reorder` | Order lists and items |
| GET, POST | `/api/shortlists/lists/{id}/items` | Items with `tagId`, `priority`, `reviewStatus`, `sort`, `page`, `pageSize` |
| GET, PUT, DELETE | `/api/shortlists/lists/items/{itemId}` | Item, priority / review status / order, remove |
| GET | `/api/shortlists/lists/items/{itemId}/activity` | Activity history |
| GET, POST / PUT, DELETE | `/api/shortlists/lists/items/{itemId}/notes`, `/lists/notes/{noteId}` | Private notes |
| GET, POST / PUT, DELETE | `/api/shortlists/lists/tags`, `/lists/tags/{tagId}` | Tags |
| POST, DELETE | `/api/shortlists/lists/items/{itemId}/tags/{tagId}` | Assign and unassign a tag |
| GET | `/api/shortlists/lists/reminders?includeClosed=` | Reminders |
| POST / PUT, DELETE | `/api/shortlists/lists/items/{itemId}/reminders`, `/lists/reminders/{id}` | Schedule, reschedule, cancel |
| POST | `/api/shortlists/lists/reminders/{id}/complete`, `/dismiss` | Close a reminder |
| POST, GET | `/api/shortlists/lists/compare`, `/lists/compare/fields` | Compare 2 to 4 items; field catalogue |
| GET, PUT | `/api/shortlists/settings` | Limits and feature switches (PlatformAdmin to change) |
| GET, POST, DELETE | `/api/shortlists/members/{memberUserId}` | Staff acting for assisted members (default list) |

## MCP tools

| Tool | Read-only |
|------|-----------|
| `shortlist_list` | Yes |
| `shortlist_list_lists` | Yes |
| `shortlist_list_items` | Yes |
| `shortlist_list_reminders` | Yes |
| `shortlist_compare` | Yes |
| `shortlist_read_settings` | Yes |
| `shortlist_calculate_statistics` | Yes |
