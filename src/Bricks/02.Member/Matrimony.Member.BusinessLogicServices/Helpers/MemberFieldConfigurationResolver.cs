using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Domain.Rules;
using Matrimony.Member.Domain.Values;

namespace Matrimony.Member.BusinessLogicServices.Helpers;

public sealed class MemberFieldConfigurationResolver(IMemberFieldSettingRepository settings)
{
    public async Task<IReadOnlyList<MemberFieldDefinition>> ResolveAsync(Guid? tenantId, Guid? branchId, CancellationToken cancellationToken)
    {
        var platform = await settings.ListAsync(ConfigurationScope.Platform, null, cancellationToken);
        var tenant = tenantId is { } tenantScope ? await settings.ListAsync(ConfigurationScope.Tenant, tenantScope, cancellationToken) : [];
        var branch = branchId is { } branchScope ? await settings.ListAsync(ConfigurationScope.Branch, branchScope, cancellationToken) : [];
        return FieldConfigurationRules.Resolve(new List<IReadOnlyList<MemberFieldSetting>> { platform, tenant, branch });
    }
}
