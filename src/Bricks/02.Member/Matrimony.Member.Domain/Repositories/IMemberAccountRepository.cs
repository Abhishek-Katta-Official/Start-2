using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Queries;

namespace Matrimony.Member.Domain.Repositories;

public interface IMemberAccountRepository
{
    MemberAccount Add(MemberAccount entity);

    Task<MemberAccount?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<MemberAccount?> FindByUserAsync(Guid userId, CancellationToken cancellationToken);

    Task<MemberAccount?> FindByNumberAsync(string memberNumber, CancellationToken cancellationToken);

    Task<MemberAccount?> FindByPublicIdAsync(Guid publicId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberAccount>> ListAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberAccount>> ListByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberAccount>> ListByUsersAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberAccount>> ListByMatchmakerAsync(Guid matchmakerId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberAccount>> ListWithMatchmakerAsync(CancellationToken cancellationToken);

    Task<IReadOnlyDictionary<Guid, int>> CountOpenByBranchAsync(IReadOnlyCollection<Guid> branchIds, CancellationToken cancellationToken);

    Task<MemberSearchResult> SearchAsync(MemberSearchCriteria criteria, CancellationToken cancellationToken);
}
