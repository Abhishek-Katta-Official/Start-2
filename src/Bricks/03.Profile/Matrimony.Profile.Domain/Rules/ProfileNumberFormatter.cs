namespace Matrimony.Profile.Domain.Rules;

public static class ProfileNumberFormatter
{
    public const string Prefix = "PRF-";

    public static string Format(long sequenceValue) => $"{Prefix}{sequenceValue:000000}";
}
