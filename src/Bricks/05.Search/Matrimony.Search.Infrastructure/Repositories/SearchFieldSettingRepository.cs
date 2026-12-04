using Matrimony.Search.Domain.Entities;
using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Repositories;
using Matrimony.Search.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Search.Infrastructure.Repositories;

public sealed class SearchFieldSettingRepository(SearchDbContext context) : ISearchFieldSettingRepository
{
    public void Add(SearchFieldSetting setting) => context.SearchFieldSettings.Add(setting);

    public void Remove(SearchFieldSetting setting) => context.SearchFieldSettings.Remove(setting);

    public async Task<IReadOnlyList<SearchFieldSetting>> ListAsync(SearchConfigurationScope scope, Guid? scopeId, CancellationToken cancellationToken) =>
        await context.SearchFieldSettings.Where(setting => setting.Scope == scope && setting.ScopeId == scopeId).ToListAsync(cancellationToken);

    public void AddRevision(SearchConfigurationRevision revision) => context.SearchConfigurationRevisions.Add(revision);

    public async Task<int> FindLatestRevisionAsync(SearchConfigurationScope scope, Guid? scopeId, CancellationToken cancellationToken) =>
        await context.SearchConfigurationRevisions.Where(revision => revision.Scope == scope && revision.ScopeId == scopeId).MaxAsync(revision => (int?)revision.RevisionNumber, cancellationToken) ?? 0;

    public async Task<IReadOnlyList<SearchConfigurationRevision>> ListRevisionsAsync(SearchConfigurationScope scope, Guid? scopeId, CancellationToken cancellationToken) =>
        await context.SearchConfigurationRevisions.AsNoTracking().Where(revision => revision.Scope == scope && revision.ScopeId == scopeId).OrderByDescending(revision => revision.RevisionNumber).Take(50).ToListAsync(cancellationToken);
}
