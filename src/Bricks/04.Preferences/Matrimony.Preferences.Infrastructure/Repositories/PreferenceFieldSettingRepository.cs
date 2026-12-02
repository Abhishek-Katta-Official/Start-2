using Matrimony.Preferences.Domain.Entities;
using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Repositories;
using Matrimony.Preferences.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Preferences.Infrastructure.Repositories;

public sealed class PreferenceFieldSettingRepository(PreferencesDbContext context) : IPreferenceFieldSettingRepository
{
    public async Task<IReadOnlyList<PreferenceFieldSetting>> ListAsync(PreferenceConfigurationScope scope, Guid? scopeId, CancellationToken cancellationToken) =>
        await context.PreferenceFieldSettings.Where(setting => setting.Scope == scope && setting.ScopeId == scopeId).ToListAsync(cancellationToken);

    public PreferenceFieldSetting Add(PreferenceFieldSetting setting) => context.PreferenceFieldSettings.Add(setting).Entity;

    public void Remove(PreferenceFieldSetting setting) => context.PreferenceFieldSettings.Remove(setting);

    public PreferenceConfigurationRevision AddRevision(PreferenceConfigurationRevision revision) => context.PreferenceConfigurationRevisions.Add(revision).Entity;

    public async Task<int> FindLatestRevisionAsync(PreferenceConfigurationScope scope, Guid? scopeId, CancellationToken cancellationToken) =>
        await context.PreferenceConfigurationRevisions.Where(revision => revision.Scope == scope && revision.ScopeId == scopeId).MaxAsync(revision => (int?)revision.Revision, cancellationToken) ?? 0;

    public async Task<IReadOnlyList<PreferenceConfigurationRevision>> ListRevisionsAsync(PreferenceConfigurationScope scope, Guid? scopeId, CancellationToken cancellationToken) =>
        await context.PreferenceConfigurationRevisions.AsNoTracking()
            .Where(revision => revision.Scope == scope && revision.ScopeId == scopeId)
            .OrderByDescending(revision => revision.Revision)
            .Take(50)
            .ToListAsync(cancellationToken);
}
