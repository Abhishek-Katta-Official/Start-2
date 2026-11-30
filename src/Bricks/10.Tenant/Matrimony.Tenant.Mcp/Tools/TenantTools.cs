using System.ComponentModel;
using Matrimony.Tenant.BusinessLogicServices.Interfaces;
using Matrimony.Tenant.DTOs.Responses;
using ModelContextProtocol.Server;

namespace Matrimony.Tenant.Mcp.Tools;

[McpServerToolType]
public sealed class TenantTools(IBureauTenantService service)
{
    [McpServerTool(Name = "tenant_list", ReadOnly = true)]
    [Description("Lists every bureau tenant record in the Tenant brick.")]
    public Task<IReadOnlyList<BureauTenantResponse>> ListAsync(CancellationToken cancellationToken) =>
        service.ListAsync(cancellationToken);

    [McpServerTool(Name = "tenant_find", ReadOnly = true)]
    [Description("Finds one bureau tenant record by its id.")]
    public Task<BureauTenantResponse?> FindAsync(
        [Description("The bureau tenant id.")] Guid id,
        CancellationToken cancellationToken) =>
        service.FindAsync(id, cancellationToken);

    [McpServerTool(Name = "tenant_create", Destructive = false)]
    [Description("Creates a new bureau tenant record in the Pending status.")]
    public Task<BureauTenantResponse> CreateAsync(CancellationToken cancellationToken) =>
        service.CreateAsync(cancellationToken);

    [McpServerTool(Name = "tenant_calculate_statistics", ReadOnly = true)]
    [Description("Calculates total, active and archived bureau tenant counts.")]
    public Task<BureauTenantStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        service.CalculateStatisticsAsync(cancellationToken);
}
