using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Rules;
using Matrimony.Profile.Domain.Values;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public sealed class ProfileAccessResolver(IMemberAccessReader memberAccess, StaffScopeGuard staff)
{
    public async Task<bool> CanManageAsync(Guid viewerUserId, Guid ownerUserId, string staffPermission, CancellationToken cancellationToken) =>
        viewerUserId == ownerUserId
        || await memberAccess.CanActForAsync(viewerUserId, ownerUserId, MemberAccessArea.Profile, cancellationToken)
        || await staff.HasScopedPermissionAsync(viewerUserId, ownerUserId, staffPermission, cancellationToken);

    public async Task<ProfileViewAccess> ResolveViewAsync(MemberProfile profile, Guid viewerUserId, CancellationToken cancellationToken)
    {
        if (viewerUserId == profile.OwnerUserId || await memberAccess.CanActForAsync(viewerUserId, profile.OwnerUserId, MemberAccessArea.Profile, cancellationToken)) return ProfileViewAccess.Full;
        var isStaff = await staff.HasScopedPermissionAsync(viewerUserId, profile.OwnerUserId, ProfilePermissions.View, cancellationToken);
        var seesPrivate = isStaff && await staff.HasPermissionAsync(viewerUserId, ProfilePermissions.SensitiveFieldView, cancellationToken);
        return new ProfileViewAccess(isStaff || (profile.IsDiscoverable && profile.Status != MemberProfileStatus.Archived), seesPrivate);
    }

    public async Task EnsureCanViewPhotoAsync(ProfileMedia photo, MemberProfile profile, Guid viewerUserId, CancellationToken cancellationToken)
    {
        if (!ProfilePhotoFilter.IsVisibleToMembers(photo, profile) && !await CanManageAsync(viewerUserId, profile.OwnerUserId, ProfilePermissions.MediaView, cancellationToken)) throw ProfileErrors.MediaNotFound();
    }

    public async Task EnsureCanViewDocumentAsync(ProfileDocument document, Guid viewerUserId, CancellationToken cancellationToken)
    {
        if (!await CanManageAsync(viewerUserId, document.OwnerUserId, ProfilePermissions.DocumentView, cancellationToken)) throw ProfileErrors.MediaNotFound();
    }
}
