using Matrimony.Verification.Domain.Enums;
using static Matrimony.Verification.Domain.Enums.VerificationCaseStatus;

namespace Matrimony.Verification.Domain.Rules;

public static class VerificationLifecycle
{
    public static readonly IReadOnlyList<VerificationCaseStatus> OpenStatuses = [EvidencePending, Submitted, InReview, Appealed];

    public static readonly IReadOnlyList<VerificationCaseStatus> QueueStatuses = [Submitted, InReview, Appealed];

    private static readonly IReadOnlyDictionary<VerificationCaseStatus, VerificationCaseStatus[]> Transitions = new Dictionary<VerificationCaseStatus, VerificationCaseStatus[]>
    {
        [EvidencePending] = [Submitted, Withdrawn],
        [Submitted] = [InReview, Withdrawn],
        [InReview] = [Verified, Rejected, Inconclusive, EvidencePending, Withdrawn],
        [Verified] = [Expired, Withdrawn],
        [Rejected] = [Appealed],
        [Inconclusive] = [Appealed],
        [Appealed] = [Verified, Rejected, Inconclusive, Withdrawn],
    };

    public static bool IsOpen(VerificationCaseStatus status) => OpenStatuses.Contains(status);

    public static bool CanMove(VerificationCaseStatus from, VerificationCaseStatus to) => Transitions.GetValueOrDefault(from)?.Contains(to) == true;

    public static VerificationCaseStatus Move(VerificationCaseStatus from, VerificationCaseStatus to) =>
        CanMove(from, to) ? to : throw VerificationErrors.InvalidTransition(from.ToString(), to.ToString());
}
