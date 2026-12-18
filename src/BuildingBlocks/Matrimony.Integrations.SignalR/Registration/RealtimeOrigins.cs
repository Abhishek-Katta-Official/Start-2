using Microsoft.Extensions.Configuration;

namespace Matrimony.Integrations.SignalR.Registration;

public static class RealtimeOrigins
{
    public const string SectionName = "Cors:PortalOrigins";

    public static IReadOnlyList<string> Read(IConfiguration configuration) =>
        configuration.GetSection(SectionName).Get<string[]>() ?? [];
}
