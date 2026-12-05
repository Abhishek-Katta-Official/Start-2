namespace Matrimony.Integrations.Jobs;

public interface IRecurringSchedule
{
    string Description { get; }

    TimeSpan CalculateDelayUntilNextRun(DateTimeOffset now);
}
