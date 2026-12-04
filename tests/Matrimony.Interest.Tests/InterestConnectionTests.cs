using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Enums;
using Matrimony.Interest.Domain.Values;
using Matrimony.SharedKernel;
using static Matrimony.Interest.Tests.InterestTestData;

namespace Matrimony.Interest.Tests;

public sealed class InterestConnectionTests
{
    [Fact]
    public void ReciprocalRequestsShareTheSameCanonicalPair()
    {
        var forward = Send();
        var reverse = InterestRequest.Send(new InterestOpening("INT-000003", Sender, null, SharedKernel.Members.MemberPlacement.None, EffectiveInterestPolicy.Default, null), By(Receiver));
        var (first, second) = (InterestConnection.Establish(forward, Now), InterestConnection.Establish(reverse, Now));
        Assert.Equal((first.MemberAUserId, first.MemberBUserId), (second.MemberAUserId, second.MemberBUserId));
    }

    [Fact]
    public void OnlyAParticipantCanCloseAConnection()
    {
        var connection = InterestConnection.Establish(Send(), Now);
        Assert.Equal("interest.not_authorized", Assert.Throws<BusinessRuleException>(() => connection.Close(By(Guid.NewGuid()))).Code);
    }

    [Fact]
    public void ClosingKeepsTheConnectionRecord()
    {
        var connection = InterestConnection.Establish(Send(), Now);
        connection.Close(By(Receiver).Because("Not moving forward"));
        Assert.Equal((InterestConnectionStatus.Closed, "Not moving forward", Receiver), (connection.Status, connection.ClosureReason, connection.ClosedByUserId));
    }

    [Fact]
    public void ABlockRestrictsAnActiveConnection()
    {
        var connection = InterestConnection.Establish(Send(), Now);
        Assert.Equal((true, InterestConnectionStatus.Blocked, false), (connection.BlockIfOpen(Now), connection.Status, connection.IsOpen));
    }
}
