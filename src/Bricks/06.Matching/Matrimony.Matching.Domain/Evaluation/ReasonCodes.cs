namespace Matrimony.Matching.Domain.Evaluation;

public static class ReasonCodes
{
    public const string InRange = "IN_RANGE";
    public const string NearRange = "NEAR_RANGE";
    public const string OutOfRange = "OUT_OF_RANGE";
    public const string NoRangeSet = "NO_RANGE_SET";
    public const string ValueInList = "REQUIREMENT_SATISFIED";
    public const string ValueNotInList = "REQUIREMENT_NOT_SATISFIED";
    public const string NoValuesSet = "NO_VALUES_SET";
    public const string ExcludedValuePresent = "EXCLUDED_VALUE_PRESENT";
    public const string ExcludedValueAbsent = "EXCLUDED_VALUE_ABSENT";
    public const string ExceedsRequirement = "EXCEEDS_REQUIREMENT";
    public const string JustBelowRequirement = "JUST_BELOW_REQUIREMENT";
    public const string SameState = "SAME_STATE";
    public const string Unmapped = "VALUE_NOT_MAPPED";
    public const string NotNumeric = "VALUE_NOT_NUMERIC";
    public const string Unknown = "VALUE_UNKNOWN";
    public const string NotDisclosed = "VALUE_NOT_DISCLOSED";
    public const string InformationalOnly = "INFORMATIONAL_ONLY";
    public const string NotInAlgorithm = "FIELD_NOT_IN_ALGORITHM";
    public const string FieldDisabled = "FIELD_DISABLED";
    public const string UnknownExcluded = "UNKNOWN_EXCLUDED";
    public const string UnknownNeedsReview = "UNKNOWN_NEEDS_REVIEW";

    public static string For(string fieldCode, string suffix) => $"{fieldCode.ToUpperInvariant()}_{suffix}";
}
