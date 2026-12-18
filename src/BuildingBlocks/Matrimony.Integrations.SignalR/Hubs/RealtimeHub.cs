using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Matrimony.Integrations.SignalR.Hubs;

[Authorize(Policy = AuthorizationPolicies.SignedIn)]
public sealed class RealtimeHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        if (RealtimeGroups.ForPrincipal(Context.User) is not { } userGroup)
        {
            Context.Abort();
            return;
        }
        await Groups.AddToGroupAsync(Context.ConnectionId, userGroup, Context.ConnectionAborted);
        await base.OnConnectedAsync();
    }
}
