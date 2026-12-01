using Matrimony.Subscription.BusinessLogicServices.Helpers;
using Matrimony.Subscription.BusinessLogicServices.Interfaces;
using Matrimony.Subscription.BusinessLogicServices.Mappers;
using Matrimony.Subscription.Domain.Entities;
using Matrimony.Subscription.Domain.Repositories;
using Matrimony.Subscription.DTOs.Requests;
using Matrimony.Subscription.DTOs.Responses;

namespace Matrimony.Subscription.BusinessLogicServices.Services;

public sealed class PlanSubscriptionService(
    IPlanSubscriptionRepository subscriptions,
    ISubscriptionPlanRepository plans,
    TimeProvider timeProvider) : IPlanSubscriptionService
{
    public async Task<IReadOnlyList<SubscriptionPlanResponse>> ListPlansAsync(CancellationToken cancellationToken) =>
        (await plans.ListAsync(cancellationToken)).Select(plan => plan.MapToResponse()).ToList();

    public async Task<MySubscriptionsResponse> FindMineAsync(Guid userId, CancellationToken cancellationToken)
    {
        var active = await subscriptions.ListActiveForOwnerAsync(userId, timeProvider.GetUtcNow(), cancellationToken);
        return active.MapToSummary(await plans.ListAsync(cancellationToken));
    }

    public async Task<MySubscriptionsResponse> SubscribeAsync(Guid userId, SubscribeRequest request, CancellationToken cancellationToken)
    {
        var plan = await plans.RequireByCodeAsync(request.PlanCode, cancellationToken);
        var now = timeProvider.GetUtcNow();
        (await subscriptions.ListActiveForOwnerAsync(userId, now, cancellationToken)).ReplaceKind(plan.Kind);
        subscriptions.Add(PlanSubscription.Activate(userId, plan, request.BranchId, request.MatchmakerId, now));
        await subscriptions.SaveChangesAsync(cancellationToken);
        return await FindMineAsync(userId, cancellationToken);
    }

    public async Task<IReadOnlyList<PlanSubscriptionResponse>> ListAsync(CancellationToken cancellationToken) =>
        (await subscriptions.ListAsync(cancellationToken)).Select(subscription => subscription.MapToResponse()).ToList();

    public async Task<PlanSubscriptionStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        (await subscriptions.ListAsync(cancellationToken)).MapToStatistics().MapToResponse();
}
