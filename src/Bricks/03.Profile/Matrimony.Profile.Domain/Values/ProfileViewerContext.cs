namespace Matrimony.Profile.Domain.Values;

public sealed record ProfileViewerContext(Guid ViewerUserId, bool IsPrivacyRestricted, IReadOnlySet<Guid> WithheldUserIds, bool HasStaffViewPermission)
{
    public static ProfileViewerContext FailClosed(Guid viewerUserId, bool hasStaffViewPermission) => new(viewerUserId, true, new HashSet<Guid>(), hasStaffViewPermission);
}
