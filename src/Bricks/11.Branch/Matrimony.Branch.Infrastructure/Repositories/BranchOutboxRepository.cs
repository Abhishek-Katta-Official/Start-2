using Matrimony.Branch.Domain.Entities;
using Matrimony.Branch.Domain.Repositories;
using Matrimony.Branch.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Branch.Infrastructure.Repositories;

public sealed class BranchOutboxRepository(BranchDbContext context) : IBranchOutboxRepository
{
    public void Add(BranchOutboxMessage message) => context.BranchOutboxMessages.Add(message);

    public async Task<IReadOnlyList<BranchOutboxMessage>> ListPendingAsync(int take, CancellationToken cancellationToken) =>
        await context.BranchOutboxMessages
            .Where(message => message.PublishedOn == null && message.AttemptCount < BranchOutboxMessage.MaximumAttempts)
            .OrderBy(message => message.OccurredOn)
            .Take(take)
            .ToListAsync(cancellationToken);
}
