using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.Profile.Domain.Rules;
using Matrimony.Profile.Domain.Values;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public sealed class ProfilePhotoExposer(IProfileMediaRepository media, PhotoViewerRelationReader relations)
{
    public async Task<ProfilePhotoExposure> ExposeAsync(MemberProfile profile, ProfileViewAccess access, Guid viewerUserId, CancellationToken cancellationToken)
    {
        var photos = await media.ListByProfileAsync(profile.Id, cancellationToken);
        if (access.IncludesPrivateFields) return ProfilePhotoExposure.Full(photos);
        return ProfilePhotoExposureRules.Build(photos, profile.IsDiscoverable, await relations.ReadAsync(profile, photos, viewerUserId, cancellationToken));
    }

    public async Task<ProfilePhotoExposure> PreviewAsync(MemberProfile profile, CancellationToken cancellationToken) =>
        ProfilePhotoExposureRules.Build(await media.ListByProfileAsync(profile.Id, cancellationToken), isDiscoverable: true, PhotoViewerRelation.Stranger);
}
