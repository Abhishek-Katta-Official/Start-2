using Matrimony.Integrations.SignalR.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace Matrimony.Integrations.Tests.Realtime;

public sealed class RecordingHubContext : IHubContext<RealtimeHub>
{
    public RecordingHubClients Recorder { get; } = new();

    public IHubClients Clients => Recorder;

    public IGroupManager Groups { get; } = new RecordingGroupManager();
}
