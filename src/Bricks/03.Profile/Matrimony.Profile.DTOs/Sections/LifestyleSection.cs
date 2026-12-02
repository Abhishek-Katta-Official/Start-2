namespace Matrimony.Profile.DTOs.Sections;

public sealed record LifestyleSection(
    string? Religion,
    string? Community,
    string? Caste,
    string? Diet,
    string? Smoking,
    string? Drinking,
    string? AboutMe,
    string? BirthStar = null,
    bool HasHoroscopeOptIn = false,
    string? SubCommunity = null,
    string? Gotra = null,
    string? ReligiousPractice = null,
    string? FitnessLevel = null,
    string? Hobbies = null,
    string? Interests = null);
