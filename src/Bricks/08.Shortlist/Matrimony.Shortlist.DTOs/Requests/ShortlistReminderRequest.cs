namespace Matrimony.Shortlist.DTOs.Requests;

public sealed record ShortlistReminderRequest(string? ReminderType, string Title, string? Description, DateTimeOffset RemindAt, string? TimeZoneId);
