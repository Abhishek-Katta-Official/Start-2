using Matrimony.Member.Domain.Entities;

namespace Matrimony.Member.Domain.Repositories;

public interface IMemberDeletionRequestRepository
{
    MemberDeletionRequest Add(MemberDeletionRequest entity);

    Task<MemberDeletionRequest?> FindAsync(Guid memberId, Guid requestId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberDeletionRequest>> ListByMemberAsync(Guid memberId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberDeletionRequest>> ListOpenAsync(CancellationToken cancellationToken);
}
