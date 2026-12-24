using Matrimony.Verification.Domain.Entities;
using Matrimony.Verification.Domain.Repositories;
using Matrimony.Verification.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Verification.Infrastructure.Repositories;

public sealed class VerificationOutboxRepository(VerificationDbContext context) : IVerificationOutboxRepository
{
    public void Add(VerificationOutboxMessage message) => context.VerificationOutboxMessages.Add(message);

    public async Task<IReadOnlyList<VerificationOutboxMessage>> ListPendingAsync(int take, CancellationToken cancellationToken) =>
        await context.VerificationOutboxMessages
            .Where(message => message.PublishedOn == null && message.AttemptCount < VerificationOutboxMessage.MaximumAttempts)
            .OrderBy(message => message.OccurredOn)
            .Take(take)
            .ToListAsync(cancellationToken);
}
