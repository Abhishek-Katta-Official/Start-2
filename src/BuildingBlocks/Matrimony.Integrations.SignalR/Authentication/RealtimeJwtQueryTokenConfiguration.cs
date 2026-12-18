using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;

namespace Matrimony.Integrations.SignalR.Authentication;

public sealed class RealtimeJwtQueryTokenConfiguration : IPostConfigureOptions<JwtBearerOptions>
{
    public void PostConfigure(string? name, JwtBearerOptions options)
    {
        if (name != JwtBearerDefaults.AuthenticationScheme) return;
        options.Events ??= new JwtBearerEvents();
        options.Events.OnMessageReceived = ReadHubTokenAfter(options.Events.OnMessageReceived);
    }

    private static Func<MessageReceivedContext, Task> ReadHubTokenAfter(Func<MessageReceivedContext, Task> previous) =>
        async context =>
        {
            await previous(context);
            context.Token ??= RealtimeHubTokenReader.ReadToken(context.Request);
        };
}
