using Matrimony.Integrations.SignalR.Security;
using Microsoft.AspNetCore.Http;

namespace Matrimony.Integrations.Tests.Realtime;

public sealed class RealtimeOriginMiddlewareTests
{
    [Fact]
    public async Task Refuses_a_foreign_origin_with_403_before_the_hub_runs()
    {
        var hubCalls = new List<HttpContext>();
        var middleware = new RealtimeOriginMiddleware(context => Task.Run(() => hubCalls.Add(context)), ["http://localhost:8081"]);
        var context = CreateHubContext("https://evil.example");

        await middleware.InvokeAsync(context);

        Assert.True(context.Response.StatusCode == StatusCodes.Status403Forbidden && hubCalls.Count == 0);
    }

    [Fact]
    public async Task Passes_a_portal_origin_to_the_hub()
    {
        var hubCalls = new List<HttpContext>();
        var middleware = new RealtimeOriginMiddleware(context => Task.Run(() => hubCalls.Add(context)), ["http://localhost:8081"]);

        await middleware.InvokeAsync(CreateHubContext("http://localhost:8081"));

        Assert.Single(hubCalls);
    }

    private static DefaultHttpContext CreateHubContext(string origin)
    {
        var context = new DefaultHttpContext();
        context.Request.Path = "/hubs/realtime";
        context.Request.Headers.Origin = origin;
        return context;
    }
}
