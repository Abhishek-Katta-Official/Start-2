using Matrimony.Matching.Domain.Entities;
using Matrimony.Matching.Domain.Repositories;
using Matrimony.Matching.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Matching.Infrastructure.Repositories;

public sealed class MatchOverrideRepository(MatchingDbContext context) : IMatchOverrideRepository
{
    public MatchOverride Add(MatchOverride entity) => context.MatchOverrides.Add(entity).Entity;

    public void Remove(MatchOverride entity) => context.MatchOverrides.Remove(entity);

    public Task<MatchOverride?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.MatchOverrides.FirstOrDefaultAsync(matchOverride => matchOverride.Id == id, cancellationToken);

    public async Task<IReadOnlyList<MatchOverride>> ListForMemberAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        await context.MatchOverrides
            .Where(matchOverride => matchOverride.MemberUserId == memberUserId)
            .OrderByDescending(matchOverride => matchOverride.CreatedOn)
            .ToListAsync(cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);
}
