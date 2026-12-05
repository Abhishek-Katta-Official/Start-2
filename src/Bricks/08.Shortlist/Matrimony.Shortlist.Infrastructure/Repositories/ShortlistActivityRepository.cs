using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Repositories;
using Matrimony.Shortlist.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Shortlist.Infrastructure.Repositories;

public sealed class ShortlistActivityRepository(ShortlistDbContext context) : IShortlistActivityRepository
{
    public ShortlistActivity Add(ShortlistActivity activity) => context.ShortlistActivities.Add(activity).Entity;

    public async Task<IReadOnlyList<ShortlistActivity>> ListForEntryAsync(Guid entryId, CancellationToken cancellationToken) =>
        await context.ShortlistActivities.AsNoTracking()
            .Where(activity => activity.ShortlistEntryId == entryId)
            .OrderByDescending(activity => activity.OccurredOn)
            .Take(100)
            .ToListAsync(cancellationToken);
}
