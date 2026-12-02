using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Member.Infrastructure.Repositories;

public sealed class MemberOutboxRepository(MemberDbContext context) : IMemberOutboxRepository
{
    public async Task<IReadOnlyList<MemberOutboxMessage>> ListPendingAsync(int take, CancellationToken cancellationToken) =>
        await context.MemberOutboxMessages
            .Where(message => message.PublishedOn == null && message.AttemptCount < MemberOutboxMessage.MaximumAttempts)
            .OrderBy(message => message.OccurredOn)
            .Take(take)
            .ToListAsync(cancellationToken);
}
