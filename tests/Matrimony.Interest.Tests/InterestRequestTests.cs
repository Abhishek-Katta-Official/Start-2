using Matrimony.Interest.Domain.Enums;
using Matrimony.Interest.Domain.Values;
using Matrimony.SharedKernel;
using static Matrimony.Interest.Tests.InterestTestData;

namespace Matrimony.Interest.Tests;

public sealed class InterestRequestTests
{
    private static readonly InterestPolicySettings Settings = InterestPolicySettings.Default;

    [Fact]
    public void SendingCreatesAPendingInterestThatExpiresAfterThePolicyPeriod()
    {
        var interest = Send();
        Assert.Equal((InterestRequestStatus.Pending, "Hello, I liked your profile.", Now.AddDays(14), "P1.T0.B0"), (interest.Status, interest.Message, interest.ExpiresOn, interest.PolicyVersion));
    }

    [Fact]
    public void SendingRecordsTheFirstHistoryEntryAndTheIntroduction()
    {
        var interest = Send();
        Assert.Equal((1, InterestRequestStatus.Pending, 1, InterestMessageType.Introduction), (interest.History.Count, interest.History.Single().NewStatus, interest.Messages.Count, interest.Messages.Single().MessageType));
    }

    [Fact]
    public void AMemberCannotSendAnInterestToThemselves()
    {
        var error = Assert.Throws<BusinessRuleException>(() => InterestRequest_SendToSelf());
        Assert.Equal("interest.self_request", error.Code);
    }

    [Fact]
    public void AMessageWithAPhoneNumberIsRefused()
    {
        Assert.Equal("interest.message_contact_details", Assert.Throws<BusinessRuleException>(() => Send("Call me on +91 98765 43210")).Code);
    }

    [Fact]
    public void TheRecipientCanAcceptAndTheReplyIsRecorded()
    {
        var interest = Send();
        interest.Accept(By(Receiver), new InterestReplyInput("Thank you", null), Settings.MaximumMessageLength);
        Assert.Equal((InterestRequestStatus.Accepted, InterestReplyType.Accept, 2), (interest.Status, interest.Replies.Single().ReplyType, interest.History.Count));
    }

    [Fact]
    public void TheSenderCannotAcceptTheirOwnInterest()
    {
        var interest = Send();
        Assert.Equal("interest.not_authorized", Assert.Throws<BusinessRuleException>(() => interest.Accept(By(Sender), InterestReplyInput.None, 500)).Code);
    }

    [Fact]
    public void AnExpiredInterestCannotBeAccepted()
    {
        var interest = Send();
        Assert.Equal("interest.expired", Assert.Throws<BusinessRuleException>(() => interest.Accept(By(Receiver, Now.AddDays(15)), InterestReplyInput.None, 500)).Code);
    }

    [Theory]
    [InlineData(InterestRequestStatus.Declined)]
    [InlineData(InterestRequestStatus.Withdrawn)]
    [InlineData(InterestRequestStatus.Expired)]
    public void AClosedInterestCannotBeAccepted(InterestRequestStatus closedAs)
    {
        var interest = Close(Send(), closedAs);
        Assert.Equal("interest.invalid_transition", Assert.Throws<BusinessRuleException>(() => interest.Accept(By(Receiver, Now.AddDays(1)), InterestReplyInput.None, 500)).Code);
    }

    [Fact]
    public void OnlyTheSenderCanWithdraw()
    {
        var interest = Send();
        Assert.Equal("interest.not_authorized", Assert.Throws<BusinessRuleException>(() => interest.Withdraw(By(Receiver))).Code);
    }

    [Fact]
    public void AnInformationResponseDoesNotEstablishMutualInterest()
    {
        var interest = Send();
        interest.RequestInformation(By(Receiver), new InterestReplyInput("Could you share more about your work?", "career"), Settings);
        interest.RespondInformation(By(Sender), "I lead a design team in Hyderabad.", 500);
        Assert.Equal((InterestRequestStatus.ResponseReceived, null, 3), (interest.Status, interest.ConnectionId, interest.Messages.Count));
    }

