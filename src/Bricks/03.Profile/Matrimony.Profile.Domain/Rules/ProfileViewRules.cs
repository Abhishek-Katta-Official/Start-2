using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Values;

namespace Matrimony.Profile.Domain.Rules;

public static class ProfileViewRules
{
    public static bool IsOwnedByOrOpenTo(MemberProfile profile, ProfileViewerContext viewer) =>
        viewer.ViewerUserId == profile.OwnerUserId || IsOpenTo(profile, viewer);

    public static bool IsOpenTo(MemberProfile profile, ProfileViewerContext viewer) =>
        profile.IsDiscoverable
        && profile.Status != MemberProfileStatus.Archived
        && !viewer.IsPrivacyRestricted
        && !viewer.WithheldUserIds.Contains(profile.OwnerUserId);
}
