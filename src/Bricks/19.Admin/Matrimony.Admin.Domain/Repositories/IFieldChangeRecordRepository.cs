using Matrimony.Admin.Domain.Entities;
using Matrimony.Admin.Domain.Queries;

namespace Matrimony.Admin.Domain.Repositories;

public interface IFieldChangeRecordRepository
{
    Task AddRangeAsync(IEnumerable<FieldChangeRecord> records, CancellationToken cancellationToken);

    Task<FieldChangeRecord?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<FieldChangeRecord>> ListAsync(FieldChangeQuery query, CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
