namespace Matrimony.Integrations.Jobs;

public static class RecurringScheduleReader
{
    public static IRecurringSchedule? Read(string cronExpression) =>
        (IRecurringSchedule?)DailyCronSchedule.Read(cronExpression) ?? (IRecurringSchedule?)HourlyCronSchedule.Read(cronExpression) ?? MinuteIntervalCronSchedule.Read(cronExpression);
}
