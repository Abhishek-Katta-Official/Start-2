using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Repositories;
using Matrimony.Shortlist.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Shortlist.Infrastructure.Repositories;

public sealed class ShortlistEntryRepository(ShortlistDbContext context) : IShortlistEntryRepository
{
    public ShortlistEntry Add(ShortlistEntry entity) => context.ShortlistEntries.Add(entity).Entity;

    public void Remove(ShortlistEntry entity) => context.ShortlistEntries.Remove(entity);

    public Task<ShortlistEntry?> FindAsync(Guid ownerUserId, Guid candidateUserId, CancellationToken cancellationToken) =>
        context.ShortlistEntries.FirstOrDefaultAsync(entry => entry.OwnerUserId == ownerUserId && entry.CandidateUserId == candidateUserId, cancellationToken);

    public async Task<IReadOnlyList<ShortlistEntry>> ListForOwnerAsync(Guid ownerUserId, CancellationToken cancellationToken) =>
        await context.ShortlistEntries.AsNoTracking().Where(entry => entry.OwnerUserId == ownerUserId).OrderByDescending(entry => entry.CreatedOn).ToListAsync(cancellationToken);

    public Task<int> CountForOwnerAsync(Guid ownerUserId, CancellationToken cancellationToken) =>
        context.ShortlistEntries.CountAsync(entry => entry.OwnerUserId == ownerUserId, cancellationToken);

    public async Task<IReadOnlyList<ShortlistEntry>> ListAsync(CancellationToken cancellationToken) =>
        await context.ShortlistEntries.AsNoTracking().ToListAsync(cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);
}
