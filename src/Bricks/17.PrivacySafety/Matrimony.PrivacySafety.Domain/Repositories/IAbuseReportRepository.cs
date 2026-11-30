using Matrimony.PrivacySafety.Domain.Entities;

namespace Matrimony.PrivacySafety.Domain.Repositories;

public interface IAbuseReportRepository
{
    Task AddAsync(AbuseReport entity, CancellationToken cancellationToken);

    Task<AbuseReport?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<AbuseReport>> ListAsync(CancellationToken cancellationToken);
}
