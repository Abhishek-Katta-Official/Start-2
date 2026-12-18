using Matrimony.Integrations.SignalR.Hubs;

namespace Matrimony.Integrations.Tests.Realtime;

public sealed class RealtimeHubTests
{
    [Fact]
    public async Task Adds_the_connection_only_to_the_callers_user_group()
    {
        var userId = Guid.NewGuid();
        var groups = new RecordingGroupManager();
        using var hub = new RealtimeHub { Context = new FakeHubCallerContext(RealtimePrincipals.WithSubject(userId.ToString())), Groups = groups };

        await hub.OnConnectedAsync();

        Assert.Equal([$"user:{userId:D}"], groups.AddedGroups);
    }

    [Fact]
    public async Task Aborts_a_connection_without_a_subject()
    {
        var context = new FakeHubCallerContext(RealtimePrincipals.Anonymous());
        var groups = new RecordingGroupManager();
        using var hub = new RealtimeHub { Context = context, Groups = groups };

        await hub.OnConnectedAsync();

        Assert.True(context.IsAborted && groups.AddedGroups.Count == 0);
    }

    [Fact]
    public void Exposes_no_client_callable_methods() =>
        Assert.DoesNotContain(typeof(RealtimeHub).GetMethods(), method => method.DeclaringType == typeof(RealtimeHub) && method.Name != nameof(RealtimeHub.OnConnectedAsync));
}
