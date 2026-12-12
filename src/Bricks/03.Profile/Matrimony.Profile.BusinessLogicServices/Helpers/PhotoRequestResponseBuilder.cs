using Matrimony.Profile.BusinessLogicServices.Mappers;
using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.Profile.DTOs.Responses;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public sealed class PhotoRequestResponseBuilder(IMemberProfileRepository profiles, ProfileAccessResolver access, ProfileClock clock)
{
    public async Task<PhotoAccessRequestResponse> BuildAsync(PhotoAccessRequest request, PhotoRequestDirection direction, Guid viewerUserId, CancellationToken cancellationToken) =>
        request.MapToResponse(direction, await FindVisibleCounterpartAsync(request.CounterpartOf(direction), viewerUserId, cancellationToken), clock.Today);

    public async Task<IReadOnlyList<PhotoAccessRequestResponse>> BuildAllAsync(IReadOnlyList<PhotoAccessRequest> requests, PhotoRequestDirection direction, Guid viewerUserId, CancellationToken cancellationToken)
    {
        var responses = new List<PhotoAccessRequestResponse>(requests.Count);
        foreach (var request in requests)
        {
            responses.Add(await BuildAsync(request, direction, viewerUserId, cancellationToken));
        }
        return responses;
    }

    private async Task<MemberProfile?> FindVisibleCounterpartAsync(Guid counterpartUserId, Guid viewerUserId, CancellationToken cancellationToken)
    {
        var profile = await profiles.FindByOwnerAsync(counterpartUserId, cancellationToken);
        return profile is not null && (await access.ResolveViewAsync(profile, viewerUserId, cancellationToken)).CanView ? profile : null;
    }
}
