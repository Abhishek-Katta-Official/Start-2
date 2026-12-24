using Matrimony.Matchmaker.Domain.Entities;

namespace Matrimony.Matchmaker.Domain.Repositories;

public interface IMatchmakerActivityRepository
{
    void Add(MatchmakerActivity activity);

    Task<bool> IsRecordedAsync(Guid sourceEventId, Guid memberUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MatchmakerActivity>> ListAboutRecordAsync(Guid matchmakerId, int take, CancellationToken cancellationToken);

    Task<IReadOnlyList<MatchmakerActivity>> ListLatestAsync(Guid memberUserId, Guid? tenantId, int take, CancellationToken cancellationToken);
}
