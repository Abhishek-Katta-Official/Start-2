namespace Matrimony.SharedKernel.Matching;

public interface IMatchProfileSource
{
    Task<MatchProfileSnapshot?> FindPublishedAsync(Guid userId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MatchProfileSnapshot>> ListPublishedAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<MatchProfileSnapshot>> ListPublishedAmongAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken);
}
