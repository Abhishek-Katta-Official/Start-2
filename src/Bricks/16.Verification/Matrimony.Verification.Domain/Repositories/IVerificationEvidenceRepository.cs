using Matrimony.Verification.Domain.Entities;

namespace Matrimony.Verification.Domain.Repositories;

public interface IVerificationEvidenceRepository
{
    void Add(VerificationEvidence evidence);

    void Remove(VerificationEvidence evidence);

    Task<IReadOnlyList<VerificationEvidence>> ListAsync(IReadOnlyCollection<Guid> caseIds, CancellationToken cancellationToken);
}
