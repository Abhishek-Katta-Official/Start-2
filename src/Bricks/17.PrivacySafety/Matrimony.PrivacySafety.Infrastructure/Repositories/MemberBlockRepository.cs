using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.PrivacySafety.Domain.Repositories;
using Matrimony.PrivacySafety.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.PrivacySafety.Infrastructure.Repositories;

public sealed class MemberBlockRepository(PrivacySafetyDbContext context) : IMemberBlockRepository
{
    public void Add(MemberBlock block) => context.MemberBlocks.Add(block);

    public Task<MemberBlock?> FindAsync(Guid blockerUserId, Guid blockedUserId, CancellationToken cancellationToken) =>
        context.MemberBlocks.FirstOrDefaultAsync(block => block.BlockerUserId == blockerUserId && block.BlockedUserId == blockedUserId, cancellationToken);

    public async Task<IReadOnlyList<MemberBlock>> ListActiveByBlockerAsync(Guid blockerUserId, CancellationToken cancellationToken) =>
        await context.MemberBlocks.AsNoTracking()
            .Where(block => block.BlockerUserId == blockerUserId && block.Status == BlockStatus.Active)
            .OrderByDescending(block => block.BlockedOn)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Guid>> ListRelatedUserIdsAsync(Guid userId, CancellationToken cancellationToken) =>
        await context.MemberBlocks.AsNoTracking()
            .Where(block => block.Status == BlockStatus.Active && (block.BlockerUserId == userId || block.BlockedUserId == userId))
            .Select(block => block.BlockerUserId == userId ? block.BlockedUserId : block.BlockerUserId)
            .Distinct()
            .ToListAsync(cancellationToken);

    public Task<bool> IsBlockedEitherWayAsync(Guid firstUserId, Guid secondUserId, CancellationToken cancellationToken) =>
        context.MemberBlocks.AnyAsync(
            block => block.Status == BlockStatus.Active
                && (block.BlockerUserId == firstUserId && block.BlockedUserId == secondUserId || block.BlockerUserId == secondUserId && block.BlockedUserId == firstUserId),
            cancellationToken);

    public Task<int> CountActiveAsync(CancellationToken cancellationToken) =>
        context.MemberBlocks.CountAsync(block => block.Status == BlockStatus.Active, cancellationToken);
}
