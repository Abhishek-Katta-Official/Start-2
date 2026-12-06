using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.PrivacySafety.Domain.Repositories;
using Matrimony.PrivacySafety.Domain.Rules;
using Matrimony.PrivacySafety.DTOs.Requests;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Extensions;
using Matrimony.SharedKernel.Safety;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Helpers;

public sealed class DataSubjectRequestHandler(IDataSubjectRequestRepository requests, ModerationScope scope, PrivacySafetyRecorder recorder, TimeProvider timeProvider)
{
    public const int DetailsLength = 2000;

    public async Task<DataSubjectRequest> ReceiveAsync(Guid userId, CreateDataSubjectRequest input, CancellationToken cancellationToken)
    {
        var type = await ReadNewRequestTypeAsync(userId, input.RequestType, cancellationToken);
        var request = DataSubjectRequest.Receive(userId, type, TextLimits.Optional(input.Details, DetailsLength, "Details"), timeProvider.GetUtcNow());
        requests.Add(request);
        Record(request, userId, PrivacySafetyEventTypes.DataSubjectRequestCreated);
        return request;
    }

    public async Task<DataSubjectRequest> CancelAsync(Guid userId, Guid requestId, CancellationToken cancellationToken)
    {
        var request = await requests.FindAsync(requestId, cancellationToken);
        if (request is null || request.SubjectUserId != userId) throw PrivacySafetyErrors.NotFound();
        request.MoveTo(DataSubjectRequestStatus.Cancelled, userId, null, timeProvider.GetUtcNow());
        Record(request, userId, null);
        return request;
    }

    public async Task<DataSubjectRequest> MoveAsync(Guid actorUserId, Guid requestId, MoveDataSubjectRequest input, CancellationToken cancellationToken)
    {
        var request = await RequireInScopeAsync(requestId, cancellationToken);
        var status = EnumReader.Read<DataSubjectRequestStatus>(input.Status, "Status");
        ApplyVerification(request, input.VerificationReference);
        request.MoveTo(status, actorUserId, input.Reason.TrimToNull(), timeProvider.GetUtcNow());
        Record(request, actorUserId, status == DataSubjectRequestStatus.Completed ? PrivacySafetyEventTypes.DataSubjectRequestCompleted : null);
        return request;
    }

    private static void ApplyVerification(DataSubjectRequest request, string? verificationReference)
    {
        if (verificationReference.TrimToNull() is { } reference) request.RecordVerification(reference);
    }

    private async Task<DataSubjectRequestType> ReadNewRequestTypeAsync(Guid userId, string requestType, CancellationToken cancellationToken)
    {
        var type = EnumReader.Read<DataSubjectRequestType>(requestType, "RequestType");
        return await requests.HasOpenAsync(userId, type, cancellationToken) ? throw PrivacySafetyErrors.Conflict("You already have an open request of this type.") : type;
    }

    private async Task<DataSubjectRequest> RequireInScopeAsync(Guid requestId, CancellationToken cancellationToken)
    {
        var request = await requests.FindAsync(requestId, cancellationToken) ?? throw PrivacySafetyErrors.NotFound();
        await scope.EnsureSubjectInScopeAsync(request.SubjectUserId, cancellationToken);
        return request;
    }

    private void Record(DataSubjectRequest request, Guid actorUserId, string? eventType)
    {
        if (eventType is not null) recorder.Raise(eventType, request.SubjectUserId, null, request.RequestType.ToString());
        recorder.Audit(actorUserId, request.SubjectUserId, "data_request.status", nameof(DataSubjectRequest), request.Id, $"{request.RequestType}: {request.Status}");
    }
}
