using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Repositories;
using Matrimony.Interest.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Interest.Infrastructure.Repositories;

public sealed class InterestOutboxRepository(InterestDbContext context) : IInterestOutboxRepository
{
    public InterestOutboxMessage Add(InterestOutboxMessage message) => context.InterestOutboxMessages.Add(message).Entity;

    public async Task<IReadOnlyList<InterestOutboxMessage>> ListPendingAsync(int take, CancellationToken cancellationToken) =>
        await context.InterestOutboxMessages
            .Where(message => message.PublishedOn == null && message.AttemptCount < InterestOutboxMessage.MaximumAttempts)
            .OrderBy(message => message.OccurredOn)
            .Take(take)
            .ToListAsync(cancellationToken);
}