    [Fact]
    public void TheRecipientCanAcceptAfterTheInformationResponse()
    {
        var interest = Send();
        interest.RequestInformation(By(Receiver), new InterestReplyInput("More about family?", null), Settings);
        interest.RespondInformation(By(Sender), "We are a family of four.", 500);
        interest.Accept(By(Receiver), InterestReplyInput.None, 500);
        Assert.Equal(InterestRequestStatus.Accepted, interest.Status);
    }

    [Fact]
    public void InformationRequestsAreLimitedByThePolicy()
    {
        var interest = Send(settings: Settings with { MaximumInformationRequests = 1 });
        interest.RequestInformation(By(Receiver), new InterestReplyInput("First question", null), Settings with { MaximumInformationRequests = 1 });
        interest.RespondInformation(By(Sender), "First answer", 500);
        Assert.Equal("interest.information_request_not_allowed", Assert.Throws<BusinessRuleException>(() => interest.RequestInformation(By(Receiver), new InterestReplyInput("Second", null), Settings with { MaximumInformationRequests = 1 })).Code);
    }

    [Fact]
    public void ExpiryIsIdempotent()
    {
        var interest = Send();
        Assert.Equal((true, false, InterestRequestStatus.Expired), (interest.ExpireIfDue(Now.AddDays(14)), interest.ExpireIfDue(Now.AddDays(15)), interest.Status));
    }

    [Fact]
    public void AnAcceptedInterestIsNeverExpired()
    {
        var interest = Send();
        interest.Accept(By(Receiver), InterestReplyInput.None, 500);
        Assert.False(interest.ExpireIfDue(Now.AddDays(30)));
    }

    [Fact]
    public void AManualReminderWaitsTwoDaysAndIsLimited()
    {
        var interest = Send();
        Assert.Throws<BusinessRuleException>(() => interest.Remind(By(Sender, Now.AddDays(1)), Settings));
        interest.Remind(By(Sender, Now.AddDays(2)), Settings);
        Assert.Equal("interest.reminder_not_allowed", Assert.Throws<BusinessRuleException>(() => interest.Remind(By(Sender, Now.AddDays(3)), Settings)).Code);
    }

    [Fact]
    public void TheExpiryReminderIsSentOnce()
    {
        var interest = Send();
        Assert.Equal((false, true, false), (interest.RemindBeforeExpiryIfDue(3, Now.AddDays(10)), interest.RemindBeforeExpiryIfDue(3, Now.AddDays(11)), interest.RemindBeforeExpiryIfDue(3, Now.AddDays(12))));
    }

    [Fact]
    public void ClearingAReviewRestoresThePreviousStatus()
    {
        var interest = Send();
        interest.RequestInformation(By(Receiver), new InterestReplyInput("Question", null), Settings);
        interest.HoldForReview(InterestChange.System(Now, "Reported message"));
        interest.ClearReview(InterestChange.System(Now, "Nothing wrong"));
        Assert.Equal(InterestRequestStatus.InformationRequested, interest.Status);
    }

    [Fact]
    public void CancellingNeedsAReason()
    {
        var interest = Send();
        Assert.Equal("interest.reason_required", Assert.Throws<BusinessRuleException>(() => interest.Cancel(InterestChange.System(Now, " "))).Code);
    }

    [Fact]
    public void ABlockOverridesThePendingWorkflow()
    {
        var interest = Send();
        Assert.Equal((true, InterestRequestStatus.Blocked, false), (interest.BlockIfOpen(InterestChange.System(Now, "Blocked")), interest.Status, interest.BlockIfOpen(InterestChange.System(Now, "Blocked"))));
    }

    private static void InterestRequest_SendToSelf() =>
        Domain.Entities.InterestRequest.Send(new InterestOpening("INT-000002", Sender, null, SharedKernel.Members.MemberPlacement.None, EffectiveInterestPolicy.Default, null), By(Sender));

    private static Domain.Entities.InterestRequest Close(Domain.Entities.InterestRequest interest, InterestRequestStatus closedAs)
    {
        _ = closedAs switch
        {
            InterestRequestStatus.Declined => Run(() => interest.Decline(By(Receiver), InterestReplyInput.None, 500)),
            InterestRequestStatus.Withdrawn => Run(() => interest.Withdraw(By(Sender))),
            _ => interest.ExpireIfDue(Now.AddDays(14)),
        };
        return interest;
    }

    private static bool Run(Action action)
    {
        action();
        return true;
    }
}
