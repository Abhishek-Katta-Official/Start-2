using Matrimony.Matchmaker.Domain.Entities;
using Matrimony.Matchmaker.Domain.Repositories;
using Matrimony.Matchmaker.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Matchmaker.Infrastructure.Repositories;

public sealed class MatchmakerOutboxRepository(MatchmakerDbContext context) : IMatchmakerOutboxRepository
{
    public void Add(MatchmakerOutboxMessage message) => context.MatchmakerOutboxMessages.Add(message);

    public async Task<IReadOnlyDictionary<Guid, bool>> ListUndeliveredMembersAsync(CancellationToken cancellationToken) =>
        await context.MatchmakerOutboxMessages
            .Where(message => message.PublishedOn == null)
            .GroupBy(message => message.MemberUserId)
            .ToDictionaryAsync(group => group.Key, group => group.Any(message => message.AttemptCount < MatchmakerOutboxMessage.MaximumAttempts), cancellationToken);

    public async Task<IReadOnlyList<MatchmakerOutboxMessage>> ListPendingAsync(int take, CancellationToken cancellationToken) =>
        await context.MatchmakerOutboxMessages
            .Where(message => message.PublishedOn == null && message.AttemptCount < MatchmakerOutboxMessage.MaximumAttempts)
            .OrderBy(message => message.OccurredOn)
            .Take(take)
            .ToListAsync(cancellationToken);
}
