using System.ComponentModel;
using Matrimony.Subscription.BusinessLogicServices.Interfaces;
using Matrimony.Subscription.DTOs.Responses;
using ModelContextProtocol.Server;

namespace Matrimony.Subscription.Mcp.Tools;

[McpServerToolType]
public sealed class SubscriptionTools(IPlanSubscriptionService service)
{
    [McpServerTool(Name = "subscription_list_plans", ReadOnly = true)]
    [Description("Lists the plan catalogue from Free to Ultra Luxury plus the bureau service, with prices and feature codes.")]
    public Task<IReadOnlyList<SubscriptionPlanResponse>> ListPlansAsync(CancellationToken cancellationToken) =>
        service.ListPlansAsync(cancellationToken);

    [McpServerTool(Name = "subscription_list", ReadOnly = true)]
    [Description("Lists every plan subscription.")]
    public Task<IReadOnlyList<PlanSubscriptionResponse>> ListAsync(CancellationToken cancellationToken) =>
        service.ListAsync(cancellationToken);

    [McpServerTool(Name = "subscription_find_for_user", ReadOnly = true)]
    [Description("Shows a user's active plan, bureau service and unlocked feature codes.")]
    public Task<MySubscriptionsResponse> FindForUserAsync(
        [Description("The user id.")] Guid userId,
        CancellationToken cancellationToken) =>
        service.FindMineAsync(userId, cancellationToken);

    [McpServerTool(Name = "subscription_calculate_statistics", ReadOnly = true)]
    [Description("Calculates total, active and replaced subscription counts.")]
    public Task<PlanSubscriptionStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        service.CalculateStatisticsAsync(cancellationToken);
}
