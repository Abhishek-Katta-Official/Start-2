namespace Matrimony.Integrations.Jobs;

public sealed record MinuteIntervalCronSchedule(int IntervalMinutes) : IRecurringSchedule
{
    public string Description => $"every {IntervalMinutes} minutes";

    public static MinuteIntervalCronSchedule? Read(string cronExpression) =>
        cronExpression.Split(' ', StringSplitOptions.RemoveEmptyEntries) is [var minuteText, "*", "*", "*", "*"]
        && minuteText.StartsWith("*/", StringComparison.Ordinal)
        && int.TryParse(minuteText[2..], out var interval) && interval is >= 1 and <= 59
            ? new MinuteIntervalCronSchedule(interval)
            : null;

    public TimeSpan CalculateDelayUntilNextRun(DateTimeOffset now)
    {
        var utcNow = now.ToUniversalTime();
        var minuteStart = utcNow.AddTicks(-(utcNow.Ticks % TimeSpan.TicksPerMinute));
        return minuteStart.AddMinutes(IntervalMinutes - (minuteStart.Minute % IntervalMinutes)) - utcNow;
    }
}
