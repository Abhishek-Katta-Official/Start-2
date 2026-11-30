using System.ComponentModel;
using Matrimony.Reporting.BusinessLogicServices.Interfaces;
using Matrimony.Reporting.DTOs.Responses;
using ModelContextProtocol.Server;

namespace Matrimony.Reporting.Mcp.Tools;

[McpServerToolType]
public sealed class ReportingTools(IReportDefinitionService service)
{
    [McpServerTool(Name = "reporting_list", ReadOnly = true)]
    [Description("Lists every report definition record in the Reporting brick.")]
    public Task<IReadOnlyList<ReportDefinitionResponse>> ListAsync(CancellationToken cancellationToken) =>
        service.ListAsync(cancellationToken);

    [McpServerTool(Name = "reporting_find", ReadOnly = true)]
    [Description("Finds one report definition record by its id.")]
    public Task<ReportDefinitionResponse?> FindAsync(
        [Description("The report definition id.")] Guid id,
        CancellationToken cancellationToken) =>
        service.FindAsync(id, cancellationToken);

    [McpServerTool(Name = "reporting_create", Destructive = false)]
    [Description("Creates a new report definition record in the Pending status.")]
    public Task<ReportDefinitionResponse> CreateAsync(CancellationToken cancellationToken) =>
        service.CreateAsync(cancellationToken);

    [McpServerTool(Name = "reporting_calculate_statistics", ReadOnly = true)]
    [Description("Calculates total, active and archived report definition counts.")]
    public Task<ReportDefinitionStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        service.CalculateStatisticsAsync(cancellationToken);
}
