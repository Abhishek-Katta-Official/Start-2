using Matrimony.Profile.Domain.Enums;

namespace Matrimony.Profile.Domain.Rules;

public static class PhotoAccessRequestLifecycle
{
    private static readonly IReadOnlyDictionary<PhotoAccessRequestStatus, PhotoAccessRequestStatus[]> Transitions = new Dictionary<PhotoAccessRequestStatus, PhotoAccessRequestStatus[]>
    {
        [PhotoAccessRequestStatus.Pending] = [PhotoAccessRequestStatus.Approved, PhotoAccessRequestStatus.Declined, PhotoAccessRequestStatus.Withdrawn],
        [PhotoAccessRequestStatus.Approved] = [PhotoAccessRequestStatus.Revoked],
    };

    public static readonly IReadOnlyList<PhotoAccessRequestStatus> OpenStatuses = [PhotoAccessRequestStatus.Pending, PhotoAccessRequestStatus.Approved];

    public static bool CanMove(PhotoAccessRequestStatus from, PhotoAccessRequestStatus to) =>
        Transitions.TryGetValue(from, out var targets) && targets.Contains(to);

    public static void EnsureCanMove(PhotoAccessRequestStatus from, PhotoAccessRequestStatus to)
    {
        if (!CanMove(from, to)) throw ProfileErrors.PhotoRequestInvalidTransition(from, to);
    }

    public static bool IsOpen(PhotoAccessRequestStatus status) => OpenStatuses.Contains(status);

    public static bool StartsCooldown(PhotoAccessRequestStatus status) =>
        status is PhotoAccessRequestStatus.Declined or PhotoAccessRequestStatus.Revoked;

    public static PhotoAccessRequestStatus ReportFor(PhotoAccessRequestStatus status, PhotoRequestDirection direction) =>
        direction == PhotoRequestDirection.Outgoing && status == PhotoAccessRequestStatus.Revoked ? PhotoAccessRequestStatus.Declined : status;
}
