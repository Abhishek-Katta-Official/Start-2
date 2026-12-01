using Matrimony.Matching.Domain.Scoring;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Matching.Domain.Rules;

public static class MustHaveFilter
{
    public static bool IsAcceptable(MatchParty member, MatchParty candidate) =>
        AreOppositeGenders(member.Profile, candidate.Profile)
        && ListFailed(member.Preference, candidate.Profile).Count == 0
        && ListFailed(candidate.Preference, member.Profile).Count == 0;

    public static bool AreOppositeGenders(MatchProfileSnapshot first, MatchProfileSnapshot second) =>
        TextComparison.AreDifferent(first.Gender, second.Gender);

    public static IReadOnlyList<string> ListFailed(MatchPreferenceSnapshot preference, MatchProfileSnapshot candidate) =>
        preference.MustHaves.Where(criterion => PreferenceChecks.Check(criterion, preference, candidate) == false).ToList();
}
