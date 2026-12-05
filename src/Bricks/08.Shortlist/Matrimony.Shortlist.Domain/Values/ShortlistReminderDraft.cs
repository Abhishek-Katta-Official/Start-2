using Matrimony.Shortlist.Domain.Enums;

namespace Matrimony.Shortlist.Domain.Values;

public sealed record ShortlistReminderDraft(ShortlistReminderType ReminderType, string? Title, string? Description, DateTimeOffset RemindAt, string? TimeZoneId);
