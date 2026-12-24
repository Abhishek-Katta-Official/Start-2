namespace Matrimony.Search.Domain.Rules;

public static class VerifiedTypeList
{
    private const char Separator = '|';

    public static string? Write(IEnumerable<string> typeCodes) =>
        string.Join(Separator, typeCodes.Distinct().Order(StringComparer.Ordinal)) is { Length: > 0 } joined ? $"{Separator}{joined}{Separator}" : null;

    public static IReadOnlyList<string> Read(string? stored) => stored?.Split(Separator, StringSplitOptions.RemoveEmptyEntries) ?? [];

    public static string Mark(string typeCode) => $"{Separator}{typeCode}{Separator}";
}
