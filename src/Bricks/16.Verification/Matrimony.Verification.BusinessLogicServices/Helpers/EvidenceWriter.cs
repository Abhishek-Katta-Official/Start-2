using Matrimony.Verification.Domain.Entities;
using Matrimony.Verification.Domain.Enums;
using Matrimony.Verification.Domain.Repositories;
using Matrimony.Verification.Domain.Rules;
using Matrimony.Verification.Domain.Values;
using Matrimony.Verification.DTOs.Requests;

namespace Matrimony.Verification.BusinessLogicServices.Helpers;

public sealed class EvidenceWriter(VerificationCaseLoader loader, IVerificationEvidenceRepository repository, EvidenceVault vault, VerificationRecorder recorder, VerificationCommitter committer)
{
    public async Task AddAsync(VerificationCase item, VerificationActor actor, VerificationUpload upload, CancellationToken cancellationToken)
    {
        EnsureChangeable(item);
        var stored = await vault.StoreAsync(upload, (await loader.ListEvidenceAsync(item, cancellationToken)).Count, cancellationToken);
        var evidence = VerificationEvidence.Add(item.Id, stored, actor.UserId, recorder.Now);
        repository.Add(evidence);
        recorder.Audit(item, actor.UserId, VerificationAuditActions.EvidenceAdded, evidence.Id);
        await CommitOrDiscardAsync(stored, cancellationToken);
    }

    public async Task RemoveAsync(VerificationCase item, VerificationActor actor, Guid evidenceId, CancellationToken cancellationToken)
    {
        EnsureChangeable(item);
        var evidence = await RequireAsync(item, evidenceId, cancellationToken);
        await vault.PurgeAsync(evidence, cancellationToken);
        repository.Remove(evidence);
        recorder.Audit(item, actor.UserId, VerificationAuditActions.EvidenceRemoved, evidence.Id);
        await committer.CommitAsync(cancellationToken);
    }

    public async Task<VerificationEvidence> RequireAsync(VerificationCase item, Guid evidenceId, CancellationToken cancellationToken) =>
        (await loader.ListEvidenceAsync(item, cancellationToken)).FirstOrDefault(file => file.Id == evidenceId) ?? throw VerificationErrors.NotFound();

    private async Task CommitOrDiscardAsync(StoredEvidence stored, CancellationToken cancellationToken)
    {
        try
        {
            await committer.CommitAsync(cancellationToken);
        }
        catch
        {
            await vault.DiscardAsync(stored);
            throw;
        }
    }

    private static void EnsureChangeable(VerificationCase item)
    {
        if (item.Status != VerificationCaseStatus.EvidencePending) throw VerificationErrors.Conflict("Files can't be changed after the check was sent for review.");
    }
}
