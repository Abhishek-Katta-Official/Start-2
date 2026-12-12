using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.Profile.Domain.Rules;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public sealed class PhotoRequestFinder(IPhotoAccessRequestRepository requests)
{
    public async Task<PhotoAccessRequest> RequireAsync(Guid memberUserId, Guid requestId, PhotoRequestDirection direction, CancellationToken cancellationToken)
    {
        var request = await requests.FindAsync(requestId, cancellationToken);
        if (request is null || !request.BelongsTo(memberUserId, direction)) throw ProfileErrors.PhotoRequestNotFound();
        return request;
    }
}
