using Matrimony.PrivacySafety.Domain.Entities;

namespace Matrimony.PrivacySafety.Domain.Repositories;

public interface IConsentRecordRepository
{
    void Add(ConsentRecord record);

    Task<ConsentRecord?> FindAsync(Guid recordId, CancellationToken cancellationToken);

    Task<IReadOnlyList<ConsentRecord>> ListBySubjectAsync(Guid subjectUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<Guid>> ListSubjectsWithEvidenceAsync(IReadOnlyCollection<string> evidenceReferences, CancellationToken cancellationToken);
}
