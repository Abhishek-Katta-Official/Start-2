namespace Matrimony.Integrations.Jobs;

public sealed record DailyCronSchedule(TimeOnly RunsAtUtc) : IRecurringSchedule
{
    public string Description => $"daily at {RunsAtUtc} UTC";

    public static DailyCronSchedule? Read(string cronExpression) =>
        cronExpression.Split(' ', StringSplitOptions.RemoveEmptyEntries) is [var minuteText, var hourText, "*", "*", "*"]
        && int.TryParse(minuteText, out var minute) && minute is >= 0 and < 60
        && int.TryParse(hourText, out var hour) && hour is >= 0 and < 24
            ? new DailyCronSchedule(new TimeOnly(hour, minute))
            : null;

    public TimeSpan CalculateDelayUntilNextRun(DateTimeOffset now)
    {
        var todayRun = new DateTimeOffset(DateOnly.FromDateTime(now.UtcDateTime).ToDateTime(RunsAtUtc), TimeSpan.Zero);
        return (todayRun > now ? todayRun : todayRun.AddDays(1)) - now;
    }
}
