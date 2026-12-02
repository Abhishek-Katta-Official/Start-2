using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Rules;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Profile.Domain.Sections;

public sealed record BasicDetails(
    string? FirstName,
    string? LastName,
    Gender? Gender,
    DateOnly? DateOfBirth,
    MaritalStatus? MaritalStatus,
    string? MiddleName = null,
    string? DisplayName = null,
    int? NumberOfChildren = null,
    ChildrenLivingWith? ChildrenLivingWith = null)
{
    public static BasicDetails Empty => new(null, null, null, null, null);

    public BasicDetails Normalized() =>
        this with
        {
            FirstName = FirstName.TrimToNull(),
            MiddleName = MiddleName.TrimToNull(),
            LastName = LastName.TrimToNull(),
            DisplayName = DisplayName.TrimToNull(),
            ChildrenLivingWith = NumberOfChildren is > 0 ? ChildrenLivingWith : null,
        };

    public BasicDetails EnsureValid(DateOnly today) => PersonalDetailRules.EnsureValid(this, today);

    public bool DiffersInHighImpactFields(BasicDetails other) =>
        Gender != other.Gender || DateOfBirth != other.DateOfBirth || MaritalStatus != other.MaritalStatus;
}
