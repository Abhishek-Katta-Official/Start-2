using System.ComponentModel;
using Matrimony.Matchmaker.BusinessLogicServices.Interfaces;
using Matrimony.Matchmaker.DTOs.Responses;
using ModelContextProtocol.Server;

namespace Matrimony.Matchmaker.Mcp.Tools;

[McpServerToolType]
public sealed class MatchmakerTools(IMatchmakerStaffService service)
{
    [McpServerTool(Name = "matchmaker_list", ReadOnly = true)]
    [Description("Lists every matchmaker staff record in the Matchmaker brick.")]
    public Task<IReadOnlyList<MatchmakerStaffResponse>> ListAsync(CancellationToken cancellationToken) =>
        service.ListAsync(cancellationToken);

    [McpServerTool(Name = "matchmaker_find", ReadOnly = true)]
    [Description("Finds one matchmaker staff record by its id.")]
    public Task<MatchmakerStaffResponse?> FindAsync(
        [Description("The matchmaker staff id.")] Guid id,
        CancellationToken cancellationToken) =>
        service.FindAsync(id, cancellationToken);

    [McpServerTool(Name = "matchmaker_create", Destructive = false)]
    [Description("Creates a new matchmaker staff record in the Pending status.")]
    public Task<MatchmakerStaffResponse> CreateAsync(CancellationToken cancellationToken) =>
        service.CreateAsync(cancellationToken);

    [McpServerTool(Name = "matchmaker_calculate_statistics", ReadOnly = true)]
    [Description("Calculates total, active and archived matchmaker staff counts.")]
    public Task<MatchmakerStaffStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        service.CalculateStatisticsAsync(cancellationToken);
}
