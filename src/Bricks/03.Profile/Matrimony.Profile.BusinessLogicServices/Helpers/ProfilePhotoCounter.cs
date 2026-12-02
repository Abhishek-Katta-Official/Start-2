using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.Profile.Domain.Rules;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public sealed class ProfilePhotoCounter(IProfileMediaRepository media, ProfileLoader loader, ProfileFieldConfigurationResolver configuration, ProfileMetricsRefresher metrics)
{
    public async Task<MemberProfile> RefreshAsync(Guid profileId, Guid? removedMediaId, CancellationToken cancellationToken)
    {
        var profile = await loader.RequireByIdAsync(profileId, cancellationToken);
        var photos = (await media.ListByProfileAsync(profileId, cancellationToken)).Where(photo => photo.Id != removedMediaId).ToList();
        PhotoPrimaryRule.Apply(photos, null);
        profile.RecordApprovedPhotos(photos.Count(photo => photo.IsApproved));
        metrics.Refresh(profile, await configuration.ResolveForMemberAsync(profile.OwnerUserId, cancellationToken));
        return profile;
    }
}
