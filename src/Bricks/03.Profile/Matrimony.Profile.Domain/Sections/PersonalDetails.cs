using Matrimony.Profile.Domain.Rules;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Profile.Domain.Sections;

public sealed record PersonalDetails(
    int? HeightCm,
    string? MotherTongue,
    string? Country,
    string? State,
    string? City,
    string? PhysicalStatus = null,
    string? Headline = null)
{
    public const int MinimumHeightCm = 100;

    public const int MaximumHeightCm = 250;

    public static PersonalDetails Empty => new(null, null, null, null, null);

    public PersonalDetails Normalized() =>
        this with
        {
            MotherTongue = MotherTongue.TrimToNull(),
            Country = Country.TrimToNull(),
            State = State.TrimToNull(),
            City = City.TrimToNull(),
            PhysicalStatus = PhysicalStatus.TrimToNull(),
            Headline = Headline.TrimToNull(),
        };

    public PersonalDetails EnsureValid() =>
        HeightCm is null or (>= MinimumHeightCm and <= MaximumHeightCm)
            ? this
            : throw ProfileErrors.InvalidField("personal.heightCm", $"Height must be between {MinimumHeightCm} cm and {MaximumHeightCm} cm.");
}
