namespace Matrimony.Preferences.Domain.Rules;

public static class PreferenceNumberFormatter
{
    public static string Format(long value) => $"PREF-{value:000000}";
}
