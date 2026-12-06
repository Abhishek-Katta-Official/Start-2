using Matrimony.SharedKernel.Safety;

namespace Matrimony.PrivacySafety.Domain.Values;

public sealed record PrivacyRuling(PrivacyDecisionOutcome Outcome, string ReasonCode)
{
    public static PrivacyRuling Allow(string reasonCode) => new(PrivacyDecisionOutcome.Allow, reasonCode);

    public static PrivacyRuling Deny(string reasonCode) => new(PrivacyDecisionOutcome.Deny, reasonCode);

    public static PrivacyRuling Review(string reasonCode) => new(PrivacyDecisionOutcome.RequiresReview, reasonCode);
}
