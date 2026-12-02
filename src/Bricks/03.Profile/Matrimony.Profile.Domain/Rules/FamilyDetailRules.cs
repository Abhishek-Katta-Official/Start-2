using Matrimony.Profile.Domain.Sections;

namespace Matrimony.Profile.Domain.Rules;

public static class FamilyDetailRules
{
    public const int MaximumSiblings = 20;

    public static FamilyDetails EnsureValid(FamilyDetails details)
    {
        EnsureCount("family.siblingCount", details.SiblingCount);
        EnsureCount("family.brothersCount", details.BrothersCount);
        EnsureCount("family.sistersCount", details.SistersCount);
        EnsureMarried("family.marriedBrothersCount", details.MarriedBrothersCount, details.BrothersCount, "brothers");
        EnsureMarried("family.marriedSistersCount", details.MarriedSistersCount, details.SistersCount, "sisters");
        return details;
    }

    private static void EnsureCount(string fieldCode, int? count)
    {
        if (count is < 0 or > MaximumSiblings) throw ProfileErrors.InvalidField(fieldCode, $"Enter a number between 0 and {MaximumSiblings}.");
    }

    private static void EnsureMarried(string fieldCode, int? married, int? total, string relation)
    {
        EnsureCount(fieldCode, married);
        if (married > (total ?? 0)) throw ProfileErrors.InvalidField(fieldCode, $"Married {relation} cannot be more than the number of {relation}.");
    }
}
