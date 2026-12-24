using Matrimony.Profile.BusinessLogicServices.Mappers;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.SharedKernel.Profiles;

namespace Matrimony.Profile.BusinessLogicServices.Services;

public sealed class ProfileClaimReader(IMemberProfileRepository repository) : IProfileClaimReader
{
    public async Task<ProfileClaims?> FindAsync(Guid ownerUserId, CancellationToken cancellationToken) =>
        (await repository.FindByOwnerAsync(ownerUserId, cancellationToken))?.MapToClaims();

    public async Task<IReadOnlyList<ProfileClaims>> ListAsync(IReadOnlyCollection<Guid> ownerUserIds, CancellationToken cancellationToken) =>
        (await repository.ListByOwnersAsync(ownerUserIds, cancellationToken)).Select(profile => profile.MapToClaims()).ToList();
}
