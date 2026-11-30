using Microsoft.Extensions.DependencyInjection;
using Matrimony.Mcp.Preferences.Tools;

namespace Matrimony.Mcp.Preferences;

public static class PreferencesMcpExtensions
{
    /// <summary>Registers every MCP tool exposed by the Preferences brick.</summary>
    public static IMcpServerBuilder AddPreferencesTools(this IMcpServerBuilder builder) =>
        builder.WithTools<PreferencesTools>();
}
