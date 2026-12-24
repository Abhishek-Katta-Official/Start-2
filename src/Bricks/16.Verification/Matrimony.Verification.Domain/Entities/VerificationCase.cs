using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Members;
using Matrimony.Verification.Domain.Enums;
using Matrimony.Verification.Domain.Rules;
using Matrimony.Verification.Domain.Values;

namespace Matrimony.Verification.Domain.Entities;

public sealed class VerificationCase : AuditableEntity
{
    private VerificationCase()
    {
    }

    public string CaseNumber { get; private set; } = string.Empty;

    public Guid MemberUserId { get; private set; }

    public Guid RequestedByUserId { get; private set; }

    public Guid? PlacedTenantId { get; private set; }

    public Guid? PlacedBranchId { get; private set; }

    public string TypeCode { get; private set; } = string.Empty;

    public string ClaimValue { get; private set; } = string.Empty;

    public VerificationCaseStatus Status { get; private set; }

    public string? StatusReasonCode { get; private set; }

    public string PolicyVersion { get; private set; } = string.Empty;

    public DateTimeOffset ConsentedOn { get; private set; }

    public DateTimeOffset RequestedOn { get; private set; }

    public DateTimeOffset? SubmittedOn { get; private set; }

    public Guid? AssignedReviewerUserId { get; private set; }

    public DateTimeOffset? AssignedOn { get; private set; }

    public Guid? DecidedByUserId { get; private set; }

    public DateTimeOffset? DecidedOn { get; private set; }

    public DateTimeOffset? ValidUntil { get; private set; }

    public DateTimeOffset? AppealedOn { get; private set; }

    public DateTimeOffset? ExpiryReminderSentOn { get; private set; }

    public DateTimeOffset? EvidenceRetainedUntil { get; private set; }

    public static VerificationCase Request(string caseNumber, VerificationActor actor, MemberPlacement placement, VerificationTypeDefinition type, string claimValue, DateTimeOffset now) => new()
    {
        CaseNumber = caseNumber,
        MemberUserId = actor.MemberUserId,
        RequestedByUserId = actor.UserId,
        PlacedTenantId = placement.TenantId,
        PlacedBranchId = placement.BranchId,
        TypeCode = type.Code,
        ClaimValue = claimValue,
        Status = VerificationCaseStatus.EvidencePending,
        PolicyVersion = VerificationTypeDefinition.PolicyVersion,
        ConsentedOn = now,
        RequestedOn = now
    };

    public bool IsCurrent(DateTimeOffset now) => Status == VerificationCaseStatus.Verified && (ValidUntil is null || ValidUntil > now);

    public bool CanAppeal(DateTimeOffset now) =>
        AppealedOn is null && VerificationLifecycle.CanMove(Status, VerificationCaseStatus.Appealed) && DecidedOn + VerificationPolicy.AppealWindow > now;

    public void Submit(string claimValue, MemberPlacement placement, DateTimeOffset now)
    {
        Move(VerificationCaseStatus.Submitted, null);
        (ClaimValue, SubmittedOn, PlacedTenantId, PlacedBranchId) = (claimValue, now, placement.TenantId, placement.BranchId);
        (AssignedReviewerUserId, AssignedOn) = (null, null);
    }

    public void Claim(Guid reviewerUserId, DateTimeOffset now)
    {
        if (Status == VerificationCaseStatus.Submitted) Move(VerificationCaseStatus.InReview, null);
        if (Status is not (VerificationCaseStatus.InReview or VerificationCaseStatus.Appealed)) throw VerificationErrors.InvalidTransition(Status.ToString(), nameof(VerificationCaseStatus.InReview));
        (AssignedReviewerUserId, AssignedOn) = (reviewerUserId, now);
    }

    public void AskForMore(string reasonCode)
    {
        Move(VerificationCaseStatus.EvidencePending, reasonCode);
        (AssignedReviewerUserId, AssignedOn) = (null, null);
    }

    public void Decide(VerificationCaseStatus outcome, VerificationOutcome decision, DateTimeOffset? validUntil)
    {
        Move(outcome, decision.ReasonCode);
        (DecidedByUserId, DecidedOn, ValidUntil) = (decision.ReviewerUserId, decision.DecidedOn, validUntil);
        (AssignedReviewerUserId, AssignedOn) = (null, null);
        EvidenceRetainedUntil = decision.DecidedOn + VerificationPolicy.EvidenceRetention;
    }

    public void Appeal(DateTimeOffset now)
    {
        if (!CanAppeal(now)) throw VerificationErrors.Invalid("appeal_unavailable", "This decision can't be appealed any more. You can ask for a new check.");
        Move(VerificationCaseStatus.Appealed, null);
        (AppealedOn, EvidenceRetainedUntil) = (now, null);
    }

    public void Withdraw(string reasonCode, DateTimeOffset now)
    {
        Move(VerificationCaseStatus.Withdrawn, reasonCode);
        (AssignedReviewerUserId, AssignedOn, EvidenceRetainedUntil) = (null, null, now);
    }

    public void Expire(string reasonCode) => Move(VerificationCaseStatus.Expired, reasonCode);

    public void MarkReminded(DateTimeOffset now) => ExpiryReminderSentOn = now;

    public void MarkEvidencePurged() => EvidenceRetainedUntil = null;

    private void Move(VerificationCaseStatus next, string? reasonCode) =>
        (Status, StatusReasonCode) = (VerificationLifecycle.Move(Status, next), reasonCode);
}
