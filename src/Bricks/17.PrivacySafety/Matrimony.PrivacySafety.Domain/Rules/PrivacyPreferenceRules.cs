namespace Matrimony.PrivacySafety.Domain.Rules;

public static class PrivacyPreferenceRules
{
    public static void EnsureExpectedVersion(int currentVersion, int? expectedVersion)
    {
        if (expectedVersion is { } expected && expected != currentVersion)
            throw PrivacySafetyErrors.Conflict("These settings changed on another device. Load the latest and try again.");
    }
}
