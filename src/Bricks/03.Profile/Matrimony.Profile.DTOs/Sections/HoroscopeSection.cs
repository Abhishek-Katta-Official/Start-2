namespace Matrimony.Profile.DTOs.Sections;

public sealed record HoroscopeSection(
    bool IsAvailable,
    string? BirthTime,
    string? BirthTimeAccuracy,
    string? BirthPlace,
    string? Rashi,
    int? Pada,
    string? ManglikStatus,
    string? Notes);
