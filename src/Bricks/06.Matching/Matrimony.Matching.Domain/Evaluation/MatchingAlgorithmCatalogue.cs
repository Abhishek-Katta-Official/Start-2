using Matrimony.Matching.Domain.Enums;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Matching.Domain.Evaluation;

public static class MatchingAlgorithmCatalogue
{
    public const string InitialVersion = "1.0.0";

    public static readonly MatchingAlgorithmDefinition Initial = new(
        InitialVersion,
        50m,
        [
            new(PreferenceFieldCodes.Age, MatchCategory.Basic, EvaluatorTypes.NumericRange, 20m, PartialTolerance: 1m),
            new(PreferenceFieldCodes.Height, MatchCategory.Basic, EvaluatorTypes.NumericRange, 10m, PartialTolerance: 3m),
            new(PreferenceFieldCodes.MaritalStatus, MatchCategory.Basic, EvaluatorTypes.Lookup, 10m),
            new(PreferenceFieldCodes.MotherTongue, MatchCategory.Language, EvaluatorTypes.Lookup, 10m),
            new(PreferenceFieldCodes.Religion, MatchCategory.Religion, EvaluatorTypes.Lookup, 10m, IsSensitive: true),
            new(PreferenceFieldCodes.EducationLevel, MatchCategory.Education, EvaluatorTypes.EducationLevel, 20m),
            new(PreferenceFieldCodes.Qualification, MatchCategory.Education, EvaluatorTypes.Lookup, 10m),
            new(PreferenceFieldCodes.PreferredCity, MatchCategory.Location, EvaluatorTypes.Location, 15m),
            new(PreferenceFieldCodes.PreferredState, MatchCategory.Location, EvaluatorTypes.Lookup, 10m),
            new(PreferenceFieldCodes.Occupation, MatchCategory.Career, EvaluatorTypes.Lookup, 10m),
            new(PreferenceFieldCodes.Diet, MatchCategory.Lifestyle, EvaluatorTypes.Lookup, 10m),
            new(PreferenceFieldCodes.Smoking, MatchCategory.Lifestyle, EvaluatorTypes.Lookup, 5m),
            new(PreferenceFieldCodes.Drinking, MatchCategory.Lifestyle, EvaluatorTypes.Lookup, 5m),
            new(PreferenceFieldCodes.FamilyType, MatchCategory.Family, EvaluatorTypes.Lookup, 5m),
            new(PreferenceFieldCodes.FamilyValues, MatchCategory.Family, EvaluatorTypes.Lookup, 5m),
            new(PreferenceFieldCodes.Nakshatra, MatchCategory.Horoscope, EvaluatorTypes.Lookup, 5m),
        ]);
}
