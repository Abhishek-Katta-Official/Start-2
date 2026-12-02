using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Values;
using Matrimony.SharedKernel.Matching;
using static Matrimony.Preferences.Domain.Rules.PreferenceFieldFactory;
using static Matrimony.Preferences.Domain.Rules.PreferenceOptionLists;

namespace Matrimony.Preferences.Domain.Rules;

public static class PreferenceFieldCatalogue
{
    private const PreferenceSectionCode Basic = PreferenceSectionCode.Basic;
    private const PreferenceSectionCode Religion = PreferenceSectionCode.Religion;
    private const PreferenceSectionCode Education = PreferenceSectionCode.Education;
    private const PreferenceSectionCode Career = PreferenceSectionCode.Career;
    private const PreferenceSectionCode Location = PreferenceSectionCode.Location;
    private const PreferenceSectionCode Lifestyle = PreferenceSectionCode.Lifestyle;
    private const PreferenceSectionCode Family = PreferenceSectionCode.Family;
    private const PreferenceSectionCode Horoscope = PreferenceSectionCode.Horoscope;

    public static readonly IReadOnlyList<PreferenceFieldDefinition> All =
    [
        Range(PreferenceFieldCodes.Age, Basic, "Preferred age", 10, 18, 80, "Age is calculated from the candidate's date of birth.") with { IsSystem = true, IsRequiredByDefault = true, DefaultMode = PreferenceMatchMode.MustHave, DefaultWeight = 20 },
        Range(PreferenceFieldCodes.Height, Basic, "Preferred height (cm)", 20, 120, 230, "Height is stored in centimetres; the app can show feet and inches.") with { DefaultWeight = 10 },
        Choice(PreferenceFieldCodes.MaritalStatus, Basic, "Marital status", 30, MaritalStatuses, "Choose every marital status you would consider.") with { IsSystem = true, IsRequiredByDefault = true, DefaultMode = PreferenceMatchMode.MustHave, UnknownPolicy = UnknownDataPolicy.Fail },
        Single("CHILDREN_STATUS", Basic, "Children", 40, ChildrenStatuses, "Whether a partner with children is acceptable."),
        Single("GENDER", Basic, "Partner gender", 50, Genders, "Usually taken from your own profile.") with { IsEnabledByDefault = false },
        Codes(PreferenceFieldCodes.MotherTongue, Basic, "Mother tongue", 60, MotherTongues, "Languages spoken at home.") with { UnknownPolicy = UnknownDataPolicy.Fail },

        Codes(PreferenceFieldCodes.Religion, Religion, "Religion", 110, Religions, "Private by default; never shown to other members.") with { IsSensitive = true, UnknownPolicy = UnknownDataPolicy.Fail },
        Codes("COMMUNITY", Religion, "Community", 120, [], "Must belong to a religion you selected.") with { IsSensitive = true, ParentCode = PreferenceFieldCodes.Religion },
        Codes("SUB_COMMUNITY", Religion, "Sub-community", 130, [], "Must belong to a community you selected.") with { IsSensitive = true, ParentCode = "COMMUNITY" },
        Codes("CASTE", Religion, "Caste", 140, [], "Private by default.") with { IsSensitive = true, ParentCode = PreferenceFieldCodes.Religion },
        Codes("SUB_CASTE", Religion, "Sub-caste", 150, [], "Must belong to a caste you selected.") with { IsSensitive = true, ParentCode = "CASTE" },
        Codes("GOTRA", Religion, "Gotra", 160, [], "Often used as an exclusion (same gotra).") with { IsSensitive = true },
        Single("RELIGIOUS_PRACTICE", Religion, "Religious practice", 170, ReligiousPractices, "How religious you would like your partner to be.") with { IsSensitive = true },

        Choice(PreferenceFieldCodes.EducationLevel, Education, "Education level", 210, EducationLevels, "Levels are ranked; they are not compared alphabetically."),
        Codes(PreferenceFieldCodes.Qualification, Education, "Qualification", 220, Qualifications, "Specific degrees you would like.") with { UnknownPolicy = UnknownDataPolicy.Fail },
        Codes("SPECIALIZATION", Education, "Specialization", 230, [], "Field of study, separate from the qualification level."),
        Single("UNIVERSITY_TYPE", Education, "Institution type", 240, UniversityTypes, "Type of college or university."),
        Codes("EDUCATION_COUNTRY", Education, "Education country", 250, Countries, "Where the partner studied."),

        Choice("EMPLOYMENT_TYPE", Career, "Employment type", 310, EmploymentTypes, "Kinds of employment you would consider."),
        Codes(PreferenceFieldCodes.Occupation, Career, "Occupation", 320, [], "Occupations you would like."),
        Codes("INDUSTRY", Career, "Industry", 330, [], "Industries you would like."),
        Single("JOB_LEVEL", Career, "Job seniority", 340, JobLevels, "Seniority of the partner's role."),
        Amount("ANNUAL_INCOME", Career, "Annual income", 350, 1_000_000_000, "Always stored with its currency; a candidate who hides income does not fail automatically.") with { Units = Currencies },
        Single("CURRENCY", Career, "Income currency", 360, Currencies, "Currency for comparing income.") with { Modes = [PreferenceMatchMode.Informational], DefaultMode = PreferenceMatchMode.Informational, IsScorable = false },
        Codes("WORK_COUNTRY", Career, "Preferred work country", 370, Countries, "Where the partner works."),
        Codes("WORK_LOCATION", Career, "Preferred work location", 380, Cities, "City where the partner works."),

        Codes("PREFERRED_COUNTRY", Location, "Preferred country", 410, Countries, "Current country of residence."),
        Codes(PreferenceFieldCodes.PreferredState, Location, "Preferred state", 420, States, "Current state of residence."),
        Codes(PreferenceFieldCodes.PreferredCity, Location, "Preferred city", 430, Cities, "A candidate elsewhere can still qualify if relocation is acceptable.") with { UnknownPolicy = UnknownDataPolicy.Fail },
        Codes("PREFERRED_REGION", Location, "Preferred region", 440, [], "Regions such as South India."),
        new PreferenceFieldDefinition("LOCATION_RADIUS_KM", Location, "Distance from a centre city (km)", PreferenceDataType.Geo, 450) { MinValue = 1, MaxValue = 1000, Suggestions = Cities, IsEnabledByDefault = false, HelpText = "Choose a centre city and a radius. Exact home locations are never shown." },
        Flag("RELOCATION_ACCEPTABLE", Location, "Willing to relocate", 460, "Not inferred from the cities you picked."),
        Codes("NATIVE_LOCATION", Location, "Preferred native place", 470, Cities, "Native place, separate from where the partner lives now."),
        Flag("NRI_ACCEPTABLE", Location, "NRI candidates acceptable", 480, "Whether candidates living abroad are acceptable."),

        Choice(PreferenceFieldCodes.Diet, Lifestyle, "Diet", 510, Diets, "Undisclosed diet never counts against a candidate."),
        Choice(PreferenceFieldCodes.Smoking, Lifestyle, "Smoking", 520, Habits, "Undisclosed habits never count against a candidate."),
        Choice(PreferenceFieldCodes.Drinking, Lifestyle, "Drinking", 530, Habits, "Undisclosed habits never count against a candidate."),
        Choice("FITNESS_LEVEL", Lifestyle, "Fitness", 540, FitnessLevels, "How active you would like your partner to be."),
        Codes("HOBBIES", Lifestyle, "Hobbies", 550, [], "Shared hobbies."),
        Codes("LANGUAGES", Lifestyle, "Languages", 560, MotherTongues, "Languages the partner speaks."),
        Codes("LIFESTYLE_VALUES", Lifestyle, "Lifestyle values", 570, [], "Values that matter to you."),

        Choice(PreferenceFieldCodes.FamilyType, Family, "Family type", 610, FamilyTypes, "Optional."),
        Choice("FAMILY_STATUS", Family, "Family status", 620, FamilyStatuses, "Optional; never assumed from occupation or location."),
        Choice(PreferenceFieldCodes.FamilyValues, Family, "Family values", 630, FamilyValues, "Optional."),
        Codes("FAMILY_LOCATION", Family, "Family location", 640, Cities, "Where the partner's family lives."),
        Note("FAMILY_DESCRIPTION", Family, "Family expectations", 650, "Free text is saved for reference and never used as a search filter."),

        Flag("HOROSCOPE_REQUIRED", Horoscope, "Horoscope available", 710, "Optional and off by default.") with { IsEnabledByDefault = false },
        Choice("RASHI", Horoscope, "Rashi", 720, Rashis, "Optional and off by default.") with { IsEnabledByDefault = false },
        Choice(PreferenceFieldCodes.Nakshatra, Horoscope, "Nakshatra", 730, Nakshatras, "Optional and off by default.") with { IsEnabledByDefault = false },
        Choice("MANGLIK_STATUS", Horoscope, "Manglik status", 740, ManglikStatuses, "Unknown birth details stay unknown; they are never treated as compatible.") with { IsEnabledByDefault = false },
        Range("HOROSCOPE_COMPATIBILITY", Horoscope, "Minimum compatibility score (out of 36)", 750, 0, 36, "Matching calculates compatibility; this is only the minimum you accept.") with { IsEnabledByDefault = false, UnknownPolicy = UnknownDataPolicy.Review, Operators = [PreferenceOperator.GreaterThan] },
        Flag("HOROSCOPE_MATCH_REQUIRED", Horoscope, "Horoscope matching required", 760, "Optional and off by default.") with { IsEnabledByDefault = false },
    ];

    private static readonly Dictionary<string, PreferenceFieldDefinition> ByCode = All.ToDictionary(field => field.Code, StringComparer.OrdinalIgnoreCase);

    public static PreferenceFieldDefinition? Find(string? code) => code is not null && ByCode.TryGetValue(code, out var field) ? field : null;

    public static bool Exists(string? code) => Find(code) is not null;
}
