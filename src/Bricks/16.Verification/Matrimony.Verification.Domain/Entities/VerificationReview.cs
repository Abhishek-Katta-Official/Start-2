using Matrimony.SharedKernel;
using Matrimony.Verification.Domain.Enums;
using Matrimony.Verification.Domain.Values;

namespace Matrimony.Verification.Domain.Entities;

public sealed class VerificationReview : AuditableEntity
{
    private VerificationReview()
    {
    }

    public Guid VerificationCaseId { get; private set; }

    public Guid ReviewerUserId { get; private set; }

    public VerificationReviewStage Stage { get; private set; }

    public VerificationDecision Decision { get; private set; }

    public string? ReasonCode { get; private set; }

    public string? RestrictedNotes { get; private set; }

    public DateTimeOffset ReviewedOn { get; private set; }

    public static VerificationReview Record(Guid verificationCaseId, VerificationReviewStage stage, VerificationOutcome outcome) => new()
    {
        VerificationCaseId = verificationCaseId,
        ReviewerUserId = outcome.ReviewerUserId,
        Stage = stage,
        Decision = outcome.Decision,
        ReasonCode = outcome.ReasonCode,
        RestrictedNotes = outcome.RestrictedNotes,
        ReviewedOn = outcome.DecidedOn
    };
}
