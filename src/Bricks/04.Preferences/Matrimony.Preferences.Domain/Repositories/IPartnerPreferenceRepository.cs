using Matrimony.Preferences.Domain.Entities;

namespace Matrimony.Preferences.Domain.Repositories;

public interface IPartnerPreferenceRepository
{
    Task AddAsync(PartnerPreference entity, CancellationToken cancellationToken);

    Task<PartnerPreference?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<PartnerPreference>> ListAsync(CancellationToken cancellationToken);
}
