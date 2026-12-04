namespace Matrimony.Matching.Domain.Evaluation;

public static class EducationLevels
{
    private static readonly IReadOnlyDictionary<string, int> RankOfLevel = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
    {
        ["HighSchool"] = 1,
        ["Diploma"] = 2,
        ["Bachelors"] = 3,
        ["Masters"] = 4,
        ["Professional"] = 4,
        ["Doctorate"] = 5,
    };

    private static readonly IReadOnlyDictionary<string, string> LevelOfQualification = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["B.Tech"] = "Bachelors",
        ["B.Com"] = "Bachelors",
        ["B.Sc"] = "Bachelors",
        ["BA"] = "Bachelors",
        ["M.Tech"] = "Masters",
        ["MBA"] = "Masters",
        ["M.Sc"] = "Masters",
        ["MA"] = "Masters",
        ["MBBS"] = "Professional",
        ["CA"] = "Professional",
        ["LLB"] = "Professional",
        ["PhD"] = "Doctorate",
    };

    public static int? RankOf(string? value) =>
        value is null ? null
        : RankOfLevel.TryGetValue(value.Trim(), out var rank) ? rank
        : LevelOfQualification.TryGetValue(value.Trim(), out var level) ? RankOfLevel[level]
        : null;
}
