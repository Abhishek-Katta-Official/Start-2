using Matrimony.SharedKernel.Subscriptions;
using Matrimony.Subscription.BusinessLogicServices.Helpers;
using Matrimony.Subscription.BusinessLogicServices.Interfaces;
using Matrimony.Subscription.BusinessLogicServices.Mappers;
using Matrimony.Subscription.Domain.Repositories;
using Matrimony.Subscription.Domain.Rules;
using Matrimony.Subscription.DTOs.Requests;
using Matrimony.Subscription.DTOs.Responses;

namespace Matrimony.Subscription.BusinessLogicServices.Services;

public sealed class PlanSubscriptionService(
    IPlanSubscriptionRepository subscriptions,
    IEntitlementReader entitlements,
    SubscriptionOpener opener,
    CheckoutStarter checkout,
    SubscriptionCanceller canceller,
    SubscriptionCommitter committer,
    TimeProvider timeProvider) : IPlanSubscriptionService
{
    public const int ListSize = 500;

    public async Task<MySubscriptionsResponse> FindMineAsync(Guid userId, CancellationToken cancellationToken)
    {
        var owned = await subscriptions.ListForOwnerAsync(userId, cancellationToken);
        return owned.MapToSummary(timeProvider.GetUtcNow(), await entitlements.ListAsync(userId, cancellationToken));
    }

    public async Task<IReadOnlyList<PlanSubscriptionResponse>> ListMineAsync(Guid userId, CancellationToken cancellationToken) =>
        (await subscriptions.ListForOwnerAsync(userId, cancellationToken)).Select(subscription => subscription.MapToResponse()).ToList();

    public async Task<SubscriptionCheckoutResponse> SubscribeAsync(Guid userId, SubscribeRequest request, CancellationToken cancellationToken)
    {
        var (subscription, plan) = await opener.OpenAsync(userId, request, cancellationToken);
        var payment = await checkout.StartAsync(subscription, plan, cancellationToken);
        return subscription.MapToCheckout(payment);
    }

    public async Task<PlanSubscriptionResponse> CancelMineAsync(Guid userId, Guid subscriptionId, CancelSubscriptionRequest request, CancellationToken cancellationToken)
    {
        var subscription = await subscriptions.RequireOwnAsync(userId, subscriptionId, cancellationToken);
        canceller.Cancel(subscription, request, userId, SubscriptionReasons.CancelledByMember);
        await committer.CommitAsync(cancellationToken);
        return subscription.MapToResponse();
    }

    public async Task<IReadOnlyList<SubscriptionHistoryResponse>> ListMyHistoryAsync(Guid userId, Guid subscriptionId, CancellationToken cancellationToken)
    {
        var subscription = await subscriptions.RequireOwnAsync(userId, subscriptionId, cancellationToken);
        return (await subscriptions.ListHistoryAsync(subscription.Id, cancellationToken)).Select(history => history.MapToResponse()).ToList();
    }

    public async Task<IReadOnlyList<EntitlementResponse>> ListMyEntitlementsAsync(Guid userId, CancellationToken cancellationToken) =>
        (await entitlements.ListAsync(userId, cancellationToken)).Select(decision => decision.MapToResponse()).ToList();

    public async Task<IReadOnlyList<PlanSubscriptionResponse>> ListAsync(CancellationToken cancellationToken) =>
        (await subscriptions.ListAsync(ListSize, cancellationToken)).Select(subscription => subscription.MapToResponse()).ToList();

    public async Task<PlanSubscriptionResponse> CancelAsStaffAsync(Guid actorUserId, Guid subscriptionId, CancelSubscriptionRequest request, CancellationToken cancellationToken)
    {
        var subscription = await subscriptions.FindAsync(subscriptionId, cancellationToken) ?? throw SubscriptionErrors.NotFound();
        canceller.Cancel(subscription, request, actorUserId, SubscriptionReasons.CancelledByStaff);
        await committer.CommitAsync(cancellationToken);
        return subscription.MapToResponse();
    }

    public async Task<PlanSubscriptionStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        (await subscriptions.ListAsync(int.MaxValue, cancellationToken)).MapToStatistics(timeProvider.GetUtcNow()).MapToResponse();
}
