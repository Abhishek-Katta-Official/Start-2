using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Profile.Domain.Sections;

public sealed record FamilyDetails(string? FatherName, string? FatherOccupation, string? MotherName, string? MotherOccupation, int? SiblingCount, string? FamilyType, string? FamilyValues)
{
    public static FamilyDetails Empty => new(null, null, null, null, null, null, null);

    public bool IsComplete => (!FatherName.IsBlank() || !MotherName.IsBlank()) && !FamilyType.IsBlank();

    public IReadOnlyList<string> ListMissingMandatoryFields() => [];

    public FamilyDetails Normalized() =>
        this with
        {
            FatherName = FatherName.TrimToNull(),
            FatherOccupation = FatherOccupation.TrimToNull(),
            MotherName = MotherName.TrimToNull(),
            MotherOccupation = MotherOccupation.TrimToNull(),
            SiblingCount = SiblingCount is < 0 ? 0 : SiblingCount,
            FamilyType = FamilyType.TrimToNull(),
            FamilyValues = FamilyValues.TrimToNull(),
        };
}
