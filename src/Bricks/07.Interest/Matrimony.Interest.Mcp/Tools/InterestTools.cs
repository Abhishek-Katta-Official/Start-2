using System.ComponentModel;
using Matrimony.Interest.BusinessLogicServices.Interfaces;
using Matrimony.Interest.DTOs.Responses;
using ModelContextProtocol.Server;

namespace Matrimony.Interest.Mcp.Tools;

[McpServerToolType]
public sealed class InterestTools(IInterestRequestService service)
{
    [McpServerTool(Name = "interest_list", ReadOnly = true)]
    [Description("Lists every interest request record in the Interest brick.")]
    public Task<IReadOnlyList<InterestRequestResponse>> ListAsync(CancellationToken cancellationToken) =>
        service.ListAsync(cancellationToken);

    [McpServerTool(Name = "interest_find", ReadOnly = true)]
    [Description("Finds one interest request record by its id.")]
    public Task<InterestRequestResponse?> FindAsync(
        [Description("The interest request id.")] Guid id,
        CancellationToken cancellationToken) =>
        service.FindAsync(id, cancellationToken);

    [McpServerTool(Name = "interest_create", Destructive = false)]
    [Description("Creates a new interest request record in the Pending status.")]
    public Task<InterestRequestResponse> CreateAsync(CancellationToken cancellationToken) =>
        service.CreateAsync(cancellationToken);

    [McpServerTool(Name = "interest_calculate_statistics", ReadOnly = true)]
    [Description("Calculates total, active and archived interest request counts.")]
    public Task<InterestRequestStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        service.CalculateStatisticsAsync(cancellationToken);
}
