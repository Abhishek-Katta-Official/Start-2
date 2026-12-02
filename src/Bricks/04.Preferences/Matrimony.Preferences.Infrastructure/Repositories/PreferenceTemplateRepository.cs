using Matrimony.Preferences.Domain.Entities;
using Matrimony.Preferences.Domain.Repositories;
using Matrimony.Preferences.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Preferences.Infrastructure.Repositories;

public sealed class PreferenceTemplateRepository(PreferencesDbContext context) : IPreferenceTemplateRepository
{
    public PreferenceTemplate Add(PreferenceTemplate template) => context.PreferenceTemplates.Add(template).Entity;

    public Task<PreferenceTemplate?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.PreferenceTemplates.FirstOrDefaultAsync(template => template.Id == id, cancellationToken);

    public async Task<IReadOnlyList<PreferenceTemplate>> ListAsync(CancellationToken cancellationToken) =>
        await context.PreferenceTemplates.AsNoTracking().OrderBy(template => template.Name).ToListAsync(cancellationToken);
}
