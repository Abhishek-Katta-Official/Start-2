using Matrimony.Matching.Domain.Enums;

namespace Matrimony.Matching.Domain.Scoring;

public sealed record MatchWeights(int Age, int Location, int Education, int Career, int Income, int Lifestyle, int Family, int Preferences, int Horoscope)
{
    public static MatchWeights Default => new(15, 15, 10, 15, 10, 10, 10, 10, 5);

    public int Total => Age + Location + Education + Career + Income + Lifestyle + Family + Preferences + Horoscope;

    public IReadOnlyList<int> ListAll() => [Age, Location, Education, Career, Income, Lifestyle, Family, Preferences, Horoscope];

    public int WeightOf(MatchDimension dimension) =>
        dimension switch
        {
            MatchDimension.Age => Age,
            MatchDimension.Location => Location,
            MatchDimension.Education => Education,
            MatchDimension.Career => Career,
            MatchDimension.Income => Income,
            MatchDimension.Lifestyle => Lifestyle,
            MatchDimension.Family => Family,
            MatchDimension.Preferences => Preferences,
            _ => Horoscope,
        };
}
