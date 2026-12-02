using Matrimony.Member.Domain.Enums;

namespace Matrimony.Member.Domain.Rules;

public static class MemberNumberFormatter
{
    public static string Format(string prefix, long value, int length, SequenceResetPeriod resetPeriod, DateTimeOffset now) =>
        resetPeriod == SequenceResetPeriod.Yearly
            ? $"{prefix}-{now.Year}-{value.ToString().PadLeft(length, '0')}"
            : $"{prefix}-{value.ToString().PadLeft(length, '0')}";

    public static string Normalize(string memberNumber) => memberNumber.Trim().ToUpperInvariant();

    public static bool IsValidLength(int length) => length is >= 1 and <= 12;
}
