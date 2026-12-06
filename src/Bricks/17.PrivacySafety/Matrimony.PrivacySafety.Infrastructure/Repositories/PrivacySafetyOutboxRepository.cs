using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Repositories;
using Matrimony.PrivacySafety.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.PrivacySafety.Infrastructure.Repositories;

public sealed class PrivacySafetyOutboxRepository(PrivacySafetyDbContext context) : IPrivacySafetyOutboxRepository
{
    public void Add(PrivacySafetyOutboxMessage message) => context.PrivacySafetyOutboxMessages.Add(message);

    public async Task<IReadOnlyList<PrivacySafetyOutboxMessage>> ListPendingAsync(int take, CancellationToken cancellationToken) =>
        await context.PrivacySafetyOutboxMessages
            .Where(message => message.PublishedOn == null && message.AttemptCount < PrivacySafetyOutboxMessage.MaximumAttempts)
            .OrderBy(message => message.OccurredOn)
            .Take(take)
            .ToListAsync(cancellationToken);
}
