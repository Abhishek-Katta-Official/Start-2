using System.Globalization;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Matching.Domain.Evaluation;

public static class CandidateFieldReader
{
    public static string? Read(string fieldCode, MatchProfileSnapshot candidate) => fieldCode.ToUpperInvariant() switch
    {
        PreferenceFieldCodes.Age => candidate.Age?.ToString(CultureInfo.InvariantCulture),
        PreferenceFieldCodes.Height => candidate.HeightCm?.ToString(CultureInfo.InvariantCulture),
        PreferenceFieldCodes.MaritalStatus => candidate.MaritalStatus,
        PreferenceFieldCodes.MotherTongue => candidate.MotherTongue,
        PreferenceFieldCodes.Religion => candidate.Religion,
        PreferenceFieldCodes.EducationLevel => candidate.HighestEducation,
        PreferenceFieldCodes.Qualification => candidate.HighestEducation,
        PreferenceFieldCodes.PreferredCity => candidate.City,
        PreferenceFieldCodes.PreferredState => candidate.State,
        PreferenceFieldCodes.Occupation => candidate.Occupation,
        PreferenceFieldCodes.Diet => candidate.Diet,
        PreferenceFieldCodes.Smoking => candidate.Smoking,
        PreferenceFieldCodes.Drinking => candidate.Drinking,
        PreferenceFieldCodes.FamilyType => candidate.FamilyType,
        PreferenceFieldCodes.FamilyValues => candidate.FamilyValues,
        PreferenceFieldCodes.Nakshatra => candidate.HasHoroscopeOptIn ? candidate.BirthStar : DisclosureRules.NotDisclosedValue,
        _ => null,
    };
}
