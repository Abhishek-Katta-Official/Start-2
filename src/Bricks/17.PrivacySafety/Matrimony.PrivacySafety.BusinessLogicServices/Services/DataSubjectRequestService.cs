using Matrimony.PrivacySafety.BusinessLogicServices.Helpers;
using Matrimony.PrivacySafety.BusinessLogicServices.Interfaces;
using Matrimony.PrivacySafety.BusinessLogicServices.Mappers;
using Matrimony.PrivacySafety.Domain.Repositories;
using Matrimony.PrivacySafety.DTOs.Requests;
using Matrimony.PrivacySafety.DTOs.Responses;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Services;

public sealed class DataSubjectRequestService(IDataSubjectRequestRepository requests, DataSubjectRequestHandler handler, PrivacySafetyCommitter committer) : IDataSubjectRequestService
{
    public const int OpenQueueSize = 200;

    public async Task<DataSubjectRequestResponse> CreateAsync(Guid userId, CreateDataSubjectRequest request, CancellationToken cancellationToken)
    {
        var received = await handler.ReceiveAsync(userId, request, cancellationToken);
        await committer.CommitAsync(cancellationToken);
        return received.MapToResponse();
    }

    public async Task<IReadOnlyList<DataSubjectRequestResponse>> ListMineAsync(Guid userId, CancellationToken cancellationToken) =>
        (await requests.ListBySubjectAsync(userId, cancellationToken)).Select(request => request.MapToResponse()).ToList();

    public async Task<DataSubjectRequestResponse> CancelAsync(Guid userId, Guid requestId, CancellationToken cancellationToken)
    {
        var cancelled = await handler.CancelAsync(userId, requestId, cancellationToken);
        await committer.CommitAsync(cancellationToken);
        return cancelled.MapToResponse();
    }

    public async Task<IReadOnlyList<DataSubjectRequestResponse>> ListOpenAsync(CancellationToken cancellationToken) =>
        (await requests.ListOpenAsync(OpenQueueSize, cancellationToken)).Select(request => request.MapToResponse()).ToList();

    public async Task<DataSubjectRequestResponse> MoveAsync(Guid actorUserId, Guid requestId, MoveDataSubjectRequest request, CancellationToken cancellationToken)
    {
        var moved = await handler.MoveAsync(actorUserId, requestId, request, cancellationToken);
        await committer.CommitAsync(cancellationToken);
        return moved.MapToResponse();
    }
}
