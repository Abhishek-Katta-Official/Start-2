using System.ComponentModel;
using Matrimony.Branch.BusinessLogicServices.Interfaces;
using Matrimony.Branch.DTOs.Responses;
using ModelContextProtocol.Server;

namespace Matrimony.Branch.Mcp.Tools;

[McpServerToolType]
public sealed class BranchTools(IBureauBranchService service)
{
    [McpServerTool(Name = "branch_list", ReadOnly = true)]
    [Description("Lists every bureau branch record in the Branch brick.")]
    public Task<IReadOnlyList<BureauBranchResponse>> ListAsync(CancellationToken cancellationToken) =>
        service.ListAsync(cancellationToken);

    [McpServerTool(Name = "branch_find", ReadOnly = true)]
    [Description("Finds one bureau branch record by its id.")]
    public Task<BureauBranchResponse?> FindAsync(
        [Description("The bureau branch id.")] Guid id,
        CancellationToken cancellationToken) =>
        service.FindAsync(id, cancellationToken);

    [McpServerTool(Name = "branch_create", Destructive = false)]
    [Description("Creates a new bureau branch record in the Pending status.")]
    public Task<BureauBranchResponse> CreateAsync(CancellationToken cancellationToken) =>
        service.CreateAsync(cancellationToken);

    [McpServerTool(Name = "branch_calculate_statistics", ReadOnly = true)]
    [Description("Calculates total, active and archived bureau branch counts.")]
    public Task<BureauBranchStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        service.CalculateStatisticsAsync(cancellationToken);
}
