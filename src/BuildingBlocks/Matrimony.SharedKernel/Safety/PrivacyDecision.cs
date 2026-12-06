namespace Matrimony.SharedKernel.Safety;

public sealed record PrivacyDecision(PrivacyDecisionOutcome Outcome, string ReasonCode, string PolicyVersion, IReadOnlyList<string> Obligations, DateTimeOffset DecidedOn)
{
    public const string UnavailableReason = "privacy_safety.unavailable";

    public const string FailClosedPolicyVersion = "fail-closed";

    public bool IsAllowed => Outcome == PrivacyDecisionOutcome.Allow;

    public static PrivacyDecision FailClosed(DateTimeOffset now) => new(PrivacyDecisionOutcome.Deny, UnavailableReason, FailClosedPolicyVersion, [], now);
}
