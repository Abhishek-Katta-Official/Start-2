using Matrimony.Profile.BusinessLogicServices.Mappers;
using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.Profile.Domain.Rules;
using Matrimony.Profile.DTOs.Responses;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public sealed class ProfilePhotoModerator(IProfileMediaRepository media, ProfilePhotoCounter counter, ProfileEventWriter events, ProfileChangeCommitter committer)
{
    public async Task<ProfileMediaResponse> DecideAsync(Guid mediaId, Action<ProfileMedia> decide, string eventType, CancellationToken cancellationToken)
    {
        var photo = await media.FindAsync(mediaId, cancellationToken) ?? throw ProfileErrors.MediaNotFound();
        decide(photo);
        var profile = await counter.RefreshAsync(photo.ProfileId, null, cancellationToken);
        events.Write(eventType, profile, new { MediaId = photo.Id, ApprovalStatus = photo.ApprovalStatus.ToString(), photo.RejectionReason });
        await committer.CommitAsync(cancellationToken);
        return photo.MapToResponse();
    }

    public async Task RefreshAfterRemovalAsync(ProfileMedia photo, CancellationToken cancellationToken)
    {
        await counter.RefreshAsync(photo.ProfileId, photo.Id, cancellationToken);
        await committer.CommitAsync(cancellationToken);
    }
}
