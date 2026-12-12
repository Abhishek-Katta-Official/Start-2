using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Values;
using static Matrimony.Profile.Tests.ProfileTestData;

namespace Matrimony.Profile.Tests;

public static class PhotoTestData
{
    public static readonly PhotoViewerRelation Connected = new(true, PhotoRequestStanding.None, null);

    public static readonly PhotoViewerRelation ApprovedRequest = new(false, PhotoRequestStanding.Approved, Guid.NewGuid());

    public static ProfileMedia Photo(MemberProfile profile, MediaVisibility visibility, bool isApproved = true)
    {
        var photo = ProfileMedia.Upload(profile, ProfileMediaType.GalleryPhoto, new ProfileUploadFile("key", "photo.jpg", "image/jpeg", 1000), 0, Owner, Now);
        photo.ChangeVisibility(visibility);
        if (isApproved) photo.Approve(Staff, Now);
        return photo;
    }
}
