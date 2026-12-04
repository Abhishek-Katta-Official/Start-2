using System.ComponentModel;
using Matrimony.Search.BusinessLogicServices.Interfaces;
using Matrimony.Search.DTOs.Responses;
using ModelContextProtocol.Server;

namespace Matrimony.Search.Mcp.Tools;

[McpServerToolType]
public sealed class SearchTools(ISearchConfigurationService configuration, ISearchIndexService index, ISavedSearchService savedSearches)
{
    [McpServerTool(Name = "search_list_fields", ReadOnly = true)]
    [Description("Lists the search filters in effect for a bureau and branch, with operators, options and whether each is enabled, visible, advanced or sensitive.")]
    public Task<IReadOnlyList<SearchFieldResponse>> ListFieldsAsync(
        [Description("The bureau (tenant) id, or null for platform defaults.")] Guid? tenantId,
        [Description("The branch id, or null.")] Guid? branchId,
        CancellationToken cancellationToken) =>
        configuration.ListEffectiveFieldsAsync(tenantId, branchId, cancellationToken);

    [McpServerTool(Name = "search_read_index_health", ReadOnly = true)]
    [Description("Reports how many candidate documents the search index holds, how many are discoverable and when it was last refreshed.")]
    public Task<SearchIndexHealthResponse> ReadIndexHealthAsync(CancellationToken cancellationToken) =>
        index.ReadHealthAsync(cancellationToken);

    [McpServerTool(Name = "search_rebuild_index", Destructive = false)]
    [Description("Rebuilds the candidate search index from the published profiles and member statuses.")]
    public Task<SearchIndexRebuildResponse> RebuildIndexAsync(CancellationToken cancellationToken) =>
        index.RebuildAsync(cancellationToken);

    [McpServerTool(Name = "search_calculate_statistics", ReadOnly = true)]
    [Description("Calculates total, active, paused, archived and alerting saved search counts.")]
    public Task<SavedSearchStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        savedSearches.CalculateStatisticsAsync(cancellationToken);
}
