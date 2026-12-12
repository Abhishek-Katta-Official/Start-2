using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.Profile.Domain.Values;
using Matrimony.Profile.DTOs.Responses;

namespace Matrimony.Profile.Tests;

public sealed class FakePhotoAccessRequestService : IPhotoAccessRequestService
{
    public List<(Guid First, Guid Second)> Closed { get; } = [];

    public Task<int> CloseBetweenAsync(Guid firstUserId, Guid secondUserId, CancellationToken cancellationToken)
    {
        Closed.Add((firstUserId, secondUserId));
        return Task.FromResult(1);
    }

    public Task<PhotoAccessRequestResponse> RequestAsync(PhotoRequestActor actor, Guid profileId, CancellationToken cancellationToken) => throw new NotSupportedException();

    public Task<PhotoAccessRequestResponse> WithdrawAsync(PhotoRequestActor actor, Guid requestId, CancellationToken cancellationToken) => throw new NotSupportedException();

    public Task<IReadOnlyList<PhotoAccessRequestResponse>> ListAsync(PhotoRequestActor actor, string? direction, string? status, CancellationToken cancellationToken) => throw new NotSupportedException();

    public Task<PhotoAccessRequestResponse> ApproveAsync(PhotoRequestActor actor, Guid requestId, CancellationToken cancellationToken) => throw new NotSupportedException();

    public Task<PhotoAccessRequestResponse> DeclineAsync(PhotoRequestActor actor, Guid requestId, CancellationToken cancellationToken) => throw new NotSupportedException();

    public Task<PhotoAccessRequestResponse> RevokeAsync(PhotoRequestActor actor, Guid requestId, CancellationToken cancellationToken) => throw new NotSupportedException();
}
