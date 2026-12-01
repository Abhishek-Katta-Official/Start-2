using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Interest.Tests;

public sealed class InterestRequestTests
{
    private static readonly Guid Sender = Guid.Parse("00000000-0000-0000-0000-00000000000a");

    private static readonly Guid Receiver = Guid.Parse("00000000-0000-0000-0000-00000000000b");

    private static readonly DateTimeOffset Now = new(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);

    private static InterestRequest SendDefault() => InterestRequest.Send(Sender, Receiver, "  Hello  ", Sender, Now, 30);

    [Fact]
    public void SendingCreatesASentInterestThatExpiresAfterTheWaitingPeriod()
    {
        var interest = SendDefault();
        Assert.Equal((InterestRequestStatus.Sent, "Hello", Now.AddDays(30)), (interest.Status, interest.Message, interest.ExpiresOn));
    }

    [Fact]
    public void ReceiverCanAccept()
    {
        var interest = SendDefault();
        interest.Accept(Receiver, Receiver, Now.AddDays(1));
        Assert.Equal(InterestRequestStatus.Accepted, interest.Status);
    }

    [Fact]
    public void SenderCannotAcceptTheirOwnInterest()
    {
        var interest = SendDefault();
        Assert.Equal("interest.not_participant", Assert.Throws<BusinessRuleException>(() => interest.Accept(Sender, Sender, Now)).Code);
    }

    [Fact]
    public void AnExpiredInterestCannotBeAccepted()
    {
        var interest = SendDefault();
        Assert.Equal("interest.not_awaiting_reply", Assert.Throws<BusinessRuleException>(() => interest.Accept(Receiver, Receiver, Now.AddDays(31))).Code);
    }

    [Fact]
    public void OnlyTheSenderCanWithdraw()
    {
        var interest = SendDefault();
        Assert.Throws<BusinessRuleException>(() => interest.Withdraw(Receiver, Receiver, Now));
        interest.Withdraw(Sender, Sender, Now);
        Assert.Equal(InterestRequestStatus.Withdrawn, interest.Status);
    }

    [Fact]
    public void ExpiryChangesOnlyDueUnansweredInterests()
    {
        var interest = SendDefault();
        Assert.False(interest.ExpireIfDue(Now.AddDays(29)));
        Assert.True(interest.ExpireIfDue(Now.AddDays(30)));
        Assert.Equal(InterestRequestStatus.Expired, interest.Status);
    }

    [Fact]
    public void SendingToSelfIsRefused() =>
        Assert.Equal("interest.to_self", Assert.Throws<BusinessRuleException>(() => InterestRequest.Send(Sender, Sender, null, Sender, Now, 30)).Code);

    [Fact]
    public void InterestSentByAMatchmakerIsMarkedOnBehalf() =>
        Assert.True(InterestRequest.Send(Sender, Receiver, null, Guid.NewGuid(), Now, 30).IsSentOnBehalf);
}
