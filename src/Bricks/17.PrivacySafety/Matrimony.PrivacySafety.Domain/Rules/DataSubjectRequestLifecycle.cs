using Matrimony.PrivacySafety.Domain.Enums;

namespace Matrimony.PrivacySafety.Domain.Rules;

public static class DataSubjectRequestLifecycle
{
    public const int ResponseDays = 30;

    private static readonly IReadOnlyDictionary<DataSubjectRequestStatus, DataSubjectRequestStatus[]> Next = new Dictionary<DataSubjectRequestStatus, DataSubjectRequestStatus[]>
    {
        [DataSubjectRequestStatus.Received] = [DataSubjectRequestStatus.IdentityCheck, DataSubjectRequestStatus.Review, DataSubjectRequestStatus.Rejected, DataSubjectRequestStatus.Cancelled],
        [DataSubjectRequestStatus.IdentityCheck] = [DataSubjectRequestStatus.Review, DataSubjectRequestStatus.Rejected, DataSubjectRequestStatus.Cancelled],
        [DataSubjectRequestStatus.Review] = [DataSubjectRequestStatus.InProgress, DataSubjectRequestStatus.Rejected],
        [DataSubjectRequestStatus.InProgress] = [DataSubjectRequestStatus.Completed, DataSubjectRequestStatus.Rejected],
    };

    public static bool IsFinal(DataSubjectRequestStatus status) => status is DataSubjectRequestStatus.Completed or DataSubjectRequestStatus.Rejected or DataSubjectRequestStatus.Cancelled;

    public static bool CanMove(DataSubjectRequestStatus from, DataSubjectRequestStatus to) => Next.TryGetValue(from, out var allowed) && allowed.Contains(to);

    public static void EnsureCanMove(DataSubjectRequestStatus from, DataSubjectRequestStatus to, string? reason)
    {
        if (!CanMove(from, to)) throw PrivacySafetyErrors.InvalidTransition(from.ToString(), to.ToString());
        if (to == DataSubjectRequestStatus.Rejected && string.IsNullOrWhiteSpace(reason)) throw PrivacySafetyErrors.Invalid("reason_required", "Give a reason when rejecting a request.");
    }
}
