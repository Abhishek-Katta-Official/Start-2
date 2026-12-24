using Matrimony.Matchmaker.Domain.Entities;
using Matrimony.Matchmaker.Domain.Enums;
using Matrimony.Matchmaker.Domain.Repositories;
using Matrimony.Matchmaker.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Matchmaker.Infrastructure.Repositories;

public sealed class MatchmakerDelegationRepository(MatchmakerDbContext context) : IMatchmakerDelegationRepository
{
    public MatchmakerDelegation Add(MatchmakerDelegation delegation) => context.MatchmakerDelegations.Add(delegation).Entity;

    public Task<MatchmakerDelegation?> FindActiveAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        context.MatchmakerDelegations.FirstOrDefaultAsync(delegation => delegation.MemberUserId == memberUserId && delegation.Status == MatchmakerDelegationStatus.Active, cancellationToken);

    public Task<MatchmakerDelegation?> ReadLatestAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        context.MatchmakerDelegations.AsNoTracking().Where(delegation => delegation.MemberUserId == memberUserId).OrderByDescending(delegation => delegation.GrantedOn).FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<MatchmakerDelegation>> ListEffectiveAsync(IReadOnlyCollection<Guid> memberUserIds, DateTimeOffset now, CancellationToken cancellationToken) =>
        await context.MatchmakerDelegations.AsNoTracking()
            .Where(delegation => memberUserIds.Contains(delegation.MemberUserId) && delegation.Status == MatchmakerDelegationStatus.Active && delegation.ExpiresOn > now)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<MatchmakerDelegation>> ListDueAsync(DateTimeOffset now, int take, CancellationToken cancellationToken) =>
        await context.MatchmakerDelegations.Where(delegation => delegation.Status == MatchmakerDelegationStatus.Active && delegation.ExpiresOn <= now).OrderBy(delegation => delegation.ExpiresOn).Take(take).ToListAsync(cancellationToken);
}
