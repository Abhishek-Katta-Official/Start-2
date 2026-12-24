using Matrimony.Profile.Domain.Repositories;
using Matrimony.SharedKernel.Profiles;

namespace Matrimony.Profile.BusinessLogicServices.Services;

public sealed class ProfileReferenceReader(IMemberProfileRepository repository) : IProfileReferenceReader
{
    public async Task<Guid?> FindProfileIdAsync(Guid ownerUserId, CancellationToken cancellationToken) =>
        (await repository.FindByOwnerAsync(ownerUserId, cancellationToken))?.Id;

    public async Task<IReadOnlyDictionary<Guid, Guid>> ListProfileIdsAsync(IReadOnlyCollection<Guid> ownerUserIds, CancellationToken cancellationToken) =>
        (await repository.ListByOwnersAsync(ownerUserIds, cancellationToken)).ToDictionary(profile => profile.OwnerUserId, profile => profile.Id);
}
