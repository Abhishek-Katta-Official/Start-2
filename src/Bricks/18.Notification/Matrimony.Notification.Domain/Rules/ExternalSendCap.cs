namespace Matrimony.Notification.Domain.Rules;

public sealed record ExternalSendCap(int Limit, TimeSpan Window, bool IsPerGroup = false)
{
    public DateTimeOffset WindowStart(DateTimeOffset now) => now - Window;

    public bool IsReached(int recentSends) => recentSends >= Limit;
}
