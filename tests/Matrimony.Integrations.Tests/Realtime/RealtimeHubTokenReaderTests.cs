using Matrimony.Integrations.SignalR.Authentication;
using Microsoft.AspNetCore.Http;

namespace Matrimony.Integrations.Tests.Realtime;

public sealed class RealtimeHubTokenReaderTests
{
    [Theory]
    [InlineData("/hubs/realtime", "?access_token=abc", "abc")]
    [InlineData("/hubs/realtime", "", null)]
    [InlineData("/api/notifications", "?access_token=abc", null)]
    [InlineData("/hubs/realtime-other", "?access_token=abc", null)]
    public void Reads_the_query_token_only_on_the_realtime_hub(string path, string query, string? expected)
    {
        var context = new DefaultHttpContext();
        context.Request.Path = path;
        context.Request.QueryString = new QueryString(query);

        Assert.Equal(expected, RealtimeHubTokenReader.ReadToken(context.Request));
    }
}
