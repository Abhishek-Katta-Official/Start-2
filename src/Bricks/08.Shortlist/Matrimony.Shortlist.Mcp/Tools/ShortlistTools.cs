using System.ComponentModel;
using Matrimony.Shortlist.BusinessLogicServices.Interfaces;
using Matrimony.Shortlist.DTOs.Responses;
using ModelContextProtocol.Server;

namespace Matrimony.Shortlist.Mcp.Tools;

[McpServerToolType]
public sealed class ShortlistTools(IShortlistEntryService service)
{
    [McpServerTool(Name = "shortlist_list", ReadOnly = true)]
    [Description("Lists every shortlist entry record in the Shortlist brick.")]
    public Task<IReadOnlyList<ShortlistEntryResponse>> ListAsync(CancellationToken cancellationToken) =>
        service.ListAsync(cancellationToken);

    [McpServerTool(Name = "shortlist_find", ReadOnly = true)]
    [Description("Finds one shortlist entry record by its id.")]
    public Task<ShortlistEntryResponse?> FindAsync(
        [Description("The shortlist entry id.")] Guid id,
        CancellationToken cancellationToken) =>
        service.FindAsync(id, cancellationToken);

    [McpServerTool(Name = "shortlist_create", Destructive = false)]
    [Description("Creates a new shortlist entry record in the Pending status.")]
    public Task<ShortlistEntryResponse> CreateAsync(CancellationToken cancellationToken) =>
        service.CreateAsync(cancellationToken);

    [McpServerTool(Name = "shortlist_calculate_statistics", ReadOnly = true)]
    [Description("Calculates total, active and archived shortlist entry counts.")]
    public Task<ShortlistEntryStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        service.CalculateStatisticsAsync(cancellationToken);
}
