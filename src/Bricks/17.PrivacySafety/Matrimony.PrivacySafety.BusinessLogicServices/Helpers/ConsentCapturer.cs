using Matrimony.PrivacySafety.BusinessLogicServices.Mappers;
using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.PrivacySafety.Domain.Repositories;
using Matrimony.PrivacySafety.Domain.Rules;
using Matrimony.PrivacySafety.DTOs.Requests;
using Matrimony.SharedKernel.Safety;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Helpers;

public sealed class ConsentCapturer(IConsentCatalogueRepository catalogue, IConsentRecordRepository records, PrivacySafetyRecorder recorder, TimeProvider timeProvider)
{
    public async Task<ConsentRecord> CaptureAsync(Guid actorUserId, Guid subjectUserId, CaptureConsentRequest request, CancellationToken cancellationToken)
    {
        var purpose = await RequirePurposeAsync(request.PurposeCode, cancellationToken);
        var capture = request.MapToCapture(subjectUserId, actorUserId, purpose);
        ConsentRules.EnsureCanCapture(purpose, capture.IsGranted, capture.Channel, timeProvider.GetUtcNow());
        var record = ConsentRecord.Capture(capture, timeProvider.GetUtcNow());
        Add(record, actorUserId);
        return record;
    }

    public async Task<ConsentRecord> WithdrawAsync(Guid userId, Guid recordId, CancellationToken cancellationToken)
    {
        var record = await RequireOwnRecordAsync(userId, recordId, cancellationToken);
        var purpose = await RequirePurposeAsync(record.PurposeCode, cancellationToken);
        ConsentRules.EnsureCanWithdraw(purpose, record, timeProvider.GetUtcNow());
        record.Withdraw(timeProvider.GetUtcNow());
        RecordChange(record, userId, "consent.withdraw");
        return record;
    }

    private async Task<ConsentPurpose> RequirePurposeAsync(string? purposeCode, CancellationToken cancellationToken) =>
        await catalogue.FindPurposeAsync(purposeCode?.Trim().ToUpperInvariant() ?? string.Empty, cancellationToken) ?? throw PrivacySafetyErrors.NotFound();

    private async Task<ConsentRecord> RequireOwnRecordAsync(Guid userId, Guid recordId, CancellationToken cancellationToken)
    {
        var record = await records.FindAsync(recordId, cancellationToken);
        return record?.SubjectUserId == userId ? record : throw PrivacySafetyErrors.NotFound();
    }

    private void Add(ConsentRecord record, Guid actorUserId)
    {
        records.Add(record);
        RecordChange(record, actorUserId, "consent.capture");
    }

    private void RecordChange(ConsentRecord record, Guid actorUserId, string action)
    {
        recorder.Raise(record.Status == ConsentStatus.Granted ? PrivacySafetyEventTypes.ConsentGranted : PrivacySafetyEventTypes.ConsentWithdrawn, record.SubjectUserId, null, record.PurposeCode);
        recorder.Audit(actorUserId, record.SubjectUserId, action, nameof(ConsentRecord), record.Id, $"{record.PurposeCode}: {record.Status}");
    }
}
