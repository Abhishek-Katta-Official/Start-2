using System.Security.Claims;
using Matrimony.SharedKernel;

namespace Matrimony.Integrations.SignalR.Hubs;

public static class RealtimeGroups
{
    public const string UserPrefix = "user:";

    public static string ForUser(Guid userId) => $"{UserPrefix}{userId:D}";

    public static string? ForPrincipal(ClaimsPrincipal? principal) =>
        Guid.TryParse(principal?.FindFirst(ClaimsPrincipalReader.UserIdClaim)?.Value, out var userId) && userId != Guid.Empty
            ? ForUser(userId)
            : null;
}
