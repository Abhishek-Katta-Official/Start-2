using Matrimony.Interest.Domain.Enums;
using Matrimony.Interest.Domain.Rules;
using static Matrimony.Interest.Tests.InterestTestData;

namespace Matrimony.Interest.Tests;

public sealed class InterestHistoryRulesTests
{
    private static readonly Guid B = Guid.Parse("00000000-0000-0000-0000-0000000000b1");
    private static readonly Guid C = Guid.Parse("00000000-0000-0000-0000-0000000000c1");
    private static readonly Guid D = Guid.Parse("00000000-0000-0000-0000-0000000000d1");
    private static readonly Guid E = Guid.Parse("00000000-0000-0000-0000-0000000000e1");
    private static readonly Guid F = Guid.Parse("00000000-0000-0000-0000-0000000000f1");
    private static readonly Guid G = Guid.Parse("00000000-0000-0000-0000-0000000000a2");

    [Theory]
    [InlineData(InterestRequestStatus.Pending, true)]
    [InlineData(InterestRequestStatus.InformationRequested, true)]
    [InlineData(InterestRequestStatus.ResponseReceived, true)]
    [InlineData(InterestRequestStatus.UnderReview, true)]
    [InlineData(InterestRequestStatus.Accepted, true)]
    [InlineData(InterestRequestStatus.Declined, true)]
    [InlineData(InterestRequestStatus.Withdrawn, false)]
    [InlineData(InterestRequestStatus.Expired, false)]
    [InlineData(InterestRequestStatus.Cancelled, false)]
    [InlineData(InterestRequestStatus.Blocked, false)]
    public void OnlyOpenAcceptedAndDeclinedInterestsCountAsContacted(InterestRequestStatus status, bool isContacted)
    {
        Assert.Equal(isContacted, InterestHistoryRules.IsContacted(status));
    }

    [Fact]
    public void CounterpartsComeFromBothDirectionsAndExcludeClosedRequests()
    {
        var counterparts = InterestHistoryRules.ListCounterparts(Sender,
        [
            (Sender, B, InterestRequestStatus.Pending),
            (C, Sender, InterestRequestStatus.InformationRequested),
            (Sender, D, InterestRequestStatus.Accepted),
            (E, Sender, InterestRequestStatus.Declined),
            (Sender, F, InterestRequestStatus.Withdrawn),
            (G, Sender, InterestRequestStatus.Expired),
        ]);
        Assert.Equal([B, C, D, E], counterparts);
    }

    [Fact]
    public void ACounterpartWithSeveralRequestsAppearsOnce()
    {
        var counterparts = InterestHistoryRules.ListCounterparts(Sender, [(Sender, B, InterestRequestStatus.Declined), (Sender, B, InterestRequestStatus.Pending), (B, Sender, InterestRequestStatus.Accepted)]);
        Assert.Equal([B], counterparts);
    }

    [Fact]
    public void RequestsBetweenOtherMembersAreIgnored()
    {
        Assert.Empty(InterestHistoryRules.ListCounterparts(Sender, [(B, C, InterestRequestStatus.Pending)]));
    }
}
