using Matrimony.Tenant.Domain.Entities;

namespace Matrimony.Tenant.Domain.Repositories;

public interface ITenantMembershipRepository
{
    void Add(TenantInvitation invitation);

    void Add(TenantUser user);

    Task<IReadOnlyList<TenantInvitation>> ListInvitationsAsync(Guid tenantId, CancellationToken cancellationToken);

    Task<TenantInvitation?> FindInvitationByTokenHashAcrossTenantsAsync(string tokenHash, CancellationToken cancellationToken);

    Task<IReadOnlyList<TenantUser>> ListUsersAsync(Guid tenantId, CancellationToken cancellationToken);
}
