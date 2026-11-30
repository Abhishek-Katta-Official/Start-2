using System.ComponentModel;
using Matrimony.Search.BusinessLogicServices.Interfaces;
using Matrimony.Search.DTOs.Responses;
using ModelContextProtocol.Server;

namespace Matrimony.Search.Mcp.Tools;

[McpServerToolType]
public sealed class SearchTools(ISavedSearchService service)
{
    [McpServerTool(Name = "search_list", ReadOnly = true)]
    [Description("Lists every saved search record in the Search brick.")]
    public Task<IReadOnlyList<SavedSearchResponse>> ListAsync(CancellationToken cancellationToken) =>
        service.ListAsync(cancellationToken);

    [McpServerTool(Name = "search_find", ReadOnly = true)]
    [Description("Finds one saved search record by its id.")]
    public Task<SavedSearchResponse?> FindAsync(
        [Description("The saved search id.")] Guid id,
        CancellationToken cancellationToken) =>
        service.FindAsync(id, cancellationToken);

    [McpServerTool(Name = "search_create", Destructive = false)]
    [Description("Creates a new saved search record in the Pending status.")]
    public Task<SavedSearchResponse> CreateAsync(CancellationToken cancellationToken) =>
        service.CreateAsync(cancellationToken);

    [McpServerTool(Name = "search_calculate_statistics", ReadOnly = true)]
    [Description("Calculates total, active and archived saved search counts.")]
    public Task<SavedSearchStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        service.CalculateStatisticsAsync(cancellationToken);
}
