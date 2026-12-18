using Microsoft.AspNetCore.SignalR;

namespace Matrimony.Integrations.Tests.Realtime;

public sealed class RecordingHubClients : IHubClients
{
    public List<SentRealtimeCall> Calls { get; } = [];

    public bool ShouldFail { get; set; }

    public IClientProxy All => throw new NotSupportedException();

    public IClientProxy AllExcept(IReadOnlyList<string> excludedConnectionIds) => throw new NotSupportedException();

    public IClientProxy Client(string connectionId) => throw new NotSupportedException();

    public IClientProxy Clients(IReadOnlyList<string> connectionIds) => throw new NotSupportedException();

    public IClientProxy Group(string groupName) => new RecordingClientProxy([groupName], this);

    public IClientProxy GroupExcept(string groupName, IReadOnlyList<string> excludedConnectionIds) => throw new NotSupportedException();

    public IClientProxy Groups(IReadOnlyList<string> groupNames) => new RecordingClientProxy(groupNames, this);

    public IClientProxy User(string userId) => throw new NotSupportedException();

    public IClientProxy Users(IReadOnlyList<string> userIds) => throw new NotSupportedException();

    public Task Record(SentRealtimeCall call)
    {
        Calls.Add(call);
        return Task.CompletedTask;
    }
}
