using Matrimony.Subscription.Domain.Entities;
using Matrimony.Subscription.Domain.Repositories;
using Matrimony.Subscription.Domain.Values;
using Matrimony.Subscription.DTOs.Requests;

namespace Matrimony.Subscription.BusinessLogicServices.Helpers;

public sealed class SubscriptionOpener(
    ISubscriptionPlanRepository plans,
    IPlanSubscriptionRepository subscriptions,
    ISubscriptionNumberSequence numbers,
    BureauPlacementGuard placement,
    SubscriptionRecorder recorder,
    TimeProvider timeProvider)
{
    public async Task<(PlanSubscription Subscription, SubscriptionPlan Plan)> OpenAsync(Guid ownerUserId, SubscribeRequest request, CancellationToken cancellationToken)
    {
        var plan = await plans.RequirePublishedAsync(request.PlanCode, cancellationToken);
        await placement.EnsureValidAsync(plan, request, cancellationToken);
        var subscription = PlanSubscription.Open(new SubscriptionOpening(ownerUserId, await numbers.NextAsync(cancellationToken), request.BranchId, request.MatchmakerId), plan, timeProvider.GetUtcNow());
        subscriptions.Add(subscription);
        recorder.RecordOpened(subscription, ownerUserId);
        return (subscription, plan);
    }
}
