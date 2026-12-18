using Microsoft.AspNetCore.Http;

namespace Matrimony.Integrations.SignalR.Security;

public sealed class RealtimeOriginMiddleware(RequestDelegate next, IReadOnlyList<string> allowedOrigins)
{
    public Task InvokeAsync(HttpContext context) =>
        RealtimeOriginPolicy.IsAllowed(context.Request, allowedOrigins) ? next(context) : RefuseAsync(context);

    private static Task RefuseAsync(HttpContext context)
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        return Task.CompletedTask;
    }
}
