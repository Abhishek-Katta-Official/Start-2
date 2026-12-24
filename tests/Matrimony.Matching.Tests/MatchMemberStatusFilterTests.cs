using Matrimony.Matching.BusinessLogicServices.Helpers;

namespace Matrimony.Matching.Tests;

public sealed class MatchMemberStatusFilterTests
{
    [Theory]
    [InlineData("Active", 1)]
    [InlineData("PendingVerification", 1)]
    [InlineData("Suspended", 0)]
    [InlineData("Closed", 0)]
    [InlineData("Inactive", 0)]
    public async Task KeepsOnlyMembersWhoHaveNotStopped(string status, int expectedCount)
    {
        var filter = new MatchMemberStatusFilter(new FixedMemberStatusReader(new Dictionary<Guid, string> { [MatchTestData.Groom.UserId] = status }));
        var kept = await filter.KeepActiveAsync([MatchTestData.Groom], CancellationToken.None);
        Assert.Equal(expectedCount, kept.Count);
    }

    [Fact]
    public async Task KeepsAProfileWithoutAMembershipRecord()
    {
        var filter = new MatchMemberStatusFilter(new FixedMemberStatusReader(new Dictionary<Guid, string>()));
        Assert.Single(await filter.KeepActiveAsync([MatchTestData.Groom], CancellationToken.None));
    }
}
