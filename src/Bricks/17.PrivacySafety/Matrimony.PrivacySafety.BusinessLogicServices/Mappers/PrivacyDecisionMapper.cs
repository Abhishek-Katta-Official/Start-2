using Matrimony.PrivacySafety.Domain.Rules;
using Matrimony.PrivacySafety.Domain.Values;
using Matrimony.PrivacySafety.DTOs.Responses;
using Matrimony.SharedKernel.Safety;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Mappers;

public static class PrivacyDecisionMapper
{
    public const string ManualReviewObligation = "manual_review";

    public static PrivacyDecision MapToDecision(this PrivacyRuling ruling, DateTimeOffset now) =>
        new(ruling.Outcome, ruling.ReasonCode, PrivacyDecisionRules.PolicyVersion, ruling.Outcome == PrivacyDecisionOutcome.RequiresReview ? [ManualReviewObligation] : [], now);

    public static PrivacyDecisionResponse MapToResponse(this PrivacyDecision decision) =>
        new(decision.Outcome.ToString(), decision.ReasonCode, decision.PolicyVersion, decision.Obligations, decision.DecidedOn);
}
