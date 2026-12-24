using Matrimony.Verification.Domain.Entities;

namespace Matrimony.Verification.Domain.Repositories;

public interface IVerificationAuditRepository
{
    void Add(VerificationAuditEntry entry);

    Task<IReadOnlyList<VerificationAuditEntry>> ListByCaseAsync(Guid caseId, CancellationToken cancellationToken);

    Task<IReadOnlyList<Guid>> ListOpenedEvidenceIdsAsync(Guid caseId, Guid reviewerUserId, CancellationToken cancellationToken);
}
