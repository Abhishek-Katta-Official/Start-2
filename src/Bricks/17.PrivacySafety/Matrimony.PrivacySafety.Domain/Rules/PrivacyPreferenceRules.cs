namespace Matrimony.PrivacySafety.Domain.Rules;

public static class PrivacyPreferenceRules
{
    public static void EnsureExpectedVersion(int currentVersion, int? expectedVersion)
    {
        if (expectedVersion is null) throw PrivacySafetyErrors.Invalid("expected_version_required", "Send expectedVersion: the version of the settings you loaded.");
        if (expectedVersion != currentVersion)
            throw PrivacySafetyErrors.Conflict("These settings changed on another device. Load the latest and try again.");
    }
}
