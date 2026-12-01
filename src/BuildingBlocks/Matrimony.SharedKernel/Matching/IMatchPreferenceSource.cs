namespace Matrimony.SharedKernel.Matching;

public interface IMatchPreferenceSource
{
    Task<MatchPreferenceSnapshot?> FindAsync(Guid userId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MatchPreferenceSnapshot>> ListAsync(CancellationToken cancellationToken);
}
