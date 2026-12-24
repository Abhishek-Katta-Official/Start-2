using Matrimony.SharedKernel.Notifications;

namespace Matrimony.Chat.Tests;

public sealed class FakeNotificationReadMarker : INotificationReadMarker
{
    public List<string> ClearedGroups { get; } = [];

    public Task MarkGroupReadAsync(Guid recipientUserId, string typeCode, string groupKey, CancellationToken cancellationToken)
    {
        ClearedGroups.Add($"{recipientUserId}|{typeCode}|{groupKey}");
        return Task.CompletedTask;
    }
}
