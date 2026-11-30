using Matrimony.Subscription.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Subscription.Domain.Entities;

public sealed class PlanSubscription : AuditableEntity
{
    private PlanSubscription()
    {
    }

    public Guid OwnerUserId { get; private set; }

    public string PlanCode { get; private set; } = string.Empty;

    public PlanKind Kind { get; private set; }

    public Guid? BranchId { get; private set; }

    public Guid? MatchmakerId { get; private set; }

    public PlanSubscriptionStatus Status { get; private set; }

    public DateTimeOffset StartsOn { get; private set; }

    public DateTimeOffset? EndsOn { get; private set; }

    public static PlanSubscription Activate(Guid ownerUserId, SubscriptionPlan plan, Guid? branchId, Guid? matchmakerId, DateTimeOffset now)
    {
        if (plan.Kind == PlanKind.BureauService && (branchId is null || matchmakerId is null))
        {
            throw new BusinessRuleException("subscription.bureau_required", "Choose a branch and a matchmaker for the bureau service.");
        }

        return new PlanSubscription
        {
            OwnerUserId = ownerUserId,
            PlanCode = plan.Code,
            Kind = plan.Kind,
            BranchId = branchId,
            MatchmakerId = matchmakerId,
            Status = PlanSubscriptionStatus.Active,
            StartsOn = now,
            EndsOn = plan.DurationDays is { } days ? now.AddDays(days) : null
        };
    }

    public bool IsActiveOn(DateTimeOffset now) => Status == PlanSubscriptionStatus.Active && (EndsOn is null || EndsOn > now);

    public void Replace() => Status = PlanSubscriptionStatus.Archived;
}
