using Matrimony.Profile.Domain.Enums;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Profile.Domain.Sections;

public sealed record BasicDetails(string? FirstName, string? LastName, Gender? Gender, DateOnly? DateOfBirth, MaritalStatus? MaritalStatus)
{
    public static BasicDetails Empty => new(null, null, null, null, null);

    public bool IsComplete => RequiredFields.AreAllPresent(FirstName, LastName, Gender, DateOfBirth, MaritalStatus);

    public IReadOnlyList<string> ListMissingMandatoryFields() => RequiredFields.ListMissing(("First name", FirstName), ("Last name", LastName), ("Gender", Gender), ("Date of birth", DateOfBirth), ("Marital status", MaritalStatus));

    public BasicDetails Normalized() =>
        this with { FirstName = FirstName.TrimToNull(), LastName = LastName.TrimToNull() };
}
