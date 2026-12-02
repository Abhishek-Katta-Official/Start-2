using Matrimony.Member.Domain.Enums;

namespace Matrimony.Member.Domain.Rules;

public static class DeletionRequestRules
{
    public static bool IsOpen(DeletionRequestStatus status) =>
        status is DeletionRequestStatus.Requested or DeletionRequestStatus.UnderReview or DeletionRequestStatus.Approved;

    public static DeletionRequestStatus Next(DeletionRequestStatus current, DeletionReviewDecision decision) => (current, decision) switch
    {
        (DeletionRequestStatus.Requested or DeletionRequestStatus.UnderReview, DeletionReviewDecision.Approve) => DeletionRequestStatus.Approved,
        (DeletionRequestStatus.Requested or DeletionRequestStatus.UnderReview, DeletionReviewDecision.Reject) => DeletionRequestStatus.Rejected,
        (DeletionRequestStatus.Requested or DeletionRequestStatus.UnderReview, DeletionReviewDecision.Cancel) => DeletionRequestStatus.Cancelled,
        (DeletionRequestStatus.Approved, DeletionReviewDecision.Complete) => DeletionRequestStatus.Completed,
        _ => throw RecordErrors.RequestNotOpen()
    };

    public static LifecycleAction LifecycleActionFor(DeletionRequestType type) =>
        type == DeletionRequestType.Close ? LifecycleAction.RequestClosure : LifecycleAction.RequestDeletion;
}
