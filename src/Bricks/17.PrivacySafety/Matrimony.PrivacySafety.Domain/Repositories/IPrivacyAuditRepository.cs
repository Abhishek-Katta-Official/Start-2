using Matrimony.PrivacySafety.Domain.Entities;

namespace Matrimony.PrivacySafety.Domain.Repositories;

public interface IPrivacyAuditRepository
{
    void Add(PrivacyAuditEntry entry);

    Task<IReadOnlyList<PrivacyAuditEntry>> ListAsync(Guid? subjectUserId, int take, CancellationToken cancellationToken);
}
