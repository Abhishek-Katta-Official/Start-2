using Matrimony.Preferences.Domain.Entities;

namespace Matrimony.Preferences.Domain.Repositories;

public interface IPartnerPreferenceRepository
{
    PartnerPreference Add(PartnerPreference entity);

    Task<PartnerPreference?> FindByOwnerAsync(Guid ownerUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<PartnerPreference>> ListAsync(CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
