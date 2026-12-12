namespace Matrimony.SharedKernel.Safety;

public static class PrivacySafetyEventTypes
{
    public const string MemberBlocked = "MemberBlocked";
    public const string MemberUnblocked = "MemberUnblocked";
    public const string ConsentGranted = "ConsentGranted";
    public const string ConsentWithdrawn = "ConsentWithdrawn";
    public const string SafetyRestrictionApplied = "SafetyRestrictionApplied";
    public const string SafetyRestrictionRemoved = "SafetyRestrictionRemoved";
    public const string DataSubjectRequestCreated = "DataSubjectRequestCreated";
    public const string DataSubjectRequestCompleted = "DataSubjectRequestCompleted";
    public const string PrivacyPreferencesChanged = "PrivacyPreferencesChanged";
}
