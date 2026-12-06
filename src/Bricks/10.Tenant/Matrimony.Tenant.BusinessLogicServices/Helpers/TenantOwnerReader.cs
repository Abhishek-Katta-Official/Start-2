using Matrimony.Tenant.Domain.Repositories;

namespace Matrimony.Tenant.BusinessLogicServices.Helpers;

public sealed class TenantOwnerReader(ITenantMembershipRepository members, TimeProvider timeProvider)
{
    public async Task<bool> HasOwnerAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var hasOpenInvitation = (await members.ListInvitationsAsync(tenantId, cancellationToken)).Any(invitation => invitation.IsOpen(now));
        return hasOpenInvitation || (await members.ListUsersAsync(tenantId, cancellationToken)).Any(user => user.IsCurrent);
    }
}
