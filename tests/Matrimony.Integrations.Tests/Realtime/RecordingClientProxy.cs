using Microsoft.AspNetCore.SignalR;

namespace Matrimony.Integrations.Tests.Realtime;

public sealed class RecordingClientProxy(IReadOnlyList<string> groups, RecordingHubClients owner) : IClientProxy
{
    public Task SendCoreAsync(string method, object?[] args, CancellationToken cancellationToken = default) =>
        owner.ShouldFail
            ? throw new InvalidOperationException("The backplane is unavailable.")
            : owner.Record(new SentRealtimeCall(groups, method, args));
}
