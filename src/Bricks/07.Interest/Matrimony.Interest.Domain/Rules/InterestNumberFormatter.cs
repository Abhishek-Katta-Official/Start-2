namespace Matrimony.Interest.Domain.Rules;

public static class InterestNumberFormatter
{
    public const string Prefix = "INT-";

    public static string Format(long value) => $"{Prefix}{value:000000}";
}
