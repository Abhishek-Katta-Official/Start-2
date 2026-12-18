using Matrimony.Notification.Domain.Repositories;

namespace Matrimony.Notification.Tests.Fakes;

public sealed class FakeNumberSequence : INotificationNumberSequence
{
    private int _next;

    public Task<string> NextAsync(CancellationToken cancellationToken) => Task.FromResult($"NTF-{++_next:D6}");
}
