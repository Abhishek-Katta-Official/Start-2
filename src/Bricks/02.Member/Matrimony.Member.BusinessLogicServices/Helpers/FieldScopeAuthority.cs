using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Rules;

namespace Matrimony.Member.BusinessLogicServices.Helpers;

public sealed class FieldScopeAuthority(MemberScopeResolver scopes, TenantScopeGuard tenantScope)
{
    public async Task EnsureAsync(Guid actorUserId, ConfigurationScope scope, Guid? scopeId, CancellationToken cancellationToken)
    {
        var isPlatformWide = (await scopes.ReadAsync(actorUserId, cancellationToken)).IsPlatformWide;
        if (scope == ConfigurationScope.Platform && !isPlatformWide) throw MemberErrors.Forbidden();
        if (scope != ConfigurationScope.Platform) await EnsureScopedAsync(actorUserId, scope, scopeId ?? throw MemberErrors.TenantUnavailable(), cancellationToken);
    }

    private Task EnsureScopedAsync(Guid actorUserId, ConfigurationScope scope, Guid scopeId, CancellationToken cancellationToken) =>
        scope == ConfigurationScope.Tenant
            ? tenantScope.EnsureTenantAsync(actorUserId, scopeId, cancellationToken)
            : tenantScope.EnsureBranchAsync(actorUserId, scopeId, cancellationToken);
}
