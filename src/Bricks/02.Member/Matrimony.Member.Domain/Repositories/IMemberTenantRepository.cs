using Matrimony.Member.Domain.Entities;

namespace Matrimony.Member.Domain.Repositories;

public interface IMemberTenantRepository
{
    MemberTenant Add(MemberTenant entity);

    MemberBranchHistory Add(MemberBranchHistory entity);

    Task<IReadOnlyList<MemberTenant>> ListByMemberAsync(Guid memberId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberTenant>> ListByMemberInAnyTenantAsync(Guid memberId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberTenant>> ListActiveByMembersAsync(IReadOnlyCollection<Guid> memberIds, CancellationToken cancellationToken);

    Task<bool> IsExternalReferenceTakenAsync(Guid tenantId, string externalReference, Guid? exceptMemberId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberBranchHistory>> ListBranchHistoryAsync(Guid memberId, CancellationToken cancellationToken);
}
