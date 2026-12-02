namespace Matrimony.Profile.DTOs.Sections;

public sealed record BasicSection(
    string? FirstName,
    string? LastName,
    string? Gender,
    DateOnly? DateOfBirth,
    string? MaritalStatus,
    string? MiddleName = null,
    string? DisplayName = null,
    int? NumberOfChildren = null,
    string? ChildrenLivingWith = null);
