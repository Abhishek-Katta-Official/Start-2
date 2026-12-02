using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.Profile.Domain.Values;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public sealed class ProfileConfigurationLayerReader(IProfileFieldSettingRepository settings, ProfileFieldConfigurationResolver resolver)
{
    public async Task<ProfileConfigurationLayers> ReadAsync(ConfigurationScope scope, Guid? scopeId, Guid? tenantOfScope, CancellationToken cancellationToken)
    {
        var platform = scope == ConfigurationScope.Platform ? [] : await resolver.ReadLayerAsync(ConfigurationScope.Platform, null, cancellationToken);
        var tenant = scope == ConfigurationScope.Branch && tenantOfScope is { } tenantId ? await resolver.ReadLayerAsync(ConfigurationScope.Tenant, tenantId, cancellationToken) : [];
        var own = await settings.ListAsync(scope, scope == ConfigurationScope.Platform ? null : scopeId, cancellationToken);
        return new ProfileConfigurationLayers([platform, tenant], own);
    }
}
