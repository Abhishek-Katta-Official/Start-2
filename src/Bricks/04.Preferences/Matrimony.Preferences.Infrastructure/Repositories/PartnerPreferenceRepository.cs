using Matrimony.Preferences.Domain.Entities;
using Matrimony.Preferences.Domain.Repositories;
using Matrimony.Preferences.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Preferences.Infrastructure.Repositories;

public sealed class PartnerPreferenceRepository(PreferencesDbContext context) : IPartnerPreferenceRepository
{
    public async Task AddAsync(PartnerPreference entity, CancellationToken cancellationToken)
    {
        context.PartnerPreferences.Add(entity);
        await context.SaveChangesAsync(cancellationToken);
    }

    public Task<PartnerPreference?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.PartnerPreferences.FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);

    public async Task<IReadOnlyList<PartnerPreference>> ListAsync(CancellationToken cancellationToken) =>
        await context.PartnerPreferences
            .AsNoTracking()
            .OrderBy(entity => entity.CreatedOn)
            .ToListAsync(cancellationToken);
}
