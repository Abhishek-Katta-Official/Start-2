using Matrimony.Preferences.Domain.Entities;
using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Repositories;
using Matrimony.Preferences.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Preferences.Infrastructure.Repositories;

public sealed class PartnerPreferenceRepository(PreferencesDbContext context) : IPartnerPreferenceRepository
{
    public PartnerPreference Add(PartnerPreference entity) => context.PartnerPreferences.Add(entity).Entity;

    public Task<PartnerPreference?> FindByOwnerAsync(Guid ownerUserId, CancellationToken cancellationToken) =>
        context.PartnerPreferences.FirstOrDefaultAsync(preference => preference.OwnerUserId == ownerUserId, cancellationToken);

    public async Task<IReadOnlyList<PartnerPreference>> ListAsync(CancellationToken cancellationToken) =>
        await context.PartnerPreferences.AsNoTracking().OrderBy(preference => preference.CreatedOn).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<PartnerPreference>> ListInEffectAsync(DateTimeOffset now, CancellationToken cancellationToken) =>
        await context.PartnerPreferences.AsNoTracking()
            .Where(preference => preference.Status == PreferenceSetStatus.Active && (preference.EffectiveFrom == null || preference.EffectiveFrom <= now) && (preference.EffectiveTo == null || preference.EffectiveTo > now))
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<PartnerPreference>> ListDueForExpiryAsync(DateTimeOffset now, CancellationToken cancellationToken) =>
        await context.PartnerPreferences
            .Where(preference => (preference.Status == PreferenceSetStatus.Active || preference.Status == PreferenceSetStatus.Paused) && preference.EffectiveTo != null && preference.EffectiveTo <= now)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<PartnerPreference>> ListLegacyAsync(int take, CancellationToken cancellationToken) =>
        await context.PartnerPreferences.Where(preference => preference.LegacyCriteria != null).Take(take).ToListAsync(cancellationToken);
}
