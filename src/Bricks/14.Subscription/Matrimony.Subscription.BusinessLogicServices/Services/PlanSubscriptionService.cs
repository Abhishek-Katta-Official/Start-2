using Matrimony.Subscription.BusinessLogicServices.Interfaces;
using Matrimony.Subscription.BusinessLogicServices.Mappers;
using Matrimony.Subscription.Domain.Entities;
using Matrimony.Subscription.Domain.Enums;
using Matrimony.Subscription.Domain.Repositories;
using Matrimony.Subscription.DTOs.Requests;
using Matrimony.Subscription.DTOs.Responses;
using Matrimony.Subscription.Models.ValueObjects;
using Matrimony.SharedKernel;

namespace Matrimony.Subscription.BusinessLogicServices.Services;

public sealed class PlanSubscriptionService(
    IPlanSubscriptionRepository subscriptions,
    ISubscriptionPlanRepository plans,
    TimeProvider timeProvider) : IPlanSubscriptionService
{
    public async Task<IReadOnlyList<SubscriptionPlanResponse>> ListPlansAsync(CancellationToken cancellationToken)
    {
        var catalogue = await plans.ListAsync(cancellationToken);
        return catalogue.Select(plan => plan.MapToResponse()).ToList();
    }

    public async Task<MySubscriptionsResponse> FindMineAsync(Guid userId, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var active = (await subscriptions.ListForOwnerAsync(userId, cancellationToken)).Where(subscription => subscription.IsActiveOn(now)).ToList();
        var membership = active.FirstOrDefault(subscription => subscription.Kind == PlanKind.MembershipPlan);
        var bureau = active.FirstOrDefault(subscription => subscription.Kind == PlanKind.BureauService);
        var catalogue = await plans.ListAsync(cancellationToken);
        var featureCodes = active
            .SelectMany(subscription => catalogue.FirstOrDefault(plan => plan.Code == subscription.PlanCode)?.FeatureCodes ?? [])
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        return new MySubscriptionsResponse(
            membership?.PlanCode ?? SubscriptionPlan.FreePlanCode,
            membership?.MapToResponse(),
            bureau?.MapToResponse(),
            featureCodes);
    }

    public async Task<MySubscriptionsResponse> SubscribeAsync(Guid userId, SubscribeRequest request, CancellationToken cancellationToken)
    {
        var plan = await plans.FindByCodeAsync(request.PlanCode?.Trim().ToUpperInvariant() ?? string.Empty, cancellationToken)
            ?? throw new BusinessRuleException("subscription.unknown_plan", "Choose one of the listed plans.");
        var now = timeProvider.GetUtcNow();

        foreach (var existing in (await subscriptions.ListForOwnerAsync(userId, cancellationToken))
                     .Where(subscription => subscription.Kind == plan.Kind && subscription.IsActiveOn(now)))
        {
            existing.Replace();
        }

        subscriptions.Add(PlanSubscription.Activate(userId, plan, request.BranchId, request.MatchmakerId, now));
        await subscriptions.SaveChangesAsync(cancellationToken);

        return await FindMineAsync(userId, cancellationToken);
    }

    public async Task<IReadOnlyList<PlanSubscriptionResponse>> ListAsync(CancellationToken cancellationToken)
    {
        var all = await subscriptions.ListAsync(cancellationToken);
        return all.Select(subscription => subscription.MapToResponse()).ToList();
    }

    public async Task<PlanSubscriptionStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken)
    {
        var all = await subscriptions.ListAsync(cancellationToken);
        var statistics = new PlanSubscriptionStatistics(
            all.Count,
            all.Count(subscription => subscription.Status == PlanSubscriptionStatus.Active),
            all.Count(subscription => subscription.Status == PlanSubscriptionStatus.Archived));
        return statistics.MapToResponse();
    }
}
