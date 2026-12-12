namespace Matrimony.Integrations.Registration;

public static class ProviderSelection
{
    public static void Require(string socket, string configured, params string[] supported)
    {
        if (!supported.Contains(configured, StringComparer.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                $"Integrations:{socket} is '{configured}', but only '{string.Join("', '", supported)}' is installed. Add an adapter project for '{configured}' and register it.");
        }
    }

    public static bool IsSelected(string configured, string provider) =>
        string.Equals(configured, provider, StringComparison.OrdinalIgnoreCase);
}
