namespace Matrimony.Matching.Domain.Rules;

public static class IncomeBands
{
    public static readonly IReadOnlyList<string> Ordered = ["0-5 LPA", "5-10 LPA", "10-15 LPA", "15-25 LPA", "25-50 LPA", "50+ LPA"];

    public static bool AreClose(string? first, string? second) =>
        IndexOf(first) is var firstIndex and >= 0 && IndexOf(second) is var secondIndex and >= 0 && Math.Abs(firstIndex - secondIndex) <= 1;

    private static int IndexOf(string? band) =>
        band is null ? -1 : Ordered.ToList().FindIndex(item => string.Equals(item, band.Trim(), StringComparison.OrdinalIgnoreCase));
}
