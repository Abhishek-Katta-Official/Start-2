using Matrimony.Matchmaker.Domain.Entities;
using Matrimony.Matchmaker.Domain.Values;

namespace Matrimony.Matchmaker.Domain.Repositories;

public interface IMatchmakerAssignmentRepository
{
    MatchmakerAssignment Add(MatchmakerAssignment assignment);

    void RequireUnchanged(MatchmakerAssignment assignment);

    Task<MatchmakerAssignment?> FindActiveAsync(Guid memberUserId, CancellationToken cancellationToken);

    Task<MatchmakerAssignment?> ReadActiveAsync(Guid memberUserId, CancellationToken cancellationToken);

    Task<MatchmakerAssignment?> ReadServingAsync(Guid memberUserId, Guid matchmakerUserId, DateTimeOffset servedOn, CancellationToken cancellationToken);

    Task<IReadOnlyList<MatchmakerAssignment>> ListByMemberAsync(Guid memberUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MatchmakerAssignment>> ListActiveByMatchmakerUserAsync(Guid matchmakerUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MatchmakerAssignment>> ListActiveInScopeAsync(MatchmakerScopeFilter scope, CancellationToken cancellationToken);

    Task<int> CountActiveAsync(Guid matchmakerId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MatchmakerCaseload>> ListCaseloadsAsync(IReadOnlyCollection<Guid> matchmakerIds, CancellationToken cancellationToken);

    Task<IReadOnlySet<Guid>> ListEverAssignedMembersAsync(CancellationToken cancellationToken);
}
