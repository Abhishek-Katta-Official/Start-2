using Matrimony.Tenant.Domain.Entities;
using Matrimony.Tenant.Domain.Repositories;
using Matrimony.Tenant.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Tenant.Infrastructure.Repositories;

public sealed class TenantOutboxRepository(TenantDbContext context) : ITenantOutboxRepository
{
    public async Task<IReadOnlyList<TenantOutboxMessage>> ListPendingAsync(int take, CancellationToken cancellationToken) =>
        await context.TenantOutboxMessages
            .Where(message => message.PublishedOn == null && message.AttemptCount < TenantOutboxMessage.MaximumAttempts)
            .OrderBy(message => message.OccurredOn)
            .Take(take)
            .ToListAsync(cancellationToken);
}
