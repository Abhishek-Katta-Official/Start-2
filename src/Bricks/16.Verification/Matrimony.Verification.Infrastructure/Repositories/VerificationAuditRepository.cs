using Matrimony.Verification.Domain.Entities;
using Matrimony.Verification.Domain.Repositories;
using Matrimony.Verification.Domain.Rules;
using Matrimony.Verification.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Verification.Infrastructure.Repositories;

public sealed class VerificationAuditRepository(VerificationDbContext context) : IVerificationAuditRepository
{
    public void Add(VerificationAuditEntry entry) => context.VerificationAuditEntries.Add(entry);

    public async Task<IReadOnlyList<VerificationAuditEntry>> ListByCaseAsync(Guid caseId, CancellationToken cancellationToken) =>
        await context.VerificationAuditEntries.AsNoTracking().Where(entry => entry.VerificationCaseId == caseId).OrderBy(entry => entry.OccurredOn).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Guid>> ListOpenedEvidenceIdsAsync(Guid caseId, Guid reviewerUserId, CancellationToken cancellationToken) =>
        await context.VerificationAuditEntries
            .Where(entry => entry.VerificationCaseId == caseId && entry.ActorUserId == reviewerUserId && entry.Action == VerificationAuditActions.EvidenceOpened && entry.EvidenceId != null)
            .Select(entry => entry.EvidenceId!.Value)
            .Distinct()
            .ToListAsync(cancellationToken);
}
