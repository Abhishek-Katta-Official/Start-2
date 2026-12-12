using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;

namespace Matrimony.Profile.Domain.Values;

public sealed record ProfilePhotoExposure(IReadOnlyList<ProfileMedia> Photos, int HiddenPhotoCount, PhotoAccessState Access, Guid? PhotoRequestId)
{
    public static ProfilePhotoExposure Full(IReadOnlyList<ProfileMedia> photos) =>
        new(photos, 0, photos.Count > 0 ? PhotoAccessState.Visible : PhotoAccessState.None, null);
}
