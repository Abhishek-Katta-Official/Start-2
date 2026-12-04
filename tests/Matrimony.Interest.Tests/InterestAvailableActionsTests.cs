using Matrimony.Interest.Domain.Rules;
using Matrimony.Interest.Domain.Values;
using static Matrimony.Interest.Tests.InterestTestData;

namespace Matrimony.Interest.Tests;

public sealed class InterestAvailableActionsTests
{
    private static readonly InterestPolicySettings Settings = InterestPolicySettings.Default;

    [Fact]
    public void TheRecipientCanAcceptDeclineOrAskForInformation()
    {
        Assert.Equal([InterestActionCodes.Accept, InterestActionCodes.Decline, InterestActionCodes.RequestInformation], InterestAvailableActions.For(Send(), Receiver, Settings, Now));
    }

    [Fact]
    public void TheSenderCanRemindOnlyAfterTwoDays()
    {
        var interest = Send();
        Assert.Equal([InterestActionCodes.Withdraw], InterestAvailableActions.For(interest, Sender, Settings, Now));
        Assert.Equal([InterestActionCodes.Withdraw, InterestActionCodes.Remind], InterestAvailableActions.For(interest, Sender, Settings, Now.AddDays(2)));
    }

    [Fact]
    public void TheSenderAnswersAnInformationRequest()
    {
        var interest = Send();
        interest.RequestInformation(By(Receiver), new InterestReplyInput("Tell me more", null), Settings);
        Assert.Contains(InterestActionCodes.RespondInformation, InterestAvailableActions.For(interest, Sender, Settings, Now));
    }

    [Fact]
    public void AClosedInterestHasNoActions()
    {
        var interest = Send();
        interest.Withdraw(By(Sender));
        Assert.Empty(InterestAvailableActions.For(interest, Receiver, Settings, Now));
    }

    [Fact]
    public void SomeoneElseSeesNoActions()
    {
        Assert.Empty(InterestAvailableActions.For(Send(), Guid.NewGuid(), Settings, Now));
    }
}
