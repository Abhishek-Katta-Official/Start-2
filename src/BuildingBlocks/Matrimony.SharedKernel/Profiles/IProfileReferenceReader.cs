namespace Matrimony.SharedKernel.Profiles;

public interface IProfileReferenceReader
{
    Task<Guid?> FindProfileIdAsync(Guid ownerUserId, CancellationToken cancellationToken);

    Task<IReadOnlyDictionary<Guid, Guid>> ListProfileIdsAsync(IReadOnlyCollection<Guid> ownerUserIds, CancellationToken cancellationToken);
}
