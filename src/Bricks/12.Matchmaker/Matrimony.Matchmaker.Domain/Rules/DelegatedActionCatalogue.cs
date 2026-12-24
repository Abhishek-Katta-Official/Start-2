using Matrimony.Matchmaker.Domain.Values;
using Matrimony.SharedKernel.Matchmaking;

namespace Matrimony.Matchmaker.Domain.Rules;

public static class DelegatedActionCatalogue
{
    public static readonly IReadOnlyList<DelegatedActionDefinition> All =
    [
        new(DelegatedActions.SendInterests, "Send interests for me", "Send, remind and withdraw interests, and ask others for more information."),
        new(DelegatedActions.AnswerInterests, "Answer interests for me", "Accept or decline interests I receive, and answer questions about them."),
        new(DelegatedActions.ManageShortlist, "Manage my shortlist", "See my shortlist, and add or remove profiles.")
    ];

    public static IReadOnlyList<string> Require(IReadOnlyList<string>? codes)
    {
        var isKnown = codes is { Count: > 0 } && codes.All(DelegatedActions.All.Contains);
        return isKnown ? DelegatedActions.All.Where(codes!.Contains).ToList() : throw MatchmakerErrors.Invalid("action_unknown", "Choose at least one of the listed actions.");
    }
}
