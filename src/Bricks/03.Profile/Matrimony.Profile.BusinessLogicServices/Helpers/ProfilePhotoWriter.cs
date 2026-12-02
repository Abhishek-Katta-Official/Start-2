using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.Profile.Domain.Rules;
using Matrimony.Profile.Domain.Values;
using Matrimony.Profile.DTOs.Requests;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Profiles;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public sealed class ProfilePhotoWriter(IProfileMediaRepository media, ProfileFileStore files, ProfileEventWriter events, ProfileClock clock)
{
    public async Task<ProfileMedia> AddAsync(MemberProfile profile, ProfileUpload upload, ProfileActor actor, CancellationToken cancellationToken)
    {
        var existing = await media.ListByProfileAsync(profile.Id, cancellationToken);
        var file = await files.StoreAsync(upload, ProfileFileStore.PhotoContainer, (type, size) => ProfileMediaRules.EnsurePhoto(type, size, existing.Count), cancellationToken);
        var photo = media.Add(ProfileMedia.Upload(profile, EnumReader.ReadOptional<ProfileMediaType>(upload.Kind, "Photo type") ?? ProfileMediaType.GalleryPhoto, file, existing.Count, actor.UserId, clock.Now));
        PhotoPrimaryRule.Apply([.. existing, photo], existing.Any(item => item.IsPrimary) ? null : photo);
        events.Write(ProfileEventTypes.ProfilePhotoUploaded, profile, new { MediaId = photo.Id, MediaType = photo.MediaType.ToString() });
        return photo;
    }

    public async Task<IReadOnlyList<ProfileMedia>> ListOwnedAsync(MemberProfile profile, CancellationToken cancellationToken) =>
        await media.ListByProfileAsync(profile.Id, cancellationToken);

    public async Task<ProfileMedia> RequireOwnedAsync(MemberProfile profile, Guid mediaId, CancellationToken cancellationToken) =>
        await media.FindAsync(mediaId, cancellationToken) is { } photo && photo.ProfileId == profile.Id ? photo : throw ProfileErrors.MediaNotFound();
}
