using Matrimony.Interest.Domain.Enums;
using Matrimony.Interest.Domain.Rules;
using Matrimony.Interest.Domain.Values;
using Matrimony.SharedKernel;
using static Matrimony.Interest.Tests.InterestTestData;

namespace Matrimony.Interest.Tests;

public sealed class InterestDeclineReasonsTests
{
    [Theory]
    [InlineData("NOT_MY_PREFERENCE", "NOT_MY_PREFERENCE")]
    [InlineData("location", "LOCATION")]
    [InlineData(" Family_Decision ", "FAMILY_DECISION")]
    [InlineData("already_in_talks", "ALREADY_IN_TALKS")]
    [InlineData("Other", "OTHER")]
    public void TheFiveReasonsAreAcceptedCaseInsensitively(string input, string expected)
    {
        Assert.Equal(expected, InterestDeclineReasons.Normalize(input));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void AMissingReasonIsAllowed(string? input)
    {
        Assert.Null(InterestDeclineReasons.Normalize(input));
    }

    [Fact]
    public void AnUnknownReasonIsRefused()
    {
        Assert.Equal("interest.invalid_reason", Assert.Throws<BusinessRuleException>(() => InterestDeclineReasons.Normalize("TOO_TALL")).Code);
    }

    [Fact]
    public void DeclineMessagesAreHiddenOnlyFromTheSender()
    {
        Assert.Equal((true, false, false), (
            InterestDeclineReasons.IsHiddenFrom(InterestMessageType.Decline, Receiver, Sender),
            InterestDeclineReasons.IsHiddenFrom(InterestMessageType.Decline, Receiver, Receiver),
            InterestDeclineReasons.IsHiddenFrom(InterestMessageType.Introduction, Receiver, Sender)));
    }

    [Fact]
    public void DecliningWithAReasonStoresItOnTheReplyAndAMessage()
    {
        var interest = Send();
        interest.Decline(By(Receiver), new InterestReplyInput(null, "location"), 500);
        var reply = Assert.Single(interest.Replies);
        var message = Assert.Single(interest.Messages, item => item.MessageType == InterestMessageType.Decline);
        Assert.Equal((InterestRequestStatus.Declined, "LOCATION", "LOCATION"), (interest.Status, reply.ReasonCode, message.ReasonCode));
    }

    [Fact]
    public void DecliningWithoutAReasonWritesNoDeclineMessage()
    {
        var interest = Send();
        interest.Decline(By(Receiver), InterestReplyInput.None, 500);
        Assert.Equal((InterestRequestStatus.Declined, false), (interest.Status, interest.Messages.Any(item => item.MessageType == InterestMessageType.Decline)));
    }

    [Fact]
    public void DecliningWithAnUnknownReasonLeavesTheInterestOpen()
    {
        var interest = Send();
        Assert.Equal("interest.invalid_reason", Assert.Throws<BusinessRuleException>(() => interest.Decline(By(Receiver), new InterestReplyInput(null, "NOPE"), 500)).Code);
        Assert.Equal(InterestRequestStatus.Pending, interest.Status);
    }
}
