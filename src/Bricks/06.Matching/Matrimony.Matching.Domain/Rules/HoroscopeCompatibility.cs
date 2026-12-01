using Matrimony.SharedKernel.Matching;

namespace Matrimony.Matching.Domain.Rules;

public static class HoroscopeCompatibility
{
    public static readonly IReadOnlyList<string> BirthStars =
    [
        "Ashwini", "Bharani", "Krittika", "Rohini", "Mrigashira", "Ardra", "Punarvasu", "Pushya", "Ashlesha",
        "Magha", "Purva Phalguni", "Uttara Phalguni", "Hasta", "Chitra", "Swati", "Vishakha", "Anuradha", "Jyeshtha",
        "Mula", "Purva Ashadha", "Uttara Ashadha", "Shravana", "Dhanishta", "Shatabhisha", "Purva Bhadrapada", "Uttara Bhadrapada", "Revati",
    ];

    private static readonly int[] CompatibleRemainders = [0, 2, 4, 6, 8];

    public static bool IsApplicable(MatchProfileSnapshot first, MatchProfileSnapshot second) =>
        first.HasHoroscopeOptIn && second.HasHoroscopeOptIn
        && IndexOf(first.BirthStar) >= 0 && IndexOf(second.BirthStar) >= 0
        && MustHaveFilter.AreOppositeGenders(first, second);

    public static bool AreCompatible(MatchProfileSnapshot first, MatchProfileSnapshot second) =>
        IsFemale(first) ? IsDinaCompatible(first.BirthStar, second.BirthStar) : IsDinaCompatible(second.BirthStar, first.BirthStar);

    public static int CountFromBrideToGroom(string? brideStar, string? groomStar) =>
        ((IndexOf(groomStar) - IndexOf(brideStar) + BirthStars.Count) % BirthStars.Count) + 1;

    private static bool IsDinaCompatible(string? brideStar, string? groomStar) =>
        CompatibleRemainders.Contains(CountFromBrideToGroom(brideStar, groomStar) % 9);

    private static bool IsFemale(MatchProfileSnapshot profile) =>
        string.Equals(profile.Gender, "Female", StringComparison.OrdinalIgnoreCase);

    private static int IndexOf(string? star) =>
        star is null ? -1 : BirthStars.ToList().FindIndex(item => string.Equals(item, star.Trim(), StringComparison.OrdinalIgnoreCase));
}
