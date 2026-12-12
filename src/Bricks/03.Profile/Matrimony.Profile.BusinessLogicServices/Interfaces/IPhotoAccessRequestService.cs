using Matrimony.Profile.Domain.Values;
using Matrimony.Profile.DTOs.Responses;

namespace Matrimony.Profile.BusinessLogicServices.Interfaces;

public interface IPhotoAccessRequestService
{
    Task<PhotoAccessRequestResponse> RequestAsync(PhotoRequestActor actor, Guid profileId, CancellationToken cancellationToken);

    Task<PhotoAccessRequestResponse> WithdrawAsync(PhotoRequestActor actor, Guid requestId, CancellationToken cancellationToken);

    Task<IReadOnlyList<PhotoAccessRequestResponse>> ListAsync(PhotoRequestActor actor, string? direction, string? status, CancellationToken cancellationToken);

    Task<PhotoAccessRequestResponse> ApproveAsync(PhotoRequestActor actor, Guid requestId, CancellationToken cancellationToken);

    Task<PhotoAccessRequestResponse> DeclineAsync(PhotoRequestActor actor, Guid requestId, CancellationToken cancellationToken);

    Task<PhotoAccessRequestResponse> RevokeAsync(PhotoRequestActor actor, Guid requestId, CancellationToken cancellationToken);

    Task<int> CloseBetweenAsync(Guid firstUserId, Guid secondUserId, CancellationToken cancellationToken);
}
