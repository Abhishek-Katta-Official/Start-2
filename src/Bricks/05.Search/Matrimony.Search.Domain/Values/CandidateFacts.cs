namespace Matrimony.Search.Domain.Values;

public sealed record CandidateFacts(
    string? Gender,
    DateOnly? DateOfBirth,
    int? HeightCm,
    string? MaritalStatus,
    bool? HasChildren,
    string? MotherTongue,
    string? Country,
    string? State,
    string? City,
    string? NativePlace,
    string? Religion,
    string? Community,
    string? Caste,
    string? Education,
    string? EducationField,
    string? Occupation,
    string? EmploymentType,
    string? Industry,
    string? WorkCountry,
    string? IncomeRange,
    string? Diet,
    string? Smoking,
    string? Drinking,
    string? FitnessLevel,
    string? FamilyType,
    string? FamilyValues,
    string? FamilyStatus,
    bool HasHoroscope,
    string? Rashi,
    string? Nakshatra,
    string? ManglikStatus,
    bool HasPhoto,
    int CompletionPercent)
{
    public static CandidateFacts Empty => new(null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, false, null, null, null, false, 0);
}
