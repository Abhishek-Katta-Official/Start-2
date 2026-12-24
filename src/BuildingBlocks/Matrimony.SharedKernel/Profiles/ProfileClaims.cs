namespace Matrimony.SharedKernel.Profiles;

public sealed record ProfileClaims(Guid OwnerUserId, string DisplayName, DateOnly? DateOfBirth, string? Education, string? EducationField, string? Occupation, string? EmploymentType);
