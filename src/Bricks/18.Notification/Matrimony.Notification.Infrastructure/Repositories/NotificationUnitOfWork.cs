using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Domain.Repositories;
using Matrimony.Notification.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Notification.Infrastructure.Repositories;

public sealed class NotificationUnitOfWork(NotificationDbContext context) : INotificationUnitOfWork
{
    public async Task<NotificationSaveResult> SaveChangesAsync(CancellationToken cancellationToken)
    {
        var result = new NotificationSaveResult(HasAdded<NotificationOutboxMessage>(_ => true), HasAdded<NotificationDelivery>(delivery => delivery.Status == NotificationDeliveryStatus.Queued));
        await SaveOrForgetAsync(cancellationToken);
        return result;
    }

    private bool HasAdded<TEntity>(Func<TEntity, bool> predicate)
        where TEntity : class =>
        context.ChangeTracker.Entries<TEntity>().Any(entry => entry.State == EntityState.Added && predicate(entry.Entity));

    private async Task SaveOrForgetAsync(CancellationToken cancellationToken)
    {
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (Exception exception)
        {
            context.ChangeTracker.Clear();
            SaveFailureTranslator.ThrowWhenDuplicateKey(exception);
            throw;
        }
    }
}
