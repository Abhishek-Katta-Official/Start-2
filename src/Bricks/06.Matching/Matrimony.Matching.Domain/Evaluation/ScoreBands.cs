namespace Matrimony.Matching.Domain.Evaluation;

public static class ScoreBands
{
    public static string Describe(decimal? score) =>
        score switch
        {
            null => "Not available",
            >= 90m => "Very High",
            >= 75m => "High",
            >= 60m => "Moderate",
            >= 40m => "Low",
            _ => "Very Low",
        };
}
