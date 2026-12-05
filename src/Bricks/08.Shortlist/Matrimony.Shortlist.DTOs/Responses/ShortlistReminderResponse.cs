namespace Matrimony.Shortlist.DTOs.Responses;

public sealed record ShortlistReminderResponse(
    Guid Id,
    Guid ShortlistItemId,
    Guid ShortlistId,
    string ReminderType,
    string Title,
    string? Description,
    DateTimeOffset RemindAt,
    string TimeZoneId,
    string Status,
    DateTimeOffset? SentOn,
    DateTimeOffset? ClosedOn);
