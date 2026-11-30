using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Repositories;
using Matrimony.Notification.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Notification.Infrastructure.Repositories;

public sealed class NotificationMessageRepository(NotificationDbContext context) : INotificationMessageRepository
{
    public async Task AddAsync(NotificationMessage entity, CancellationToken cancellationToken)
    {
        context.NotificationMessages.Add(entity);
        await context.SaveChangesAsync(cancellationToken);
    }

    public Task<NotificationMessage?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.NotificationMessages.FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);

    public async Task<IReadOnlyList<NotificationMessage>> ListAsync(CancellationToken cancellationToken) =>
        await context.NotificationMessages
            .AsNoTracking()
            .OrderBy(entity => entity.CreatedOn)
            .ToListAsync(cancellationToken);
}
