using Matrimony.Matching.Domain.Rules;

namespace Matrimony.Matching.Tests;

public sealed class HoroscopeCompatibilityTests
{
    [Theory]
    [InlineData("Ashwini", "Bharani", 2)]
    [InlineData("Revati", "Ashwini", 2)]
    [InlineData("Rohini", "Rohini", 1)]
    public void CountsStarsFromBrideToGroomInclusively(string brideStar, string groomStar, int expected) =>
        Assert.Equal(expected, HoroscopeCompatibility.CountFromBrideToGroom(brideStar, groomStar));

    [Theory]
    [InlineData("Ashwini", "Bharani", true)]
    [InlineData("Ashwini", "Krittika", false)]
    [InlineData("Ashwini", "Ashlesha", true)]
    public void AppliesTheDinaRuleFromTheBrideStar(string brideStar, string groomStar, bool expected)
    {
        var bride = MatchTestData.Bride with { HasHoroscopeOptIn = true, BirthStar = brideStar };
        var groom = MatchTestData.Groom with { HasHoroscopeOptIn = true, BirthStar = groomStar };
        Assert.Equal(expected, HoroscopeCompatibility.AreCompatible(groom, bride));
    }
}
