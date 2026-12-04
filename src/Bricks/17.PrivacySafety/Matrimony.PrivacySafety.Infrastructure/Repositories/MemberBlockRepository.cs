using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Repositories;
using Matrimony.PrivacySafety.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.PrivacySafety.Infrastructure.Repositories;

public sealed class MemberBlockRepository(PrivacySafetyDbContext context) : IMemberBlockRepository
{
    public void Add(MemberBlock block) => context.MemberBlocks.Add(block);

    public void Remove(MemberBlock block) => context.MemberBlocks.Remove(block);

    public Task<MemberBlock?> FindAsync(Guid blockerUserId, Guid blockedUserId, CancellationToken cancellationToken) =>
        context.MemberBlocks.FirstOrDefaultAsync(block => block.BlockerUserId == blockerUserId && block.BlockedUserId == blockedUserId, cancellationToken);

    public async Task<IReadOnlyList<MemberBlock>> ListByBlockerAsync(Guid blockerUserId, CancellationToken cancellationToken) =>
        await context.MemberBlocks.AsNoTracking().Where(block => block.BlockerUserId == blockerUserId).OrderByDescending(block => block.BlockedOn).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Guid>> ListRelatedUserIdsAsync(Guid userId, CancellationToken cancellationToken) =>
        await context.MemberBlocks.AsNoTracking()
            .Where(block => block.BlockerUserId == userId || block.BlockedUserId == userId)
            .Select(block => block.BlockerUserId == userId ? block.BlockedUserId : block.BlockerUserId)
            .Distinct()
            .ToListAsync(cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);
}
