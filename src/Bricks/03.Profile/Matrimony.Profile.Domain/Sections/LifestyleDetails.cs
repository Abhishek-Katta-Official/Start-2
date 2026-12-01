using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Profile.Domain.Sections;

public sealed record LifestyleDetails(string? Religion, string? Community, string? Caste, string? Diet, string? Smoking, string? Drinking, string? AboutMe, string? BirthStar, bool HasHoroscopeOptIn)
{
    public static LifestyleDetails Empty => new(null, null, null, null, null, null, null, null, false);

    public bool IsComplete => RequiredFields.AreAllPresent(Religion, Diet);

    public IReadOnlyList<string> ListMissingMandatoryFields() => RequiredFields.ListMissing(("Religion", Religion));

    public LifestyleDetails Normalized() =>
        this with
        {
            Religion = Religion.TrimToNull(),
            Community = Community.TrimToNull(),
            Caste = Caste.TrimToNull(),
            Diet = Diet.TrimToNull(),
            Smoking = Smoking.TrimToNull(),
            Drinking = Drinking.TrimToNull(),
            AboutMe = AboutMe.TrimToNull(),
            BirthStar = BirthStar.TrimToNull(),
        };
}
