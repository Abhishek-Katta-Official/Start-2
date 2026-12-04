using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Values;
using Matrimony.SharedKernel.Matching;
using static Matrimony.Search.Domain.Rules.SearchFieldCodes;

namespace Matrimony.Search.Domain.Rules;

public static class PreferenceSearchFilters
{
    public static readonly IReadOnlyDictionary<string, string> SearchFieldOfPreferenceField = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["RELIGION"] = Religion, ["COMMUNITY"] = Community, ["CASTE"] = Caste, ["MOTHER_TONGUE"] = MotherTongue, ["MARITAL_STATUS"] = MaritalStatus,
        ["PREFERRED_CITY"] = City, ["PREFERRED_STATE"] = State, ["PREFERRED_COUNTRY"] = Country, ["EDUCATION_LEVEL"] = EducationLevel, ["QUALIFICATION"] = EducationLevel,
        ["OCCUPATION"] = Occupation, ["EMPLOYMENT_TYPE"] = EmploymentType, ["INDUSTRY"] = Industry, ["WORK_COUNTRY"] = WorkCountry, ["DIET"] = Diet,
        ["SMOKING"] = Smoking, ["DRINKING"] = Drinking, ["FITNESS_LEVEL"] = FitnessLevel, ["FAMILY_TYPE"] = FamilyType, ["FAMILY_VALUES"] = FamilyValues,
        ["FAMILY_STATUS"] = FamilyStatus, ["RASHI"] = Rashi, ["NAKSHATRA"] = Nakshatra, ["MANGLIK_STATUS"] = ManglikStatus,
    };

    public static IReadOnlyList<SearchFilter> Build(MatchPreferenceSnapshot preference, string? memberGender) =>
        [.. ListGender(memberGender), .. ListMustHaves(preference), .. ListExclusions(preference)];

    public static IReadOnlyList<string> ListUnsupported(MatchPreferenceSnapshot preference) =>
        preference.ListExclusions().Where(exclusion => !SearchFieldOfPreferenceField.ContainsKey(exclusion.FieldCode)).Select(exclusion => $"{exclusion.FieldCode} exclusion is not searchable").ToList();

    public static string? OppositeGender(string? gender) => gender switch
    {
        "Male" => "Female",
        "Female" => "Male",
        _ => null,
    };

    private static IEnumerable<SearchFilter> ListGender(string? memberGender) =>
        OppositeGender(memberGender) is { } wanted ? [new SearchFilter(Gender, SearchOperator.Equals, [wanted])] : [];

    private static IEnumerable<SearchFilter> ListMustHaves(MatchPreferenceSnapshot preference) =>
        new[]
        {
            Range(preference, MustHaveCriteria.Age, Age, preference.MinAge, preference.MaxAge, 18, 80),
            Range(preference, MustHaveCriteria.Height, Height, preference.MinHeightCm, preference.MaxHeightCm, 120, 230),
            Among(preference, MustHaveCriteria.Religion, Religion, preference.Religions),
            Among(preference, MustHaveCriteria.MotherTongue, MotherTongue, preference.MotherTongues),
            Among(preference, MustHaveCriteria.City, City, preference.Cities),
            Among(preference, MustHaveCriteria.Education, EducationLevel, preference.Educations),
            Among(preference, MustHaveCriteria.MaritalStatus, MaritalStatus, preference.MaritalStatuses),
        }
        .OfType<SearchFilter>();

    private static IEnumerable<SearchFilter> ListExclusions(MatchPreferenceSnapshot preference) =>
        preference.ListExclusions()
            .Where(exclusion => SearchFieldOfPreferenceField.ContainsKey(exclusion.FieldCode) && exclusion.Values.Count > 0)
            .Select(exclusion => new SearchFilter(SearchFieldOfPreferenceField[exclusion.FieldCode], SearchOperator.NotIn, exclusion.Values, IncludeUnknown: true));

    private static SearchFilter? Range(MatchPreferenceSnapshot preference, string criterion, string fieldCode, int? minimum, int? maximum, int floor, int ceiling) =>
        IsMustHave(preference, criterion) && (minimum ?? maximum) is not null
            ? new SearchFilter(fieldCode, SearchOperator.Between, [], Math.Clamp(minimum ?? floor, floor, ceiling), Math.Clamp(maximum ?? ceiling, floor, ceiling), preference.PassesWhenUnknown(criterion))
            : null;

    private static SearchFilter? Among(MatchPreferenceSnapshot preference, string criterion, string fieldCode, IReadOnlyList<string> values) =>
        IsMustHave(preference, criterion) && values.Count > 0 ? new SearchFilter(fieldCode, SearchOperator.In, values, IncludeUnknown: preference.PassesWhenUnknown(criterion)) : null;

    private static bool IsMustHave(MatchPreferenceSnapshot preference, string criterion) => preference.MustHaves.Contains(criterion, StringComparer.OrdinalIgnoreCase);
}
