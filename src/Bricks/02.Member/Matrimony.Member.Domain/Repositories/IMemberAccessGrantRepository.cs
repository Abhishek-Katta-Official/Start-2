using Matrimony.Member.Domain.Entities;

namespace Matrimony.Member.Domain.Repositories;

public interface IMemberAccessGrantRepository
{
    MemberAccessGrant Add(MemberAccessGrant entity);

    Task<MemberAccessGrant?> FindAsync(Guid memberId, Guid grantId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberAccessGrant>> ListByMemberAsync(Guid memberId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberAccessGrant>> ListByUserAsync(Guid identityUserId, CancellationToken cancellationToken);
}
