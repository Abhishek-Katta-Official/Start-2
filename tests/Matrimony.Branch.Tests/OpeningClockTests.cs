using Matrimony.Branch.Domain.Rules;
using Matrimony.Branch.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Branch.Tests;

public sealed class OpeningClockTests
{
    private const string India = "Asia/Kolkata";

    private static readonly DateTimeOffset ThursdayAfternoon = new(2026, 12, 24, 9, 0, 0, TimeSpan.Zero);

    [Fact]
    public void An_open_branch_says_when_it_closes()
    {
        var state = OpeningClock.Read(Week(new TimeOnly(10, 0), new TimeOnly(18, 30)), India, ThursdayAfternoon);
        Assert.True(state.IsOpen);
        Assert.Equal(new DateTimeOffset(2026, 12, 24, 13, 0, 0, TimeSpan.Zero), state.ChangesOn);
    }

    [Fact]
    public void A_closed_date_moves_the_next_opening()
    {
        var calendar = Week(new TimeOnly(10, 0), new TimeOnly(14, 0)) with { ClosedDates = [new ClosedDate(new DateOnly(2026, 12, 25), "Christmas")] };
        var state = OpeningClock.Read(calendar, India, ThursdayAfternoon);
        Assert.False(state.IsOpen);
        Assert.Equal(new DateTimeOffset(2026, 12, 26, 4, 30, 0, TimeSpan.Zero), state.ChangesOn);
    }

    [Fact]
    public void A_shift_past_midnight_stays_open_on_the_next_day()
    {
        var calendar = new OpeningCalendar([new OpeningPeriod(DayOfWeek.Wednesday, new TimeOnly(20, 0), new TimeOnly(15, 0))], []);
        Assert.True(OpeningClock.Read(calendar, India, ThursdayAfternoon).IsOpen);
    }

    [Fact]
    public void A_branch_without_hours_is_never_shown_as_open()
    {
        Assert.Equal(OpeningState.Unknown, OpeningClock.Read(new OpeningCalendar([], []), India, ThursdayAfternoon));
    }

    [Fact]
    public void A_branch_that_never_closes_names_no_closing_time()
    {
        var state = OpeningClock.Read(Week(new TimeOnly(0, 0), new TimeOnly(0, 0)), India, ThursdayAfternoon);
        Assert.True(state.IsOpen);
        Assert.Null(state.ChangesOn);
    }

    [Theory]
    [InlineData(9, 12, 11, 15)]
    [InlineData(22, 2, 1, 3)]
    public void Overlapping_periods_are_refused(int firstOpens, int firstCloses, int secondOpens, int secondCloses)
    {
        var secondDay = secondOpens < firstOpens ? DayOfWeek.Sunday : DayOfWeek.Saturday;
        var calendar = new OpeningCalendar([new OpeningPeriod(DayOfWeek.Saturday, new TimeOnly(firstOpens, 0), new TimeOnly(firstCloses, 0)), new OpeningPeriod(secondDay, new TimeOnly(secondOpens, 0), new TimeOnly(secondCloses, 0))], []);
        Assert.Equal("branch.hours_overlap", Assert.Throws<BusinessRuleException>(() => OpeningCalendarRules.Require(calendar)).Code);
    }

    private static OpeningCalendar Week(TimeOnly opensAt, TimeOnly closesAt) =>
        new(Enum.GetValues<DayOfWeek>().Select(day => new OpeningPeriod(day, opensAt, closesAt)).ToList(), []);
}
