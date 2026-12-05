using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Repositories;
using Matrimony.Shortlist.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Shortlist.Infrastructure.Repositories;

public sealed class ShortlistOutboxRepository(ShortlistDbContext context) : IShortlistOutboxRepository
{
    public ShortlistOutboxMessage Add(ShortlistOutboxMessage message) => context.ShortlistOutboxMessages.Add(message).Entity;

    public async Task<IReadOnlyList<ShortlistOutboxMessage>> ListPendingAsync(int take, CancellationToken cancellationToken) =>
        await context.ShortlistOutboxMessages
            .Where(message => message.PublishedOn == null && message.AttemptCount < ShortlistOutboxMessage.MaximumAttempts)
            .OrderBy(message => message.OccurredOn)
            .Take(take)
            .ToListAsync(cancellationToken);
}
