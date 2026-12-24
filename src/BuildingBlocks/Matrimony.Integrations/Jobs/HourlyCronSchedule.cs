using System.Globalization;

namespace Matrimony.Integrations.Jobs;

public sealed record HourlyCronSchedule(int Minute) : IRecurringSchedule
{
    public string Description => $"hourly at minute {Minute}";

    public static HourlyCronSchedule? Read(string cronExpression) =>
        cronExpression.Split(' ', StringSplitOptions.RemoveEmptyEntries) is [var minuteText, "*", "*", "*", "*"]
        && int.TryParse(minuteText, NumberStyles.None, CultureInfo.InvariantCulture, out var minute) && minute < 60
            ? new HourlyCronSchedule(minute)
            : null;

    public TimeSpan CalculateDelayUntilNextRun(DateTimeOffset now)
    {
        var utcNow = now.ToUniversalTime();
        var run = utcNow.AddTicks(-(utcNow.Ticks % TimeSpan.TicksPerHour)).AddMinutes(Minute);
        return (run > utcNow ? run : run.AddHours(1)) - utcNow;
    }
}
