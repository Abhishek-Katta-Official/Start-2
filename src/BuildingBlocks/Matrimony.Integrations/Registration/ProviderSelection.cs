namespace Matrimony.Integrations.Registration;

public static class ProviderSelection
{
    public static void Require(string socket, string configured, string supported)
    {
        if (!string.Equals(configured, supported, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                $"Integrations:{socket} is '{configured}', but only '{supported}' is installed. Add an adapter project for '{configured}' and register it.");
        }
    }
}
