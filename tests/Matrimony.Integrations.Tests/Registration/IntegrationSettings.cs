using Microsoft.Extensions.Configuration;

namespace Matrimony.Integrations.Tests.Registration;

public static class IntegrationSettings
{
    public static IConfiguration With(params (string Key, string Value)[] settings) =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(settings.Select(setting => new KeyValuePair<string, string?>($"Integrations:{setting.Key}", setting.Value)))
            .Build();
}
