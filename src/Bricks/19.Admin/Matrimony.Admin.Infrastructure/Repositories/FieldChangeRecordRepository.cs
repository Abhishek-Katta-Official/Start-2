using Matrimony.Admin.Domain.Entities;
using Matrimony.Admin.Domain.Queries;
using Matrimony.Admin.Domain.Repositories;
using Matrimony.Admin.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Admin.Infrastructure.Repositories;

public sealed class FieldChangeRecordRepository(AdminDbContext context) : IFieldChangeRecordRepository
{
    public async Task AddRangeAsync(IEnumerable<FieldChangeRecord> records, CancellationToken cancellationToken)
    {
        context.FieldChanges.AddRange(records);
        await context.SaveChangesAsync(cancellationToken);
    }

    public Task<FieldChangeRecord?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.FieldChanges.FirstOrDefaultAsync(change => change.Id == id, cancellationToken);

    public async Task<IReadOnlyList<FieldChangeRecord>> ListAsync(FieldChangeQuery query, CancellationToken cancellationToken) =>
        await context.FieldChanges
            .AsNoTracking()
            .Where(change => query.SubjectUserId == null || change.SubjectUserId == query.SubjectUserId)
            .Where(change => query.ChangedBy == null || change.ChangedBy == query.ChangedBy)
            .Where(change => query.Since == null || change.ChangedOn >= query.Since)
            .OrderByDescending(change => change.ChangedOn)
            .Take(query.Take)
            .ToListAsync(cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);
}
