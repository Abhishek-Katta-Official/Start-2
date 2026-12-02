using Matrimony.Member.Domain.Repositories;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Member.BusinessLogicServices.Services;

public sealed class MemberPlacementReader(IMemberAccountRepository accounts, IMemberTenantRepository tenants) : IMemberPlacementReader
{
    public async Task<MemberPlacement> ReadAsync(Guid memberUserId, CancellationToken cancellationToken)
    {
        var member = await accounts.FindByUserAsync(memberUserId, cancellationToken);
        if (member is null) return MemberPlacement.None;
        var primaryTenant = (await tenants.ListByMemberAsync(member.Id, cancellationToken)).FirstOrDefault(tenant => tenant.IsPrimary && tenant.IsActive);
        return new MemberPlacement(primaryTenant?.TenantId, member.BranchId);
    }
}
