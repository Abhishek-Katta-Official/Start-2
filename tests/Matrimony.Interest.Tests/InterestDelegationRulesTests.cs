using Matrimony.Interest.Domain.Rules;
using Matrimony.SharedKernel.Matchmaking;

namespace Matrimony.Interest.Tests;

public sealed class InterestDelegationRulesTests
{
    [Theory]
    [InlineData(InterestActionCodes.Accept, DelegatedActions.AnswerInterests)]
    [InlineData(InterestActionCodes.Decline, DelegatedActions.AnswerInterests)]
    [InlineData(InterestActionCodes.RespondInformation, DelegatedActions.AnswerInterests)]
    [InlineData(InterestActionCodes.Withdraw, DelegatedActions.SendInterests)]
    [InlineData(InterestActionCodes.Remind, DelegatedActions.SendInterests)]
    [InlineData(InterestActionCodes.RequestInformation, DelegatedActions.SendInterests)]
    public void Every_action_needs_its_own_permission(string action, string delegatedAction) =>
        Assert.Equal(delegatedAction, InterestDelegationRules.RequiredFor(action));
}
