using Matrimony.Integrations.Jobs;

namespace Matrimony.Integrations.Tests.Jobs;

public sealed class RecurringScheduleReaderTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 24, 10, 20, 30, TimeSpan.Zero);

    [Theory]
    [InlineData("25 * * * *", 270)]
    [InlineData("20 * * * *", 3570)]
    [InlineData("0 * * * *", 2370)]
    [InlineData("*/15 * * * *", 570)]
    [InlineData("30 10 * * *", 570)]
    public void CalculatesTheDelayUntilTheNextRun(string cronExpression, int expectedSeconds) =>
        Assert.Equal(TimeSpan.FromSeconds(expectedSeconds), RecurringScheduleReader.Read(cronExpression)?.CalculateDelayUntilNextRun(Now));

    [Theory]
    [InlineData("60 * * * *")]
    [InlineData("-1 * * * *")]
    [InlineData("0 0 1 * *")]
    public void RejectsSchedulesItCannotRun(string cronExpression) => Assert.Null(RecurringScheduleReader.Read(cronExpression));
}
