using Matrimony.Profile.Domain.Rules;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Profile.Domain.Sections;

public sealed record FamilyDetails(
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
    string? Description = null)
{
    public static FamilyDetails Empty => new(null, null, null, null, null, null, null);

    public FamilyDetails Normalized() =>
        this with
        {
            FatherName = FatherName.TrimToNull(),
            FatherOccupation = FatherOccupation.TrimToNull(),
            MotherName = MotherName.TrimToNull(),
            MotherOccupation = MotherOccupation.TrimToNull(),
            SiblingCount = BrothersCount is null && SistersCount is null ? SiblingCount : (BrothersCount ?? 0) + (SistersCount ?? 0),
            FamilyType = FamilyType.TrimToNull(),
            FamilyValues = FamilyValues.TrimToNull(),
            FamilyStatus = FamilyStatus.TrimToNull(),
            FamilyIncomeRange = FamilyIncomeRange.TrimToNull(),
            NativePlace = NativePlace.TrimToNull(),
            Description = Description.TrimToNull(),
        };

    public FamilyDetails EnsureValid() => FamilyDetailRules.EnsureValid(this);
}
