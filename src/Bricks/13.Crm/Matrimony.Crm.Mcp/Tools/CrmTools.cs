using System.ComponentModel;
using Matrimony.Crm.BusinessLogicServices.Interfaces;
using Matrimony.Crm.DTOs.Responses;
using ModelContextProtocol.Server;

namespace Matrimony.Crm.Mcp.Tools;

[McpServerToolType]
public sealed class CrmTools(ICrmLeadService service)
{
    [McpServerTool(Name = "crm_list", ReadOnly = true)]
    [Description("Lists every crm lead record in the Crm brick.")]
    public Task<IReadOnlyList<CrmLeadResponse>> ListAsync(CancellationToken cancellationToken) =>
        service.ListAsync(cancellationToken);

    [McpServerTool(Name = "crm_find", ReadOnly = true)]
    [Description("Finds one crm lead record by its id.")]
    public Task<CrmLeadResponse?> FindAsync(
        [Description("The crm lead id.")] Guid id,
        CancellationToken cancellationToken) =>
        service.FindAsync(id, cancellationToken);

    [McpServerTool(Name = "crm_create", Destructive = false)]
    [Description("Creates a new crm lead record in the Pending status.")]
    public Task<CrmLeadResponse> CreateAsync(CancellationToken cancellationToken) =>
        service.CreateAsync(cancellationToken);

    [McpServerTool(Name = "crm_calculate_statistics", ReadOnly = true)]
    [Description("Calculates total, active and archived crm lead counts.")]
    public Task<CrmLeadStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        service.CalculateStatisticsAsync(cancellationToken);
}
