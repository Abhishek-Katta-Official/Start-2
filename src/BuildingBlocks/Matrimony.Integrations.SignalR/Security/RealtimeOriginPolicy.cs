using Matrimony.Integrations.SignalR.Hubs;
using Microsoft.AspNetCore.Http;

namespace Matrimony.Integrations.SignalR.Security;

public static class RealtimeOriginPolicy
{
    public static bool IsAllowed(HttpRequest request, IReadOnlyCollection<string> allowedOrigins) =>
        !request.Path.StartsWithSegments(RealtimeHubRoute.Path)
        || allowedOrigins.Count == 0
        || request.Headers.Origin.ToString() is not { Length: > 0 } origin
        || allowedOrigins.Contains(origin, StringComparer.OrdinalIgnoreCase)
        || IsSameHost(origin, request.Host);

    private static bool IsSameHost(string origin, HostString host) =>
        Uri.TryCreate(origin, UriKind.Absolute, out var originUri)
        && host.HasValue
        && string.Equals(originUri.Authority, host.Value, StringComparison.OrdinalIgnoreCase);
}
