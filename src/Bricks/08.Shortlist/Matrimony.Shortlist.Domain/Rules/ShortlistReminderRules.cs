using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Extensions;
using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Enums;

namespace Matrimony.Shortlist.Domain.Rules;

public static class ShortlistReminderRules
{
    public const string DefaultTimeZoneId = "Asia/Kolkata";

    public const int TitleMaxLength = 120;

    public const int DescriptionMaxLength = 500;

    public const int TimeZoneMaxLength = 64;

    public const int DefaultMaxRemindersPerCandidate = 5;

    public static readonly TimeSpan LongestLeadTime = TimeSpan.FromDays(366);

    public static string NormalizeTitle(string? title) =>
        title.TrimToNull() switch
        {
            null => throw new BusinessRuleException("shortlist.reminder_title_required", "Say what the reminder is for."),
            { Length: > TitleMaxLength } => throw new BusinessRuleException("shortlist.reminder_title_too_long", $"The title can be at most {TitleMaxLength} characters."),
            var trimmed => trimmed,
        };

    public static string? NormalizeDescription(string? description) =>
        description.TrimToNull() is { Length: > DescriptionMaxLength }
            ? throw new BusinessRuleException("shortlist.reminder_description_too_long", $"The details can be at most {DescriptionMaxLength} characters.")
            : description.TrimToNull();

    public static DateTimeOffset EnsureInFuture(DateTimeOffset remindAt, DateTimeOffset now) =>
        remindAt > now && remindAt - now <= LongestLeadTime
            ? remindAt
            : throw new BusinessRuleException("shortlist.invalid_reminder_date", "Pick a reminder time in the future, within the next year.");

    public static string NormalizeTimeZone(string? timeZoneId) =>
        timeZoneId.TrimToNull() switch
        {
            null => DefaultTimeZoneId,
            var trimmed when trimmed.Length <= TimeZoneMaxLength && TimeZoneInfo.TryFindSystemTimeZoneById(trimmed, out _) => trimmed,
            _ => throw new BusinessRuleException("shortlist.invalid_time_zone", $"\"{timeZoneId}\" is not a known time zone."),
        };

    public static void EnsureStatus(ShortlistReminder reminder, params ShortlistReminderStatus[] allowed)
    {
        if (!allowed.Contains(reminder.Status))
        {
            throw new BusinessRuleException("shortlist.reminder_closed", $"This reminder is already {reminder.Status.ToString().ToLowerInvariant()}.");
        }
    }

    public static void EnsureWithinCount(int openCount, int maximum)
    {
        if (openCount >= maximum)
        {
            throw new BusinessRuleException("shortlist.reminder_limit_reached", $"A saved profile can have {maximum} open reminders.");
        }
    }
}
