using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Values;

namespace Matrimony.Profile.Domain.Rules;

public static class ProfilePhotoExposureRules
{
    public static ProfilePhotoExposure Build(IReadOnlyList<ProfileMedia> photos, bool isDiscoverable, PhotoViewerRelation relation)
    {
        var visible = photos.Where(photo => ProfilePhotoVisibilityRules.IsVisible(photo.Visibility, photo.IsApproved, isDiscoverable, relation)).ToList();
        var hidden = photos.Where(photo => ProfilePhotoVisibilityRules.IsShareable(photo.Visibility, photo.IsApproved, isDiscoverable) && !visible.Contains(photo)).Select(photo => photo.Visibility).ToList();
        var access = ProfilePhotoVisibilityRules.ResolveState(hidden, visible.Count, relation.Standing);
        return new ProfilePhotoExposure(visible, hidden.Count, access, relation.RequestId);
    }
}
