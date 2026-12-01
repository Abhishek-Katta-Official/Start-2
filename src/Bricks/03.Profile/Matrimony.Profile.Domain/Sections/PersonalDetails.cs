using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Profile.Domain.Sections;

public sealed record PersonalDetails(int? HeightCm, string? MotherTongue, string? Country, string? State, string? City)
{
    public static PersonalDetails Empty => new(null, null, null, null, null);

    public bool IsComplete => RequiredFields.AreAllPresent(HeightCm, MotherTongue, Country, State, City);

    public IReadOnlyList<string> ListMissingMandatoryFields() => RequiredFields.ListMissing(("Height", HeightCm), ("Mother tongue", MotherTongue), ("Country", Country), ("State", State), ("City", City));

    public PersonalDetails Normalized() =>
        this with { MotherTongue = MotherTongue.TrimToNull(), Country = Country.TrimToNull(), State = State.TrimToNull(), City = City.TrimToNull() };

    public PersonalDetails EnsureValid() =>
        HeightCm is null or (>= 120 and <= 230)
            ? this
            : throw new BusinessRuleException("profile.invalid_height", "Height must be between 120 cm and 230 cm.");
}
