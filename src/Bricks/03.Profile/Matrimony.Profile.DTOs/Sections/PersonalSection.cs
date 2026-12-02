namespace Matrimony.Profile.DTOs.Sections;

public sealed record PersonalSection(int? HeightCm, string? MotherTongue, string? Country, string? State, string? City, string? PhysicalStatus = null, string? Headline = null);
