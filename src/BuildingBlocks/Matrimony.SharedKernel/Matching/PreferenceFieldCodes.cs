namespace Matrimony.SharedKernel.Matching;

public static class PreferenceFieldCodes
{
    public const string Age = "AGE";
    public const string Height = "HEIGHT_CM";
    public const string MaritalStatus = "MARITAL_STATUS";
    public const string MotherTongue = "MOTHER_TONGUE";
    public const string Religion = "RELIGION";
    public const string EducationLevel = "EDUCATION_LEVEL";
    public const string Qualification = "QUALIFICATION";
    public const string PreferredCity = "PREFERRED_CITY";
    public const string PreferredState = "PREFERRED_STATE";
    public const string Occupation = "OCCUPATION";
    public const string Diet = "DIET";
    public const string Smoking = "SMOKING";
    public const string Drinking = "DRINKING";
    public const string FamilyType = "FAMILY_TYPE";
    public const string FamilyValues = "FAMILY_VALUES";
    public const string Nakshatra = "NAKSHATRA";

    public static readonly IReadOnlyDictionary<string, string> MustHaveCriterionOfField = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        [Age] = MustHaveCriteria.Age,
        [Height] = MustHaveCriteria.Height,
        [Religion] = MustHaveCriteria.Religion,
        [MotherTongue] = MustHaveCriteria.MotherTongue,
        [PreferredCity] = MustHaveCriteria.City,
        [Qualification] = MustHaveCriteria.Education,
        [MaritalStatus] = MustHaveCriteria.MaritalStatus,
    };
}
