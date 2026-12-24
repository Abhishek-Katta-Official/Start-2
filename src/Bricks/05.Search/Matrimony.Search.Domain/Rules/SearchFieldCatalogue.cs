using System.Linq.Expressions;
using Matrimony.Search.Domain.Entities;
using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Values;
using static Matrimony.Search.Domain.Enums.SearchSectionCode;
using static Matrimony.Search.Domain.Rules.SearchFieldCodes;

namespace Matrimony.Search.Domain.Rules;

public static class SearchFieldCatalogue
{
    public static readonly IReadOnlyList<SearchFieldDefinition> All =
    [
        Choice(Gender, Basic, "Gender", Of(document => document.Facts.Gender), 1, "basic.gender", SearchOptionLists.Genders) with { Operators = [SearchOperator.Equals, SearchOperator.In] },
        new(Age, Basic, "Age", SearchDataType.Number, Of(document => document.Facts.DateOfBirth), 2, SearchOperatorSets.Number, "basic.dateOfBirth", MinValue: 18, MaxValue: 80, HelpText: "Calculated from the date of birth on the day you search. The date of birth itself is never shown."),
        new(Height, Basic, "Height (cm)", SearchDataType.Number, Of(document => document.Facts.HeightCm), 3, SearchOperatorSets.Number, "personal.heightCm", IsAdvanced: true, MinValue: 120, MaxValue: 230),
        Choice(MaritalStatus, Basic, "Marital status", Of(document => document.Facts.MaritalStatus), 4, "basic.maritalStatus", SearchOptionLists.MaritalStatuses),
        Flag(HasChildren, Basic, "Has children", Of(document => document.Facts.HasChildren), 5, "basic.numberOfChildren") with { IsAdvanced = true },
        Lookup(MotherTongue, Basic, "Mother tongue", Of(document => document.Facts.MotherTongue), 6, "personal.motherTongue") with { IsAdvanced = true },
        Lookup(ProfileNumber, Basic, "Profile number", Of(document => document.ProfileNumber), 7, "profile.profileNumber") with { Operators = SearchOperatorSets.Exact, HelpText = "Find one profile by its PRF- number." },
        Flag(HasPhoto, Basic, "With photo", Of(document => document.Facts.HasPhoto), 8, "profile.approvedPhotoCount"),
        new(VerifiedDetails, Basic, "Checked details", SearchDataType.Lookup, Of(document => document.VerifiedTypeCodes), 9, SearchOperatorSets.AnyOf, "verification.currentTypes", Options: SearchOptionLists.VerifiedDetails, HelpText: "Shows members whose detail a reviewer compared with a document. Each badge says what was checked and when."),
        new(ActivityLastActive, Activity, "Recently active", SearchDataType.Lookup, Of(document => document.LastActiveOn), 9, SearchOperatorSets.Exact, "identity.lastActiveOn", Options: SearchOptionLists.ActivityDays, HelpText: "Shows members who share their activity. Active within the last 7, 30 or 90 days."),
        Choice(SearchFieldCodes.Religion, SearchSectionCode.Religion, "Religion", Of(document => document.Facts.Religion), 10, "lifestyle.religion", SearchOptionLists.Religions) with { IsSensitive = true },
        Lookup(Community, SearchSectionCode.Religion, "Community", Of(document => document.Facts.Community), 11, "lifestyle.community") with { IsAdvanced = true, IsSensitive = true },
        Lookup(Caste, SearchSectionCode.Religion, "Caste", Of(document => document.Facts.Caste), 12, "lifestyle.caste") with { IsAdvanced = true, IsSensitive = true, IsEnabledByDefault = false },
        Lookup(EducationLevel, Education, "Education", Of(document => document.Facts.Education), 20, "career.highestEducation") with { IsAdvanced = true },
        Lookup(EducationField, Education, "Field of study", Of(document => document.Facts.EducationField), 21, "career.educationField") with { IsAdvanced = true },
        Lookup(Occupation, Career, "Occupation", Of(document => document.Facts.Occupation), 30, "career.occupation") with { IsAdvanced = true },
        Lookup(EmploymentType, Career, "Employment type", Of(document => document.Facts.EmploymentType), 31, "career.employmentType") with { IsAdvanced = true },
        Lookup(Industry, Career, "Industry", Of(document => document.Facts.Industry), 32, "career.industry") with { IsAdvanced = true },
        Lookup(WorkCountry, Career, "Working country", Of(document => document.Facts.WorkCountry), 33, "career.workCountry") with { IsAdvanced = true },
        Lookup(AnnualIncome, Career, "Income range", Of(document => document.Facts.IncomeRange), 34, "career.annualIncomeRange") with { IsAdvanced = true, IsSensitive = true, IsEnabledByDefault = false, Operators = SearchOperatorSets.Choice },
        Lookup(Country, Location, "Country", Of(document => document.Facts.Country), 40, "personal.country"),
        Lookup(State, Location, "State", Of(document => document.Facts.State), 41, "personal.state"),
        Lookup(City, Location, "City", Of(document => document.Facts.City), 42, "personal.city"),
        Lookup(NativePlace, Location, "Native place", Of(document => document.Facts.NativePlace), 43, "family.nativePlace") with { IsAdvanced = true },
        Lookup(Diet, Lifestyle, "Diet", Of(document => document.Facts.Diet), 50, "lifestyle.diet") with { IsAdvanced = true },
        Lookup(Smoking, Lifestyle, "Smoking", Of(document => document.Facts.Smoking), 51, "lifestyle.smoking") with { IsAdvanced = true },
        Lookup(Drinking, Lifestyle, "Drinking", Of(document => document.Facts.Drinking), 52, "lifestyle.drinking") with { IsAdvanced = true },
        Lookup(FitnessLevel, Lifestyle, "Fitness", Of(document => document.Facts.FitnessLevel), 53, "lifestyle.fitnessLevel") with { IsAdvanced = true },
        Lookup(FamilyType, Family, "Family type", Of(document => document.Facts.FamilyType), 60, "family.familyType") with { IsAdvanced = true },
        Lookup(FamilyValues, Family, "Family values", Of(document => document.Facts.FamilyValues), 61, "family.familyValues") with { IsAdvanced = true },
        Lookup(FamilyStatus, Family, "Family status", Of(document => document.Facts.FamilyStatus), 62, "family.familyStatus") with { IsAdvanced = true },
        Flag(HoroscopeAvailable, Horoscope, "Horoscope available", Of(document => document.Facts.HasHoroscope), 70, "horoscope.isAvailable") with { IsAdvanced = true, IsEnabledByDefault = false },
        Lookup(Rashi, Horoscope, "Rashi", Of(document => document.Facts.Rashi), 71, "horoscope.rashi") with { IsAdvanced = true, IsEnabledByDefault = false },
        Lookup(Nakshatra, Horoscope, "Nakshatra", Of(document => document.Facts.Nakshatra), 72, "lifestyle.birthStar") with { IsAdvanced = true, IsEnabledByDefault = false },
        Choice(ManglikStatus, Horoscope, "Manglik status", Of(document => document.Facts.ManglikStatus), 73, "horoscope.manglikStatus", SearchOptionLists.ManglikStatuses) with { IsAdvanced = true, IsEnabledByDefault = false },
        Choice(ProfileStatus, Administration, "Profile status", Of(document => document.ProfileStatus), 80, "profile.status", SearchOptionLists.ProfileStatuses) with { IsStaffOnly = true },
        Choice(MemberStatus, Administration, "Member status", Of(document => document.MemberStatus), 81, "member.status", SearchOptionLists.MemberStatuses) with { IsStaffOnly = true },
    ];

    public static SearchFieldDefinition? Find(string? fieldCode) =>
        All.FirstOrDefault(field => string.Equals(field.Code, fieldCode?.Trim(), StringComparison.OrdinalIgnoreCase));

    private static SearchFieldDefinition Lookup(string code, SearchSectionCode section, string label, LambdaExpression selector, int order, string source) =>
        new(code, section, label, SearchDataType.Lookup, selector, order, SearchOperatorSets.Lookup, source);

    private static SearchFieldDefinition Choice(string code, SearchSectionCode section, string label, LambdaExpression selector, int order, string source, IReadOnlyList<string> options) =>
        new(code, section, label, SearchDataType.Lookup, selector, order, SearchOperatorSets.Choice, source, Options: options);

    private static SearchFieldDefinition Flag(string code, SearchSectionCode section, string label, LambdaExpression selector, int order, string source) =>
        new(code, section, label, SearchDataType.Boolean, selector, order, SearchOperatorSets.Boolean, source, Options: SearchOptionLists.YesNo);

    private static LambdaExpression Of<TValue>(Expression<Func<CandidateSearchDocument, TValue>> selector) => selector;
}
