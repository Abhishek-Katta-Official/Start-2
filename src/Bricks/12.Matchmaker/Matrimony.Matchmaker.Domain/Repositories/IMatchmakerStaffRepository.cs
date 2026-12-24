using Matrimony.Matchmaker.Domain.Entities;
using Matrimony.Matchmaker.Domain.Values;

namespace Matrimony.Matchmaker.Domain.Repositories;

public interface IMatchmakerStaffRepository
{
    MatchmakerStaff Add(MatchmakerStaff matchmaker);

    Task<bool> HasOpenRecordAsync(Guid userId, CancellationToken cancellationToken);

    Task<IReadOnlyDictionary<Guid, int>> CountOpenByBranchAsync(IReadOnlyCollection<Guid> branchIds, CancellationToken cancellationToken);

    Task<MatchmakerStaff?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<MatchmakerStaff>> ListAsync(CancellationToken cancellationToken);

    Task<MatchmakerStaff?> FindInAnyTenantAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<MatchmakerStaff>> ListInAnyTenantAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken);

    Task<IReadOnlyList<MatchmakerStaff>> ListInScopeAsync(MatchmakerScopeFilter scope, CancellationToken cancellationToken);
}
