using Matrimony.Notification.Domain.Repositories;
using Matrimony.Notification.Domain.Rules;
using Matrimony.SharedKernel;

namespace Matrimony.Notification.Tests.Fakes;

public sealed class FakeUnitOfWork : INotificationUnitOfWork
{
    public int SaveCount { get; private set; }

    public bool FailsAsDuplicate { get; set; }

    public bool HasQueuedDeliveries { get; set; }

    public Task<NotificationSaveResult> SaveChangesAsync(CancellationToken cancellationToken)
    {
        if (FailsAsDuplicate) throw new BusinessRuleException(NotificationOutcomeCodes.Duplicate, "duplicate");
        SaveCount++;
        return Task.FromResult(new NotificationSaveResult(true, HasQueuedDeliveries));
    }
}
