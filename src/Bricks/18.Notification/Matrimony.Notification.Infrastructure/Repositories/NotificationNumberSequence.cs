using Matrimony.Notification.Domain.Repositories;
using Matrimony.Notification.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Notification.Infrastructure.Repositories;

public sealed class NotificationNumberSequence(NotificationDbContext context) : INotificationNumberSequence
{
    public async Task<string> NextAsync(CancellationToken cancellationToken) =>
        $"NTF-{(await context.Database
            .SqlQueryRaw<long>($"SELECT NEXT VALUE FOR [{NotificationDbContext.SchemaName}].[{NotificationDbContext.NotificationNumberSequence}] AS [Value]")
            .ToListAsync(cancellationToken)).Single():D6}";
}
