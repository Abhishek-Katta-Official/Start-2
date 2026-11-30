using System.ComponentModel;
using Matrimony.Branch.BusinessLogicServices.Interfaces;
using Matrimony.Branch.DTOs.Responses;
using ModelContextProtocol.Server;

namespace Matrimony.Branch.Mcp.Tools;

[McpServerToolType]
public sealed class BranchTools(IBureauBranchService service)
{
    [McpServerTool(Name = "branch_list", ReadOnly = true)]
    [Description("Lists every active branch record.")]
    public Task<IReadOnlyList<BureauBranchResponse>> ListAsync(CancellationToken cancellationToken) =>
        service.ListActiveAsync(cancellationToken);

    [McpServerTool(Name = "branch_find", ReadOnly = true)]
    [Description("Finds one branch record by its id.")]
    public Task<BureauBranchResponse?> FindAsync(
        [Description("The record id.")] Guid id,
        CancellationToken cancellationToken) =>
        service.FindAsync(id, cancellationToken);

    [McpServerTool(Name = "branch_calculate_statistics", ReadOnly = true)]
    [Description("Calculates total, active and archived branch counts.")]
    public Task<BureauBranchStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        service.CalculateStatisticsAsync(cancellationToken);
}
