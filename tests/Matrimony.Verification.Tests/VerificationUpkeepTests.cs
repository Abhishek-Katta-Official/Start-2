using Matrimony.SharedKernel.Verification;
using static Matrimony.Verification.Tests.VerificationDesk;

namespace Matrimony.Verification.Tests;

public sealed class VerificationUpkeepTests
{
    private readonly VerificationDesk desk = new();

    [Fact]
    public async Task AJobCheckEndsAfterTwelveMonths()
    {
        await desk.DecideAsync((await desk.SubmitAsync(VerificationTypeCodes.Employment)).Id, "Approve");
        desk.Time.Now = desk.Time.Now.AddMonths(12);
        Assert.Empty(await desk.Badges.ListCurrentForAsync(Member, CancellationToken.None));
        await desk.Upkeep.RunAsync(CancellationToken.None);
        Assert.Contains(desk.Store.Outbox, message => message.EventType == VerificationEventTypes.Expired);
        Assert.Single(desk.Store.Results);
    }

    [Fact]
    public async Task TheMemberIsRemindedOnceBeforeAJobCheckEnds()
    {
        await desk.DecideAsync((await desk.SubmitAsync(VerificationTypeCodes.Employment)).Id, "Approve");
        desk.Time.Now = desk.Time.Now.AddMonths(12).AddDays(-20);
        await desk.Upkeep.RunAsync(CancellationToken.None);
        await desk.Upkeep.RunAsync(CancellationToken.None);
        Assert.Single(desk.Store.Outbox, message => message.EventType == VerificationEventTypes.ExpiringSoon);
    }

    [Fact]
    public async Task RenewingKeepsOneBadgeAndTheWholeHistory()
    {
        await desk.DecideAsync((await desk.SubmitAsync(VerificationTypeCodes.Employment)).Id, "Approve");
        desk.Time.Now = desk.Time.Now.AddMonths(12).AddDays(-20);
        await desk.DecideAsync((await desk.SubmitAsync(VerificationTypeCodes.Employment)).Id, "Approve");
        Assert.Equal(desk.Time.Now, Assert.Single(await desk.Badges.ListCurrentForAsync(Member, CancellationToken.None)).VerifiedOn);
        Assert.Equal(2, desk.Store.Results.Count);
    }

    [Fact]
    public async Task DocumentsAreDeletedThirtyDaysAfterTheDecision()
    {
        await desk.DecideAsync((await desk.SubmitAsync()).Id, "Approve");
        await RunUpkeepAfterAsync(29);
        Assert.Single(desk.Storage.Files);
        await RunUpkeepAfterAsync(2);
        Assert.Empty(desk.Storage.Files);
        Assert.Single(await desk.Badges.ListCurrentForAsync(Member, CancellationToken.None));
    }

    [Fact]
    public async Task ACheckCanBeAskedForAgainOnlyOnceItEnds()
    {
        await desk.DecideAsync((await desk.SubmitAsync()).Id, "Approve");
        var types = (await desk.Centre.OpenAsync(Member, CancellationToken.None)).Types.ToDictionary(type => type.Code, type => type.CanRequest);
        Assert.False(types[VerificationTypeCodes.Education]);
        Assert.True(types[VerificationTypeCodes.Age]);
    }

    [Fact]
    public async Task ChangingTheDetailEndsTheBadge()
    {
        await desk.DecideAsync((await desk.SubmitAsync()).Id, "Approve");
        await desk.Watcher.EndOutdatedAsync(Member, CancellationToken.None);
        Assert.Single(await desk.Badges.ListCurrentForAsync(Member, CancellationToken.None));
        desk.Platform.Claims = desk.Platform.Claims with { Education = "Doctorate" };
        await desk.Watcher.EndOutdatedAsync(Member, CancellationToken.None);
        Assert.Empty(await desk.Badges.ListCurrentForAsync(Member, CancellationToken.None));
    }

    [Fact]
    public async Task ADeletionRequestClearsEveryDocument()
    {
        await desk.DecideAsync((await desk.SubmitAsync()).Id, "Approve");
        await desk.SubmitAsync(VerificationTypeCodes.Age);
        await desk.Forgetter.RunAsync(Member, CancellationToken.None);
        Assert.Empty(desk.Storage.Files);
        Assert.All(desk.Store.Cases, item => Assert.Equal("Withdrawn", item.Status.ToString()));
    }

    private Task RunUpkeepAfterAsync(int days)
    {
        desk.Time.Now += TimeSpan.FromDays(days);
        return desk.Upkeep.RunAsync(CancellationToken.None);
    }
}
