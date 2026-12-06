using System.ComponentModel;
using Matrimony.Subscription.BusinessLogicServices.Interfaces;
using Matrimony.Subscription.DTOs.Responses;
using ModelContextProtocol.Server;

namespace Matrimony.Subscription.Mcp.Tools;

[McpServerToolType]
public sealed class SubscriptionTools(IPlanSubscriptionService subscriptions, IPlanCatalogueService catalogue)
{
    [McpServerTool(Name = "subscription_list_plans", ReadOnly = true)]
    [Description("Lists the published plans with price in minor units, currency, duration and entitlements.")]
    public Task<IReadOnlyList<SubscriptionPlanResponse>> ListPlansAsync(CancellationToken cancellationToken) =>
        catalogue.ListPublishedAsync(cancellationToken);

    [McpServerTool(Name = "subscription_list_plan_versions", ReadOnly = true)]
    [Description("Lists every version of one plan, newest first, with its status (Draft, Published or Retired).")]
    public Task<IReadOnlyList<SubscriptionPlanResponse>> ListPlanVersionsAsync(
        [Description("The plan code, for example PREMIUM.")] string code,
        CancellationToken cancellationToken) =>
        catalogue.ListVersionsAsync(code, cancellationToken);

    [McpServerTool(Name = "subscription_list", ReadOnly = true)]
    [Description("Lists the most recent subscriptions with number, status, price snapshot and payment order.")]
    public Task<IReadOnlyList<PlanSubscriptionResponse>> ListAsync(CancellationToken cancellationToken) =>
        subscriptions.ListAsync(cancellationToken);

    [McpServerTool(Name = "subscription_find_for_user", ReadOnly = true)]
    [Description("Finds the active membership plan, bureau service, pending payments and unlocked features of one user.")]
    public Task<MySubscriptionsResponse> FindForUserAsync(
        [Description("The user id.")] Guid userId,
        CancellationToken cancellationToken) =>
        subscriptions.FindMineAsync(userId, cancellationToken);

    [McpServerTool(Name = "subscription_list_entitlements", ReadOnly = true)]
    [Description("Lists the features a user is entitled to through active subscriptions, with limits and the plan that grants each.")]
    public Task<IReadOnlyList<EntitlementResponse>> ListEntitlementsAsync(
        [Description("The user id.")] Guid userId,
        CancellationToken cancellationToken) =>
        subscriptions.ListMyEntitlementsAsync(userId, cancellationToken);

    [McpServerTool(Name = "subscription_calculate_statistics", ReadOnly = true)]
    [Description("Counts all, active, pending-payment and ended subscriptions.")]
    public Task<PlanSubscriptionStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        subscriptions.CalculateStatisticsAsync(cancellationToken);
}
