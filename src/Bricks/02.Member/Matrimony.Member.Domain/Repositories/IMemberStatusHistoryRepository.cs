using Matrimony.Member.Domain.Entities;

namespace Matrimony.Member.Domain.Repositories;

public interface IMemberStatusHistoryRepository
{
    MemberStatusHistory Add(MemberStatusHistory entity);

    Task<IReadOnlyList<MemberStatusHistory>> ListByMemberAsync(Guid memberId, CancellationToken cancellationToken);
}
