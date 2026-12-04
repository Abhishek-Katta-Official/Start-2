using Matrimony.Matching.Domain.Scoring;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Matching.Domain.Rules;

public static class MustHaveFilter
{
    public const string ExclusionPrefix = "Excluded:";

    public static bool IsAcceptable(MatchParty member, MatchParty candidate) =>
        AreOppositeGenders(member.Profile, candidate.Profile)
        && ListFailed(member.Preference, candidate.Profile).Count == 0
        && ListFailed(candidate.Preference, member.Profile).Count == 0;

    public static bool AreOppositeGenders(MatchProfileSnapshot first, MatchProfileSnapshot second) =>
        TextComparison.AreDifferent(first.Gender, second.Gender);

    public static IReadOnlyList<string> ListFailed(MatchPreferenceSnapshot preference, MatchProfileSnapshot candidate) =>
        preference.MustHaves
            .Where(criterion => PreferenceChecks.Check(criterion, preference, candidate) == false && !(preference.PassesWhenUnknown(criterion) && CandidateValues.IsUnknown(criterion, candidate)))
            .Concat(preference.ListExclusions().Where(exclusion => CandidateValues.IsExcluded(exclusion, candidate)).Select(exclusion => ExclusionPrefix + exclusion.FieldCode))
            .ToList();
}
