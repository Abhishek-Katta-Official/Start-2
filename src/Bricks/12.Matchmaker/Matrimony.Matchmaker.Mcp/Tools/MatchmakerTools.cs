using System.ComponentModel;
using Matrimony.Matchmaker.BusinessLogicServices.Interfaces;
using Matrimony.Matchmaker.DTOs.Responses;
using ModelContextProtocol.Server;

namespace Matrimony.Matchmaker.Mcp.Tools;

[McpServerToolType]
public sealed class MatchmakerTools(IMatchmakerStaffService service)
{
    [McpServerTool(Name = "matchmaker_list", ReadOnly = true)]
    [Description("Lists the active matchmakers a member can choose, and whether they have room.")]
    public Task<IReadOnlyList<MatchmakerListingResponse>> ListAsync([Description("Optional branch id to filter by.")] Guid? branchId, CancellationToken cancellationToken) =>
        service.ListActiveAsync(branchId, cancellationToken);

    [McpServerTool(Name = "matchmaker_find", ReadOnly = true)]
    [Description("Finds one matchmaker by its id.")]
    public Task<MatchmakerListingResponse?> FindAsync(
        [Description("The record id.")] Guid id,
        CancellationToken cancellationToken) =>
        service.FindAsync(id, cancellationToken);

    [McpServerTool(Name = "matchmaker_calculate_statistics", ReadOnly = true)]
    [Description("Calculates total, active and archived matchmaker counts.")]
    public Task<MatchmakerStaffStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        service.CalculateStatisticsAsync(cancellationToken);
}
