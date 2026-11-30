namespace Matrimony.Profile.DTOs.Sections;

public sealed record FamilySection(
    string? FatherName,
    string? FatherOccupation,
    string? MotherName,
    string? MotherOccupation,
    int? SiblingCount,
    string? FamilyType,
    string? FamilyValues);
