using System.ComponentModel;
using Matrimony.Tenant.BusinessLogicServices.Interfaces;
using Matrimony.Tenant.DTOs.Responses;
using ModelContextProtocol.Server;

namespace Matrimony.Tenant.Mcp.Tools;

[McpServerToolType]
public sealed class TenantTools(IBureauTenantService service)
{
    [McpServerTool(Name = "tenant_list", ReadOnly = true)]
    [Description("Lists every active tenant (bureau) as a public summary.")]
    public Task<IReadOnlyList<BureauTenantResponse>> ListAsync(CancellationToken cancellationToken) =>
        service.ListActiveAsync(cancellationToken);

    [McpServerTool(Name = "tenant_find", ReadOnly = true)]
    [Description("Finds one tenant summary by its id.")]
    public Task<BureauTenantResponse?> FindAsync(
        [Description("The tenant id.")] Guid id,
        CancellationToken cancellationToken) =>
        service.FindAsync(id, cancellationToken);

    [McpServerTool(Name = "tenant_calculate_statistics", ReadOnly = true)]
    [Description("Calculates total, active, provisioning, suspended and closed tenant counts.")]
    public Task<BureauTenantStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        service.CalculateStatisticsAsync(cancellationToken);
}
