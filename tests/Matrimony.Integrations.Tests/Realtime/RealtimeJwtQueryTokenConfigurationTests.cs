using Matrimony.Integrations.SignalR.Authentication;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;

namespace Matrimony.Integrations.Tests.Realtime;

public sealed class RealtimeJwtQueryTokenConfigurationTests
{
    [Fact]
    public async Task Gives_the_bearer_handler_the_hub_query_token()
    {
        var options = new JwtBearerOptions();
        new RealtimeJwtQueryTokenConfiguration().PostConfigure(JwtBearerDefaults.AuthenticationScheme, options);
        var context = CreateContext(options, "/hubs/realtime");

        await options.Events.MessageReceived(context);

        Assert.Equal("abc", context.Token);
    }

    [Fact]
    public async Task Leaves_other_paths_to_the_authorization_header()
    {
        var options = new JwtBearerOptions();
        new RealtimeJwtQueryTokenConfiguration().PostConfigure(JwtBearerDefaults.AuthenticationScheme, options);
        var context = CreateContext(options, "/api/profiles/me");

        await options.Events.MessageReceived(context);

        Assert.Null(context.Token);
    }

    private static MessageReceivedContext CreateContext(JwtBearerOptions options, string path)
    {
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Path = path;
        httpContext.Request.QueryString = new QueryString("?access_token=abc");
        return new MessageReceivedContext(httpContext, new AuthenticationScheme(JwtBearerDefaults.AuthenticationScheme, null, typeof(JwtBearerHandler)), options);
    }
}
