using Matrimony.Admin.Domain.Entities;

namespace Matrimony.Admin.Domain.Repositories;

public interface IAuditEntryRepository
{
    Task AddAsync(AuditEntry entity, CancellationToken cancellationToken);

    Task<AuditEntry?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<AuditEntry>> ListAsync(CancellationToken cancellationToken);
}
