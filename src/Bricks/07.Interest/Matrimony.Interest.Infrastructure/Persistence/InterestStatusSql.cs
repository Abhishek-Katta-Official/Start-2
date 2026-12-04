using Matrimony.Interest.Domain.Rules;

namespace Matrimony.Interest.Infrastructure.Persistence;

public static class InterestStatusSql
{
    public static readonly string OpenFilter = $"[Status] IN ({string.Join(", ", InterestLifecycle.Open.Select(status => $"'{status}'"))}) AND [IsDeleted] = 0";

    public const string OpenConnectionFilter = "[Status] IN ('Active', 'Paused') AND [IsDeleted] = 0";

    public const string IdempotencyFilter = "[IdempotencyKey] IS NOT NULL";

    public const string ExpiryReminderFilter = "[ReminderType] = 'BeforeExpiry'";
}
