using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Enums;
using Matrimony.Shortlist.Domain.Repositories;
using Matrimony.Shortlist.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Shortlist.Infrastructure.Repositories;

public sealed class MemberShortlistRepository(ShortlistDbContext context) : IMemberShortlistRepository
{
    public MemberShortlist Add(MemberShortlist entity) => context.MemberShortlists.Add(entity).Entity;

    public void Remove(MemberShortlist entity) => context.MemberShortlists.Remove(entity);

    public Task<MemberShortlist?> FindAsync(Guid shortlistId, CancellationToken cancellationToken) =>
        context.MemberShortlists.FirstOrDefaultAsync(shortlist => shortlist.Id == shortlistId && shortlist.Status != ShortlistStatus.Deleted, cancellationToken);

    public Task<MemberShortlist?> FindDefaultAsync(Guid ownerUserId, CancellationToken cancellationToken) =>
        context.MemberShortlists.FirstOrDefaultAsync(shortlist => shortlist.OwnerUserId == ownerUserId && shortlist.IsDefault && shortlist.Status == ShortlistStatus.Active, cancellationToken);

    public async Task<IReadOnlyList<MemberShortlist>> ListForOwnerAsync(Guid ownerUserId, CancellationToken cancellationToken) =>
        await context.MemberShortlists
            .Where(shortlist => shortlist.OwnerUserId == ownerUserId && shortlist.Status != ShortlistStatus.Deleted)
            .OrderByDescending(shortlist => shortlist.IsDefault)
            .ThenBy(shortlist => shortlist.DisplayOrder)
            .ThenBy(shortlist => shortlist.CreatedOn)
            .ToListAsync(cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);
}
