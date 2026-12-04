using Matrimony.Search.Domain.Entities;
using Matrimony.Search.Domain.Enums;

namespace Matrimony.Search.Domain.Repositories;

public interface ISearchFieldSettingRepository
{
    void Add(SearchFieldSetting setting);

    void Remove(SearchFieldSetting setting);

    Task<IReadOnlyList<SearchFieldSetting>> ListAsync(SearchConfigurationScope scope, Guid? scopeId, CancellationToken cancellationToken);

    void AddRevision(SearchConfigurationRevision revision);

    Task<int> FindLatestRevisionAsync(SearchConfigurationScope scope, Guid? scopeId, CancellationToken cancellationToken);

    Task<IReadOnlyList<SearchConfigurationRevision>> ListRevisionsAsync(SearchConfigurationScope scope, Guid? scopeId, CancellationToken cancellationToken);
}
