using Matrimony.Subscription.Domain.Entities;
using Matrimony.Subscription.Domain.Repositories;
using Matrimony.Subscription.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Subscription.Infrastructure.Repositories;

public sealed class SubscriptionOutboxRepository(SubscriptionDbContext context) : ISubscriptionOutboxRepository
{
    public void Add(SubscriptionOutboxMessage message) => context.SubscriptionOutboxMessages.Add(message);

    public async Task<IReadOnlyList<SubscriptionOutboxMessage>> ListPendingAsync(int take, CancellationToken cancellationToken) =>
        await context.SubscriptionOutboxMessages
            .Where(message => message.PublishedOn == null && message.AttemptCount < SubscriptionOutboxMessage.MaximumAttempts)
            .OrderBy(message => message.OccurredOn)
            .Take(take)
            .ToListAsync(cancellationToken);
}
