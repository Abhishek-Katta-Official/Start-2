using Matrimony.Preferences.Domain.Entities;

namespace Matrimony.Preferences.Domain.Repositories;

public interface IPartnerPreferenceRepository
{
    PartnerPreference Add(PartnerPreference entity);

    Task<PartnerPreference?> FindByOwnerAsync(Guid ownerUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<PartnerPreference>> ListAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<PartnerPreference>> ListInEffectAsync(DateTimeOffset now, CancellationToken cancellationToken);

    Task<IReadOnlyList<PartnerPreference>> ListDueForExpiryAsync(DateTimeOffset now, CancellationToken cancellationToken);

    Task<IReadOnlyList<PartnerPreference>> ListLegacyAsync(int take, CancellationToken cancellationToken);
}
