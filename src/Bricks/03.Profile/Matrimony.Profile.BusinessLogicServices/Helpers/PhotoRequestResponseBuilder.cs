using Matrimony.Profile.BusinessLogicServices.Mappers;
using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.Profile.DTOs.Responses;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public sealed class PhotoRequestResponseBuilder(IMemberProfileRepository profiles, ProfileViewBatchResolver views, ProfileClock clock)
{
    public async Task<PhotoAccessRequestResponse> BuildAsync(PhotoAccessRequest request, PhotoRequestDirection direction, Guid viewerUserId, CancellationToken cancellationToken) =>
        (await BuildAllAsync([request], direction, viewerUserId, cancellationToken))[0];

    public async Task<IReadOnlyList<PhotoAccessRequestResponse>> BuildAllAsync(IReadOnlyList<PhotoAccessRequest> requests, PhotoRequestDirection direction, Guid viewerUserId, CancellationToken cancellationToken)
    {
        var counterpartUserIds = requests.Select(request => request.CounterpartOf(direction)).Distinct().ToList();
        var visible = await views.ListViewableAsync(counterpartUserIds.Count == 0 ? [] : await profiles.ListByOwnersAsync(counterpartUserIds, cancellationToken), viewerUserId, cancellationToken);
        return requests.MapToResponses(direction, visible.ToDictionary(profile => profile.OwnerUserId), clock.Today);
    }
}
