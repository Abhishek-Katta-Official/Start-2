namespace Matrimony.Profile.DTOs.Sections;

public sealed record FamilySection(
    string? FatherName,
    string? FatherOccupation,
    string? MotherName,
    string? MotherOccupation,
    int? SiblingCount,
    string? FamilyType,
    string? FamilyValues,
    string? FamilyStatus = null,
    int? BrothersCount = null,
    int? SistersCount = null,
    int? MarriedBrothersCount = null,
    int? MarriedSistersCount = null,
    string? FamilyIncomeRange = null,
    string? NativePlace = null,
    string? Description = null);
