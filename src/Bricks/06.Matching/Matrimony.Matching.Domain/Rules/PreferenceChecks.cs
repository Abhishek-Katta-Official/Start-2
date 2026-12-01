using Matrimony.SharedKernel.Extensions;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Matching.Domain.Rules;

public static class PreferenceChecks
{
    public static bool? Check(string criterion, MatchPreferenceSnapshot preference, MatchProfileSnapshot candidate) =>
        Is(criterion, MustHaveCriteria.Age) ? CheckAge(preference, candidate)
        : Is(criterion, MustHaveCriteria.Height) ? CheckHeight(preference, candidate)
        : Is(criterion, MustHaveCriteria.Religion) ? CheckList(preference.Religions, candidate.Religion)
        : Is(criterion, MustHaveCriteria.MotherTongue) ? CheckList(preference.MotherTongues, candidate.MotherTongue)
        : Is(criterion, MustHaveCriteria.City) ? CheckCity(preference, candidate)
        : Is(criterion, MustHaveCriteria.Education) ? CheckEducation(preference, candidate)
        : Is(criterion, MustHaveCriteria.MaritalStatus) ? CheckList(preference.MaritalStatuses, candidate.MaritalStatus)
        : null;

    public static bool? CheckAge(MatchPreferenceSnapshot preference, MatchProfileSnapshot candidate) =>
        preference.MinAge is null && preference.MaxAge is null ? null : IsWithin(candidate.Age, preference.MinAge, preference.MaxAge);

    public static bool? CheckHeight(MatchPreferenceSnapshot preference, MatchProfileSnapshot candidate) =>
        preference.MinHeightCm is null && preference.MaxHeightCm is null ? null : IsWithin(candidate.HeightCm, preference.MinHeightCm, preference.MaxHeightCm);

    public static bool? CheckCity(MatchPreferenceSnapshot preference, MatchProfileSnapshot candidate) =>
        CheckList(preference.Cities, candidate.City);

    public static bool? CheckEducation(MatchPreferenceSnapshot preference, MatchProfileSnapshot candidate) =>
        CheckList(preference.Educations, candidate.HighestEducation);

    private static bool? CheckList(IReadOnlyList<string> preferred, string? actual) =>
        preferred.Count == 0 ? null : preferred.ContainsIgnoringCase(actual?.Trim());

    private static bool IsWithin(int? value, int? minimum, int? maximum) =>
        value is { } number && (minimum is null || number >= minimum) && (maximum is null || number <= maximum);

    private static bool Is(string criterion, string expected) =>
        string.Equals(criterion, expected, StringComparison.OrdinalIgnoreCase);
}
