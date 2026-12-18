using Microsoft.Extensions.Configuration;

namespace Matrimony.Integrations.Options;

public static class IntegrationOptionsReader
{
    public static IntegrationOptions Read(IConfiguration configuration) =>
        configuration.GetSection(IntegrationOptions.SectionName).Get<IntegrationOptions>() ?? new IntegrationOptions();
}
