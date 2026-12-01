using Matrimony.Preferences.Domain.Entities;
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

    public Task SaveChangesAsync(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);
}
