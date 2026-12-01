using Matrimony.Matching.Domain.Enums;
using Matrimony.Matching.Domain.Scoring;
using Matrimony.SharedKernel.Extensions;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Matching.Domain.Rules;

public static class DimensionChecks
{
    private const int SimilarAgeYears = 5;

    private static readonly IReadOnlyList<string> RankedPreferences =
        [MustHaveCriteria.Height, MustHaveCriteria.Religion, MustHaveCriteria.MotherTongue, MustHaveCriteria.MaritalStatus];

    public static bool Check(MatchDimension dimension, MatchParty member, MatchParty candidate) =>
        dimension switch
        {
            MatchDimension.Age => PreferenceChecks.CheckAge(member.Preference, candidate.Profile) ?? AreWithinYears(member.Profile.Age, candidate.Profile.Age),
            MatchDimension.Location => PreferenceChecks.CheckCity(member.Preference, candidate.Profile) ?? TextComparison.AreSame(member.Profile.State, candidate.Profile.State),
            MatchDimension.Education => PreferenceChecks.CheckEducation(member.Preference, candidate.Profile) ?? TextComparison.AreSame(member.Profile.HighestEducation, candidate.Profile.HighestEducation),
            MatchDimension.Career => !candidate.Profile.Occupation.IsBlank(),
            MatchDimension.Income => IncomeBands.AreClose(member.Profile.AnnualIncomeRange, candidate.Profile.AnnualIncomeRange),
            MatchDimension.Lifestyle => HaveSimilarLifestyle(member.Profile, candidate.Profile),
            MatchDimension.Family => HaveSimilarFamily(member.Profile, candidate.Profile),
            MatchDimension.Preferences => RankedPreferences.All(criterion => PreferenceChecks.Check(criterion, member.Preference, candidate.Profile) != false),
            _ => HoroscopeCompatibility.AreCompatible(member.Profile, candidate.Profile),
        };

    private static bool AreWithinYears(int? first, int? second) =>
        first is { } firstAge && second is { } secondAge && Math.Abs(firstAge - secondAge) <= SimilarAgeYears;

    private static bool HaveSimilarLifestyle(MatchProfileSnapshot first, MatchProfileSnapshot second) =>
        TextComparison.AreSame(first.Diet, second.Diet)
        && !TextComparison.AreDifferent(first.Smoking, second.Smoking)
        && !TextComparison.AreDifferent(first.Drinking, second.Drinking);

    private static bool HaveSimilarFamily(MatchProfileSnapshot first, MatchProfileSnapshot second) =>
        first.FamilyValues.IsBlank() || second.FamilyValues.IsBlank()
            ? TextComparison.AreSame(first.FamilyType, second.FamilyType)
            : TextComparison.AreSame(first.FamilyValues, second.FamilyValues);
}
