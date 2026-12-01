using Matrimony.Preferences.Domain.Entities;
using Matrimony.Preferences.Domain.Repositories;

namespace Matrimony.Preferences.BusinessLogicServices.Helpers;

public static class PartnerPreferenceRepositoryExtensions
{
    public static async Task<PartnerPreference> FindOrCreateAsync(this IPartnerPreferenceRepository repository, Guid ownerUserId, CancellationToken cancellationToken) =>
        await repository.FindByOwnerAsync(ownerUserId, cancellationToken) ?? repository.Add(PartnerPreference.Create(ownerUserId));
}
