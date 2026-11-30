using System.ComponentModel;
using Matrimony.PrivacySafety.BusinessLogicServices.Interfaces;
using Matrimony.PrivacySafety.DTOs.Responses;
using ModelContextProtocol.Server;

namespace Matrimony.PrivacySafety.Mcp.Tools;

[McpServerToolType]
public sealed class PrivacySafetyTools(IAbuseReportService service)
{
    [McpServerTool(Name = "privacy_safety_list", ReadOnly = true)]
    [Description("Lists every abuse report record in the PrivacySafety brick.")]
    public Task<IReadOnlyList<AbuseReportResponse>> ListAsync(CancellationToken cancellationToken) =>
        service.ListAsync(cancellationToken);

    [McpServerTool(Name = "privacy_safety_find", ReadOnly = true)]
    [Description("Finds one abuse report record by its id.")]
    public Task<AbuseReportResponse?> FindAsync(
        [Description("The abuse report id.")] Guid id,
        CancellationToken cancellationToken) =>
        service.FindAsync(id, cancellationToken);

    [McpServerTool(Name = "privacy_safety_create", Destructive = false)]
    [Description("Creates a new abuse report record in the Pending status.")]
    public Task<AbuseReportResponse> CreateAsync(CancellationToken cancellationToken) =>
        service.CreateAsync(cancellationToken);

    [McpServerTool(Name = "privacy_safety_calculate_statistics", ReadOnly = true)]
    [Description("Calculates total, active and archived abuse report counts.")]
    public Task<AbuseReportStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        service.CalculateStatisticsAsync(cancellationToken);
}
