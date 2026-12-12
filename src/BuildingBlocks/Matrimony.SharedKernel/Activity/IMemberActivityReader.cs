namespace Matrimony.SharedKernel.Activity;

public interface IMemberActivityReader
{
    Task<IReadOnlyDictionary<Guid, DateTimeOffset>> ListLastActiveAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken);

    Task<IReadOnlyList<Guid>> ListActiveSinceAsync(DateTimeOffset since, CancellationToken cancellationToken);
}
