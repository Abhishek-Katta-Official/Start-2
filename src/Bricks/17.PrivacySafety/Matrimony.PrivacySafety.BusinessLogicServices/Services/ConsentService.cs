using Matrimony.PrivacySafety.BusinessLogicServices.Helpers;
using Matrimony.PrivacySafety.BusinessLogicServices.Interfaces;
using Matrimony.PrivacySafety.BusinessLogicServices.Mappers;
using Matrimony.PrivacySafety.Domain.Repositories;
using Matrimony.PrivacySafety.DTOs.Requests;
using Matrimony.PrivacySafety.DTOs.Responses;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Services;

public sealed class ConsentService(
    IConsentCatalogueRepository catalogue,
    IConsentRecordRepository records,
    ConsentCapturer capturer,
    ConsentTextPublisher publisher,
    PrivacySafetyCommitter committer,
    TimeProvider timeProvider) : IConsentService
{
    public async Task<IReadOnlyList<ConsentPurposeResponse>> ListPurposesAsync(CancellationToken cancellationToken)
    {
        var purposes = await catalogue.ListPurposesAsync(cancellationToken);
        var texts = await catalogue.ListTextsAsync(cancellationToken);
        return purposes.Where(purpose => purpose.IsEffectiveOn(timeProvider.GetUtcNow())).Select(purpose => purpose.MapToResponse(texts)).ToList();
    }

    public async Task<IReadOnlyList<ConsentRecordResponse>> ListAsync(Guid subjectUserId, CancellationToken cancellationToken) =>
        (await records.ListBySubjectAsync(subjectUserId, cancellationToken)).Select(record => record.MapToResponse(timeProvider.GetUtcNow())).ToList();

    public async Task<ConsentRecordResponse> CaptureAsync(Guid actorUserId, Guid subjectUserId, CaptureConsentRequest request, CancellationToken cancellationToken)
    {
        var record = await capturer.CaptureAsync(actorUserId, subjectUserId, request, cancellationToken);
        await committer.CommitAsync(cancellationToken);
        return record.MapToResponse(timeProvider.GetUtcNow());
    }

    public async Task<ConsentRecordResponse> WithdrawAsync(Guid userId, Guid recordId, CancellationToken cancellationToken)
    {
        var record = await capturer.WithdrawAsync(userId, recordId, cancellationToken);
        await committer.CommitAsync(cancellationToken);
        return record.MapToResponse(timeProvider.GetUtcNow());
    }

    public async Task<ConsentPurposeResponse> PublishTextAsync(Guid actorUserId, string purposeCode, PublishConsentTextRequest request, CancellationToken cancellationToken)
    {
        var purpose = await publisher.PublishAsync(actorUserId, purposeCode, request, cancellationToken);
        await committer.CommitAsync(cancellationToken);
        return purpose.MapToResponse(await catalogue.ListTextsAsync(cancellationToken));
    }
}
