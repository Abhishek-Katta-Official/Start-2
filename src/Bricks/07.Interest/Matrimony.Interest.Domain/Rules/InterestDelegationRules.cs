using Matrimony.SharedKernel.Matchmaking;

namespace Matrimony.Interest.Domain.Rules;

public static class InterestDelegationRules
{
    public static string RequiredFor(string action) =>
        action is InterestActionCodes.Accept or InterestActionCodes.Decline or InterestActionCodes.RespondInformation
            ? DelegatedActions.AnswerInterests
            : DelegatedActions.SendInterests;
}
