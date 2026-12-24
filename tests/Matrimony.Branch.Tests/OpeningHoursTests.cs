using Matrimony.Branch.DTOs.Requests;

namespace Matrimony.Branch.Tests;

public sealed class OpeningHoursTests
{
    [Fact]
    public async Task Saved_hours_are_shown_to_members()
    {
        await using var office = new BranchOffice();
        await SaveAsync(office, new OpeningPeriodRequest("Thursday", "10:00", "18:30"));
        var opening = (await office.Finder.FindAsync(office.Hyderabad.Id, CancellationToken.None))!.Opening;
        Assert.True(opening.IsOpen);
        Assert.Equal(("Thursday", "10:00", "18:30"), (opening.Periods.Single().Day, opening.Periods.Single().OpensAt, opening.Periods.Single().ClosesAt));
    }

    [Theory]
    [InlineData("Someday", "10:00", "18:00", "branch.day_unknown")]
    [InlineData("Monday", "25:00", "18:00", "branch.time_invalid")]
    public async Task Wrong_days_and_times_are_refused(string day, string opensAt, string closesAt, string code)
    {
        await using var office = new BranchOffice();
        Assert.Equal(code, await BranchOffice.RefusalAsync(() => SaveAsync(office, new OpeningPeriodRequest(day, opensAt, closesAt))));
    }

    private static Task SaveAsync(BranchOffice office, params OpeningPeriodRequest[] periods) =>
        office.Desk.SaveHoursAsync(office.HyderabadAdmin, office.Hyderabad.Id, new SaveHoursRequest(periods, [], office.Hyderabad.Revision), CancellationToken.None);
}
