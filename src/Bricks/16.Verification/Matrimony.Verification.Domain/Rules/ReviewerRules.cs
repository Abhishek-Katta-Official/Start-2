using Matrimony.Verification.Domain.Entities;
using Matrimony.Verification.Domain.Enums;

namespace Matrimony.Verification.Domain.Rules;

public static class ReviewerRules
{
    public static void EnsureIndependent(VerificationCase item, IReadOnlyList<VerificationEvidence> evidence, Guid reviewerUserId)
    {
        if (reviewerUserId == item.MemberUserId || reviewerUserId == item.RequestedByUserId || evidence.Any(file => file.UploadedByUserId == reviewerUserId))
            throw VerificationErrors.ReviewerConflict("You asked for this check or uploaded its document, so someone else has to review it.");
        if (item.Status == VerificationCaseStatus.Appealed && item.DecidedByUserId == reviewerUserId)
            throw VerificationErrors.ReviewerConflict("You made the first decision, so someone else has to review the appeal.");
    }

    public static void EnsureClaimable(VerificationCase item, Guid reviewerUserId, DateTimeOffset now)
    {
        var isHeldByOther = item.AssignedReviewerUserId is { } holder && holder != reviewerUserId && item.AssignedOn > now - VerificationPolicy.ReviewHold;
        if (isHeldByOther) throw VerificationErrors.Conflict("Another reviewer is working on this check.");
    }

    public static void EnsureAssigned(VerificationCase item, Guid reviewerUserId)
    {
        if (item.AssignedReviewerUserId != reviewerUserId) throw VerificationErrors.ReviewerConflict("Start the review before you open files or decide.");
    }

    public static void EnsureEvidenceOpened(IReadOnlyList<VerificationEvidence> evidence, IReadOnlyCollection<Guid> openedEvidenceIds)
    {
        if (evidence.Count == 0 || evidence.Any(file => !openedEvidenceIds.Contains(file.Id))) throw VerificationErrors.Invalid("evidence_not_opened", "Open every document before you approve.");
    }
}
