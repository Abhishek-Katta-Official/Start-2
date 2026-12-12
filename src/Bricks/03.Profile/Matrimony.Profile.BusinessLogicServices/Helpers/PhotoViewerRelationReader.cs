using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.Profile.Domain.Rules;
using Matrimony.Profile.Domain.Values;
using Matrimony.SharedKernel.Interests;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public sealed class PhotoViewerRelationReader(IInterestConnectionReader connections, IPhotoAccessRequestRepository requests, ProfileClock clock)
{
    public async Task<PhotoViewerRelation> ReadAsync(MemberProfile profile, IReadOnlyList<ProfileMedia> photos, Guid viewerUserId, CancellationToken cancellationToken)
    {
        var isConnected = ProfilePhotoVisibilityRules.Uses(photos, MediaVisibility.Matches) && await connections.AreConnectedAsync(profile.OwnerUserId, viewerUserId, cancellationToken);
        var latest = ProfilePhotoVisibilityRules.Uses(photos, MediaVisibility.OnRequest) ? await requests.FindLatestAsync(profile.OwnerUserId, viewerUserId, cancellationToken) : null;
        return new PhotoViewerRelation(isConnected, PhotoAccessRequestPolicy.ReadStanding(latest?.Status, latest?.DecidedOn, clock.Now), latest is { IsOpen: true } ? latest.Id : null);
    }
}
