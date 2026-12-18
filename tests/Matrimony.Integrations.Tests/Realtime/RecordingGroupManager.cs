using Microsoft.AspNetCore.SignalR;

namespace Matrimony.Integrations.Tests.Realtime;

public sealed class RecordingGroupManager : IGroupManager
{
    public List<string> AddedGroups { get; } = [];

    public Task AddToGroupAsync(string connectionId, string groupName, CancellationToken cancellationToken = default)
    {
        AddedGroups.Add(groupName);
        return Task.CompletedTask;
    }

    public Task RemoveFromGroupAsync(string connectionId, string groupName, CancellationToken cancellationToken = default) => Task.CompletedTask;
}
