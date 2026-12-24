using Matrimony.Search.Domain.Entities;
using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Repositories;

namespace Matrimony.Search.Tests.Fakes;

public sealed class FakeSearchFieldSettingRepository : ISearchFieldSettingRepository
{
    public void Add(SearchFieldSetting setting) => throw new NotSupportedException();

    public void Remove(SearchFieldSetting setting) => throw new NotSupportedException();

    public void AddRevision(SearchConfigurationRevision revision) => throw new NotSupportedException();

    public Task<IReadOnlyList<SearchFieldSetting>> ListAsync(SearchConfigurationScope scope, Guid? scopeId, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<SearchFieldSetting>>([]);

    public Task<int> FindLatestRevisionAsync(SearchConfigurationScope scope, Guid? scopeId, CancellationToken cancellationToken) => Task.FromResult(0);

    public Task<IReadOnlyList<SearchConfigurationRevision>> ListRevisionsAsync(SearchConfigurationScope scope, Guid? scopeId, CancellationToken cancellationToken) => throw new NotSupportedException();
}
