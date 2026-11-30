using System.ComponentModel;
using Matrimony.Admin.BusinessLogicServices.Interfaces;
using Matrimony.Admin.DTOs.Responses;
using ModelContextProtocol.Server;

namespace Matrimony.Admin.Mcp.Tools;

[McpServerToolType]
public sealed class AdminTools(IAuditEntryService service)
{
    [McpServerTool(Name = "admin_list", ReadOnly = true)]
    [Description("Lists every audit entry record in the Admin brick.")]
    public Task<IReadOnlyList<AuditEntryResponse>> ListAsync(CancellationToken cancellationToken) =>
        service.ListAsync(cancellationToken);

    [McpServerTool(Name = "admin_find", ReadOnly = true)]
    [Description("Finds one audit entry record by its id.")]
    public Task<AuditEntryResponse?> FindAsync(
        [Description("The audit entry id.")] Guid id,
        CancellationToken cancellationToken) =>
        service.FindAsync(id, cancellationToken);

    [McpServerTool(Name = "admin_create", Destructive = false)]
    [Description("Creates a new audit entry record in the Pending status.")]
    public Task<AuditEntryResponse> CreateAsync(CancellationToken cancellationToken) =>
        service.CreateAsync(cancellationToken);

    [McpServerTool(Name = "admin_calculate_statistics", ReadOnly = true)]
    [Description("Calculates total, active and archived audit entry counts.")]
    public Task<AuditEntryStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        service.CalculateStatisticsAsync(cancellationToken);
}
