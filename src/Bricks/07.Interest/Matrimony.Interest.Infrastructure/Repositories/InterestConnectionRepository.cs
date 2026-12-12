using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Enums;
using Matrimony.Interest.Domain.Repositories;
using Matrimony.Interest.Domain.Rules;
using Matrimony.Interest.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Interest.Infrastructure.Repositories;

public sealed class InterestConnectionRepository(InterestDbContext context) : IInterestConnectionRepository
{
    public InterestConnection Add(InterestConnection entity) => context.InterestConnections.Add(entity).Entity;

    public Task<InterestConnection?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.InterestConnections.FirstOrDefaultAsync(connection => connection.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Guid>> ListActiveCounterpartsAsync(Guid memberUserId, IReadOnlyCollection<Guid> otherMemberUserIds, CancellationToken cancellationToken) =>
        await context.InterestConnections.AsNoTracking()
            .Where(connection => connection.Status == InterestConnectionStatus.Active)
            .Where(connection => (connection.MemberAUserId == memberUserId && otherMemberUserIds.Contains(connection.MemberBUserId)) || (connection.MemberBUserId == memberUserId && otherMemberUserIds.Contains(connection.MemberAUserId)))
            .Select(connection => connection.MemberAUserId == memberUserId ? connection.MemberBUserId : connection.MemberAUserId)
            .Distinct()
            .ToListAsync(cancellationToken);

    public Task<InterestConnection?> FindOpenBetweenAsync(Guid memberUserId, Guid otherMemberUserId, CancellationToken cancellationToken)
    {
        var (first, second) = InterestConnectionRules.Order(memberUserId, otherMemberUserId);
        return context.InterestConnections
            .Where(connection => connection.MemberAUserId == first && connection.MemberBUserId == second && connection.Status != InterestConnectionStatus.Closed)
            .OrderByDescending(connection => connection.EstablishedOn)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<InterestConnection>> ListForMemberAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        await context.InterestConnections
            .Where(connection => connection.MemberAUserId == memberUserId || connection.MemberBUserId == memberUserId)
            .OrderByDescending(connection => connection.EstablishedOn)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<InterestConnection>> ListOpenAsync(int skip, int take, CancellationToken cancellationToken) =>
        await context.InterestConnections
            .Where(connection => connection.Status == InterestConnectionStatus.Active || connection.Status == InterestConnectionStatus.Paused)
            .OrderBy(connection => connection.EstablishedOn).ThenBy(connection => connection.Id)
            .Skip(skip).Take(take)
            .ToListAsync(cancellationToken);

    public Task<int> CountOpenAsync(CancellationToken cancellationToken) =>
        context.InterestConnections.CountAsync(connection => connection.Status == InterestConnectionStatus.Active || connection.Status == InterestConnectionStatus.Paused, cancellationToken);
}
