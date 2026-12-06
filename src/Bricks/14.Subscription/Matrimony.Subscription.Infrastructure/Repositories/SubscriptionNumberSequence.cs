using Matrimony.Subscription.Domain.Repositories;
using Matrimony.Subscription.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Subscription.Infrastructure.Repositories;

public sealed class SubscriptionNumberSequence(SubscriptionDbContext context) : ISubscriptionNumberSequence
{
    public async Task<string> NextAsync(CancellationToken cancellationToken) =>
        $"SUB-{(await context.Database
            .SqlQueryRaw<long>($"SELECT NEXT VALUE FOR [{SubscriptionDbContext.SchemaName}].[{SubscriptionDbContext.SubscriptionNumberSequence}] AS [Value]")
            .ToListAsync(cancellationToken)).Single():D6}";
}
