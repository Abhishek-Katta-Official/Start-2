using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Rules;
using Matrimony.Profile.Domain.Values;
using Matrimony.SharedKernel.Interests;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public sealed class PhotoViewerRelationReader(IInterestConnectionReader connections)
{
    public async Task<PhotoViewerRelation> ReadAsync(MemberProfile profile, IReadOnlyList<ProfileMedia> photos, Guid viewerUserId, CancellationToken cancellationToken)
    {
        var isConnected = ProfilePhotoVisibilityRules.Uses(photos, MediaVisibility.Matches) && await connections.AreConnectedAsync(profile.OwnerUserId, viewerUserId, cancellationToken);
        return new PhotoViewerRelation(isConnected, PhotoRequestStanding.None, null);
    }
}
