using Matrimony.Integrations.SignalR.Hubs;
using Microsoft.AspNetCore.Http;

namespace Matrimony.Integrations.SignalR.Authentication;

public static class RealtimeHubTokenReader
{
    public static string? ReadToken(HttpRequest request) =>
        request.Path.StartsWithSegments(RealtimeHubRoute.Path) && request.Query[RealtimeHubRoute.AccessTokenParameter].ToString() is { Length: > 0 } token
            ? token
            : null;
}
