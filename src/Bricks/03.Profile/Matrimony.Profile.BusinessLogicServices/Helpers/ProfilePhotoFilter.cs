using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public static class ProfilePhotoFilter
{
    public static bool IsVisibleToMembers(ProfileMedia photo, MemberProfile profile) =>
        profile.IsDiscoverable && photo.IsApproved && photo.Visibility is MediaVisibility.Public or MediaVisibility.Registered;

    public static IReadOnlyList<ProfileMedia> ForViewer(IEnumerable<ProfileMedia> photos, MemberProfile profile, bool includesPrivate) =>
        photos.Where(photo => includesPrivate || IsVisibleToMembers(photo, profile)).ToList();
}
