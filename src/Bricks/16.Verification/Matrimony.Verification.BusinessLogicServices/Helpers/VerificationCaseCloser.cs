using Matrimony.SharedKernel.Verification;
using Matrimony.Verification.Domain.Entities;
using Matrimony.Verification.Domain.Enums;
using Matrimony.Verification.Domain.Repositories;
using Matrimony.Verification.Domain.Rules;

namespace Matrimony.Verification.BusinessLogicServices.Helpers;

public sealed class VerificationCaseCloser(VerificationCaseLoader loader, IVerificationRecordRepository records, EvidenceVault vault, VerificationRecorder recorder)
{
    public async Task WithdrawAsync(VerificationCase item, Guid? actorUserId, string reasonCode, CancellationToken cancellationToken)
    {
        item.Withdraw(reasonCode, recorder.Now);
        (await records.FindOpenAppealAsync(item.Id, cancellationToken))?.Close(VerificationAppealStatus.Withdrawn, actorUserId ?? item.MemberUserId, recorder.Now);
        await PurgeAsync(item, cancellationToken);
        recorder.Audit(item, actorUserId, VerificationAuditActions.Withdrawn, code: reasonCode);
        recorder.Raise(VerificationEventTypes.Withdrawn, item);
    }

    public void Expire(VerificationCase item, string reasonCode, string? eventType)
    {
        item.Expire(reasonCode);
        recorder.Audit(item, null, VerificationAuditActions.Expired, code: reasonCode);
        if (eventType is not null) recorder.Raise(eventType, item);
    }

    public async Task PurgeAsync(VerificationCase item, CancellationToken cancellationToken)
    {
        foreach (var evidence in await loader.ListEvidenceAsync(item, cancellationToken))
        {
            await vault.PurgeAsync(evidence, cancellationToken);
            recorder.Audit(item, null, VerificationAuditActions.EvidencePurged, evidence.Id);
        }
        item.MarkEvidencePurged();
    }
}
