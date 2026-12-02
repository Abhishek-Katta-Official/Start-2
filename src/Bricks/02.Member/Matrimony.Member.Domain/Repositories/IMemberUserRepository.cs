using Matrimony.Member.Domain.Entities;

namespace Matrimony.Member.Domain.Repositories;

public interface IMemberUserRepository
{
    MemberUser Add(MemberUser entity);

    Task<MemberUser?> FindAsync(Guid memberId, Guid linkId, CancellationToken cancellationToken);

    Task<MemberUser?> FindPendingByInvitationAsync(string invitationCodeHash, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberUser>> ListByMemberAsync(Guid memberId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberUser>> ListActiveByUserAsync(Guid identityUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberUser>> ListPrimaryByMembersAsync(IReadOnlyCollection<Guid> memberIds, CancellationToken cancellationToken);
}
