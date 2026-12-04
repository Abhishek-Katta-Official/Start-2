using Matrimony.SharedKernel.Extensions;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Matching.Domain.Rules;

public static class CandidateValues
{
    public static string? ReadField(string fieldCode, MatchProfileSnapshot candidate) => fieldCode.ToUpperInvariant() switch
    {
        PreferenceFieldCodes.Religion => candidate.Religion,
        PreferenceFieldCodes.MotherTongue => candidate.MotherTongue,
        PreferenceFieldCodes.PreferredCity => candidate.City,
        PreferenceFieldCodes.PreferredState => candidate.State,
        PreferenceFieldCodes.Qualification => candidate.HighestEducation,
        PreferenceFieldCodes.MaritalStatus => candidate.MaritalStatus,
        PreferenceFieldCodes.Occupation => candidate.Occupation,
        PreferenceFieldCodes.Diet => candidate.Diet,
        PreferenceFieldCodes.Smoking => candidate.Smoking,
        PreferenceFieldCodes.Drinking => candidate.Drinking,
        PreferenceFieldCodes.FamilyType => candidate.FamilyType,
        PreferenceFieldCodes.FamilyValues => candidate.FamilyValues,
        PreferenceFieldCodes.Nakshatra => candidate.BirthStar,
        _ => null,
    };

    public static bool IsUnknown(string criterion, MatchProfileSnapshot candidate) => criterion switch
    {
        MustHaveCriteria.Age => candidate.Age is null,
        MustHaveCriteria.Height => candidate.HeightCm is null,
        MustHaveCriteria.Religion => candidate.Religion.IsBlank(),
        MustHaveCriteria.MotherTongue => candidate.MotherTongue.IsBlank(),
        MustHaveCriteria.City => candidate.City.IsBlank(),
        MustHaveCriteria.Education => candidate.HighestEducation.IsBlank(),
        MustHaveCriteria.MaritalStatus => candidate.MaritalStatus.IsBlank(),
        _ => false,
    };

    public static bool IsExcluded(MatchPreferenceExclusion exclusion, MatchProfileSnapshot candidate) =>
        ReadField(exclusion.FieldCode, candidate) is { } value && !value.IsBlank() && exclusion.Values.ContainsIgnoringCase(value.Trim());
}
