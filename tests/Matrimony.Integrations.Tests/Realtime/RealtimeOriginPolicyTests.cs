using Matrimony.Integrations.SignalR.Security;
using Microsoft.AspNetCore.Http;

namespace Matrimony.Integrations.Tests.Realtime;

public sealed class RealtimeOriginPolicyTests
{
    private static readonly string[] PortalOrigins = ["http://localhost:8081"];

    [Theory]
    [InlineData("/hubs/realtime", null)]
    [InlineData("/hubs/realtime", "http://localhost:8081")]
    [InlineData("/hubs/realtime", "HTTP://LOCALHOST:8081")]
    [InlineData("/hubs/realtime", "http://api.example.com:5001")]
    [InlineData("/api/profiles/me", "https://evil.example")]
    public void Allows_portal_native_and_same_host_origins(string path, string? origin) =>
        Assert.True(RealtimeOriginPolicy.IsAllowed(CreateRequest(path, origin), PortalOrigins));

    [Theory]
    [InlineData("https://evil.example")]
    [InlineData("null")]
    [InlineData("http://localhost:8099")]
    public void Refuses_other_browser_origins_on_the_hub(string origin) =>
        Assert.False(RealtimeOriginPolicy.IsAllowed(CreateRequest("/hubs/realtime", origin), PortalOrigins));

    [Fact]
    public void Leaves_origins_to_the_gateway_when_no_portal_origin_is_configured() =>
        Assert.True(RealtimeOriginPolicy.IsAllowed(CreateRequest("/hubs/realtime", "https://portal.example.com"), []));

    private static HttpRequest CreateRequest(string path, string? origin)
    {
        var context = new DefaultHttpContext();
        context.Request.Path = path;
        context.Request.Host = new HostString("api.example.com:5001");
        if (origin is not null) context.Request.Headers.Origin = origin;
        return context.Request;
    }
}
