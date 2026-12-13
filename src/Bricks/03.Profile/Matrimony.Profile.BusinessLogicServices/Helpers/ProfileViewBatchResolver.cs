using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Rules;
using Matrimony.Profile.Domain.Values;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public sealed class ProfileViewBatchResolver(ProfileViewerContextReader contexts, IMemberAccessReader memberAccess, StaffScopeGuard staff)
{
    public async Task<IReadOnlyList<MemberProfile>> ListViewableAsync(IReadOnlyList<MemberProfile> profiles, Guid viewerUserId, CancellationToken cancellationToken) =>
        profiles.Count == 0 ? [] : await FilterViewableAsync(profiles, await contexts.ReadAsync(viewerUserId, cancellationToken), cancellationToken);

    private async Task<IReadOnlyList<MemberProfile>> FilterViewableAsync(IReadOnlyList<MemberProfile> profiles, ProfileViewerContext viewer, CancellationToken cancellationToken)
    {
        var viewable = new List<MemberProfile>(profiles.Count);
        foreach (var profile in profiles)
        {
            if (await CanViewAsync(profile, viewer, cancellationToken)) viewable.Add(profile);
        }
        return viewable;
    }

    private async Task<bool> CanViewAsync(MemberProfile profile, ProfileViewerContext viewer, CancellationToken cancellationToken) =>
        ProfileViewRules.IsOwnedByOrOpenTo(profile, viewer)
        || await memberAccess.CanActForAsync(viewer.ViewerUserId, profile.OwnerUserId, MemberAccessArea.Profile, cancellationToken)
        || (viewer.HasStaffViewPermission && await staff.HasScopedPermissionAsync(viewer.ViewerUserId, profile.OwnerUserId, ProfilePermissions.View, cancellationToken));
}
