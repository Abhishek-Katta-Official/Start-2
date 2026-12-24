using Matrimony.Matchmaker.Domain.Entities;

namespace Matrimony.Matchmaker.Domain.Repositories;

public interface IMatchmakerDelegationRepository
{
    MatchmakerDelegation Add(MatchmakerDelegation delegation);

    Task<MatchmakerDelegation?> FindActiveAsync(Guid memberUserId, CancellationToken cancellationToken);

    Task<MatchmakerDelegation?> ReadLatestAsync(Guid memberUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MatchmakerDelegation>> ListEffectiveAsync(IReadOnlyCollection<Guid> memberUserIds, DateTimeOffset now, CancellationToken cancellationToken);

    Task<IReadOnlyList<MatchmakerDelegation>> ListDueAsync(DateTimeOffset now, int take, CancellationToken cancellationToken);
}
