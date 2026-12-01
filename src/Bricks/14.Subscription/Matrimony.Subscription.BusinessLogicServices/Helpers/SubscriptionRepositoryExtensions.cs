using Matrimony.Subscription.Domain.Entities;
using Matrimony.Subscription.Domain.Enums;
using Matrimony.Subscription.Domain.Repositories;
using Matrimony.SharedKernel;

namespace Matrimony.Subscription.BusinessLogicServices.Helpers;

public static class SubscriptionRepositoryExtensions
{
    public static async Task<IReadOnlyList<PlanSubscription>> ListActiveForOwnerAsync(this IPlanSubscriptionRepository repository, Guid ownerUserId, DateTimeOffset now, CancellationToken cancellationToken) =>
        (await repository.ListForOwnerAsync(ownerUserId, cancellationToken)).Where(subscription => subscription.IsActiveOn(now)).ToList();

    public static async Task<SubscriptionPlan> RequireByCodeAsync(this ISubscriptionPlanRepository repository, string? code, CancellationToken cancellationToken) =>
        await repository.FindByCodeAsync(code?.Trim().ToUpperInvariant() ?? string.Empty, cancellationToken)
        ?? throw new BusinessRuleException("subscription.unknown_plan", "Choose one of the listed plans.");

    public static void ReplaceKind(this IEnumerable<PlanSubscription> active, PlanKind kind)
    {
        foreach (var subscription in active.Where(subscription => subscription.Kind == kind))
        {
            subscription.Replace();
        }
    }
}
