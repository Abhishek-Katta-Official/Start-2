using System.ComponentModel;
using Matrimony.Subscription.BusinessLogicServices.Interfaces;
using Matrimony.Subscription.DTOs.Responses;
using ModelContextProtocol.Server;

namespace Matrimony.Subscription.Mcp.Tools;

[McpServerToolType]
public sealed class SubscriptionTools(IPlanSubscriptionService service)
{
    [McpServerTool(Name = "subscription_list", ReadOnly = true)]
    [Description("Lists every plan subscription record in the Subscription brick.")]
    public Task<IReadOnlyList<PlanSubscriptionResponse>> ListAsync(CancellationToken cancellationToken) =>
        service.ListAsync(cancellationToken);

    [McpServerTool(Name = "subscription_find", ReadOnly = true)]
    [Description("Finds one plan subscription record by its id.")]
    public Task<PlanSubscriptionResponse?> FindAsync(
        [Description("The plan subscription id.")] Guid id,
        CancellationToken cancellationToken) =>
        service.FindAsync(id, cancellationToken);

    [McpServerTool(Name = "subscription_create", Destructive = false)]
    [Description("Creates a new plan subscription record in the Pending status.")]
    public Task<PlanSubscriptionResponse> CreateAsync(CancellationToken cancellationToken) =>
        service.CreateAsync(cancellationToken);

    [McpServerTool(Name = "subscription_calculate_statistics", ReadOnly = true)]
    [Description("Calculates total, active and archived plan subscription counts.")]
    public Task<PlanSubscriptionStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        service.CalculateStatisticsAsync(cancellationToken);
}
