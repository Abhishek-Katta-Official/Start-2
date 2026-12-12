using Matrimony.Interest.BusinessLogicServices.Mappers;
using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Enums;
using Matrimony.Interest.Domain.Rules;
using Matrimony.Interest.Domain.Values;
using static Matrimony.Interest.Tests.InterestTestData;

namespace Matrimony.Interest.Tests;

public sealed class InterestMessageMapperTests
{
    private static InterestRequest Declined()
    {
        var interest = Send();
        interest.Decline(By(Receiver), new InterestReplyInput("My family has chosen someone else.", "FAMILY_DECISION"), 500);
        return interest;
    }

    [Fact]
    public void TheSenderSeesOnlyTheKindMessage()
    {
        var interest = Declined();
        var decline = Assert.Single(interest.MapToMessages(Sender), message => message.MessageType == nameof(InterestMessageType.Decline));
        Assert.Equal((InterestDeclineReasons.KindMessage, (string?)null), (decline.Text, decline.ReasonCode));
        Assert.Equal((InterestDeclineReasons.KindMessage, (string?)null), (interest.DescribeVisibleReply(Sender), interest.DescribeDeclineReason(Sender)));
    }

    [Fact]
    public void TheReceiverSeesTheChosenReasonAndText()
    {
        var interest = Declined();
        var decline = Assert.Single(interest.MapToMessages(Receiver), message => message.MessageType == nameof(InterestMessageType.Decline));
        Assert.Equal(("My family has chosen someone else.", "FAMILY_DECISION"), (decline.Text, decline.ReasonCode));
        Assert.Equal("FAMILY_DECISION", interest.DescribeDeclineReason(Receiver));
    }

    [Fact]
    public void AnOldDeclineWithoutAMessageStillShowsTheSenderTheKindMessage()
    {
        var interest = Send();
        interest.Decline(By(Receiver), InterestReplyInput.None, 500);
        Assert.Equal(InterestDeclineReasons.KindMessage, interest.DescribeVisibleReply(Sender));
    }
}
