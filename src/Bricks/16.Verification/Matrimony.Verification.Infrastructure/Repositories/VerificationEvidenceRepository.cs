using Matrimony.Verification.Domain.Entities;
using Matrimony.Verification.Domain.Repositories;
using Matrimony.Verification.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Verification.Infrastructure.Repositories;

public sealed class VerificationEvidenceRepository(VerificationDbContext context) : IVerificationEvidenceRepository
{
    public void Add(VerificationEvidence evidence) => context.VerificationEvidence.Add(evidence);

    public void Remove(VerificationEvidence evidence) => context.VerificationEvidence.Remove(evidence);

    public async Task<IReadOnlyList<VerificationEvidence>> ListAsync(IReadOnlyCollection<Guid> caseIds, CancellationToken cancellationToken) =>
        await context.VerificationEvidence.Where(file => caseIds.Contains(file.VerificationCaseId)).OrderBy(file => file.UploadedOn).ToListAsync(cancellationToken);
}
