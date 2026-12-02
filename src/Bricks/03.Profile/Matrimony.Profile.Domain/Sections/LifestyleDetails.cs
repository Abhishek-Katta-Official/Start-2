using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Profile.Domain.Sections;

public sealed record LifestyleDetails(
    string? Religion,
    string? Community,
    string? Caste,
    string? Diet,
    string? Smoking,
    string? Drinking,
    string? AboutMe,
    string? BirthStar,
    bool HasHoroscopeOptIn,
    string? SubCommunity = null,
    string? Gotra = null,
    string? ReligiousPractice = null,
    string? FitnessLevel = null,
    string? Hobbies = null,
    string? Interests = null)
{
    public static LifestyleDetails Empty => new(null, null, null, null, null, null, null, null, false);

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
            SubCommunity = Community.IsBlank() ? null : SubCommunity.TrimToNull(),
            Gotra = Gotra.TrimToNull(),
            ReligiousPractice = ReligiousPractice.TrimToNull(),
            FitnessLevel = FitnessLevel.TrimToNull(),
            Hobbies = Hobbies.TrimToNull(),
            Interests = Interests.TrimToNull(),
        };
}
