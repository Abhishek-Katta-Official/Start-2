using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Values;

namespace Matrimony.Profile.Domain.Rules;

public static class ProfilePhotoVisibilityRules
{
    public static bool IsVisible(MediaVisibility visibility, bool isApproved, bool isDiscoverable, PhotoViewerRelation relation) =>
        IsShareable(visibility, isApproved, isDiscoverable) && visibility switch
        {
            MediaVisibility.Public or MediaVisibility.Registered => true,
            MediaVisibility.Matches => relation.IsConnected,
            MediaVisibility.OnRequest => relation.HasApprovedRequest,
            _ => false,
        };

    public static bool IsShareable(MediaVisibility visibility, bool isApproved, bool isDiscoverable) =>
        isApproved && isDiscoverable && visibility != MediaVisibility.Private;

    public static bool IsVisible(ProfileMedia photo, MemberProfile profile, PhotoViewerRelation relation) =>
        IsVisible(photo.Visibility, photo.IsApproved, profile.IsDiscoverable, relation);

    public static bool IsShareable(ProfileMedia photo, MemberProfile profile) =>
        IsShareable(photo.Visibility, photo.IsApproved, profile.IsDiscoverable);

    public static bool Uses(IEnumerable<ProfileMedia> photos, MediaVisibility visibility) =>
        photos.Any(photo => photo.IsApproved && photo.Visibility == visibility);

    public static PhotoAccessState ResolveState(IReadOnlyCollection<MediaVisibility> hidden, int visibleCount, PhotoRequestStanding standing) =>
        hidden.Contains(MediaVisibility.OnRequest) ? ResolveRequestState(standing)
        : hidden.Count > 0 ? PhotoAccessState.AfterConnection
        : visibleCount > 0 ? PhotoAccessState.Visible
        : PhotoAccessState.None;

    private static PhotoAccessState ResolveRequestState(PhotoRequestStanding standing) => standing switch
    {
        PhotoRequestStanding.Pending => PhotoAccessState.RequestPending,
        PhotoRequestStanding.CoolingDown => PhotoAccessState.RequestDeclined,
        _ => PhotoAccessState.RequestAvailable,
    };
}
