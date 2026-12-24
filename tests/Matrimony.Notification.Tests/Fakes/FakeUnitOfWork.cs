using Matrimony.Notification.Domain.Repositories;
using Matrimony.Notification.Domain.Rules;
using Matrimony.SharedKernel;

namespace Matrimony.Notification.Tests.Fakes;

public sealed class FakeUnitOfWork : INotificationUnitOfWork
{
    public int SaveCount { get; private set; }

    public bool FailsAsDuplicate { get; set; }

    public bool HasQueuedDeliveries { get; set; }

    public Queue<Action> ConflictsBeforeSuccess { get; } = new();

    public Task<NotificationSaveResult> SaveChangesAsync(CancellationToken cancellationToken)
    {
        if (FailsAsDuplicate) throw new BusinessRuleException(NotificationOutcomeCodes.Duplicate, "duplicate");
        if (ConflictsBeforeSuccess.TryDequeue(out var conflict)) ThrowConflict(conflict);
        SaveCount++;
        return Task.FromResult(new NotificationSaveResult(true, HasQueuedDeliveries));
    }

    private static void ThrowConflict(Action conflict)
    {
        conflict();
        throw new BusinessRuleException(NotificationOutcomeCodes.ConcurrentChange, "conflict");
    }
}
