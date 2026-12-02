using Matrimony.Member.DTOs.Requests;
using Matrimony.Member.DTOs.Responses;

namespace Matrimony.Member.BusinessLogicServices.Interfaces;

public interface IMemberTenantService
{
    Task<IReadOnlyList<MemberTenantResponse>> ListTenantsAsync(Guid actorUserId, Guid memberId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberTenantResponse>> AssociateAsync(Guid actorUserId, Guid memberId, AssociateTenantRequest request, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberTenantResponse>> TransferTenantAsync(Guid actorUserId, Guid memberId, Guid tenantMembershipId, TransferTenantRequest request, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberBranchHistoryResponse>> ListBranchHistoryAsync(Guid actorUserId, Guid memberId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberBranchHistoryResponse>> AssignBranchAsync(Guid actorUserId, Guid memberId, AssignBranchRequest request, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberBranchHistoryResponse>> TransferBranchAsync(Guid actorUserId, Guid memberId, TransferBranchRequest request, CancellationToken cancellationToken);
}
