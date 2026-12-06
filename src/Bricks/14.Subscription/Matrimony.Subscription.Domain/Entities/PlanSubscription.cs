using Matrimony.SharedKernel;
using Matrimony.Subscription.Domain.Enums;
using Matrimony.Subscription.Domain.Rules;
using Matrimony.Subscription.Domain.Values;

namespace Matrimony.Subscription.Domain.Entities;

public sealed class PlanSubscription : AuditableEntity
{
    private PlanSubscription()
    {
    }

    public string SubscriptionNumber { get; private set; } = string.Empty;

    public Guid OwnerUserId { get; private set; }

    public SubscriberType SubscriberType { get; private set; }

    public string PlanCode { get; private set; } = string.Empty;

    public Guid PlanVersionId { get; private set; }

    public int PlanVersion { get; private set; }

    public PlanKind Kind { get; private set; }

    public Guid? BranchId { get; private set; }

    public Guid? MatchmakerId { get; private set; }

    public PlanSubscriptionStatus Status { get; private set; }

    public long PriceMinorUnits { get; private set; }

    public string Currency { get; private set; } = PlanRules.RupeeCurrency;

    public bool TaxInclusive { get; private set; }

    public int? DurationDays { get; private set; }

    public Guid? PaymentOrderId { get; private set; }

    public DateTimeOffset StartsOn { get; private set; }

    public DateTimeOffset? EndsOn { get; private set; }

    public DateTimeOffset? ActivatedOn { get; private set; }

    public bool CancelAtPeriodEnd { get; private set; }

    public DateTimeOffset? CancelledOn { get; private set; }

    public string? CancellationReason { get; private set; }

    public static PlanSubscription Open(SubscriptionOpening opening, SubscriptionPlan plan, DateTimeOffset now)
    {
        SubscriptionRules.EnsureCanOpen(plan, opening);
        return new PlanSubscription
        {
            SubscriptionNumber = opening.SubscriptionNumber, OwnerUserId = opening.OwnerUserId, SubscriberType = SubscriberType.Member, PlanCode = plan.Code,
            PlanVersionId = plan.Id, PlanVersion = plan.Version, Kind = plan.Kind, BranchId = opening.BranchId, MatchmakerId = opening.MatchmakerId,
            Status = PlanSubscriptionStatus.PendingPayment, PriceMinorUnits = plan.PriceMinorUnits ?? 0, Currency = plan.Currency, TaxInclusive = plan.TaxInclusive,
            DurationDays = plan.DurationDays, StartsOn = now,
        };
    }

    public bool IsActiveOn(DateTimeOffset now) => Status == PlanSubscriptionStatus.Active && (EndsOn is null || EndsOn > now);

    public bool MatchesPayment(long amountMinorUnits, string currency) => amountMinorUnits == PriceMinorUnits && string.Equals(currency, Currency, StringComparison.OrdinalIgnoreCase);

    public void AttachPaymentOrder(Guid paymentOrderId) => PaymentOrderId = paymentOrderId;

    public SubscriptionStatusChange Activate(string reason, DateTimeOffset now)
    {
        var change = MoveTo(PlanSubscriptionStatus.Active, reason);
        (StartsOn, ActivatedOn, EndsOn) = (now, now, DurationDays is { } days ? now.AddDays(days) : null);
        return change;
    }

    public SubscriptionStatusChange Cancel(string reason, DateTimeOffset now)
    {
        var change = MoveTo(PlanSubscriptionStatus.Cancelled, reason);
        (CancelledOn, CancellationReason) = (now, reason);
        return change;
    }

    public void ScheduleCancellation(string reason)
    {
        if (Status != PlanSubscriptionStatus.Active || EndsOn is null) throw SubscriptionErrors.Invalid("cancel_at_period_end_unavailable", "Only an active subscription with an end date can be cancelled at the end of its period.");
        (CancelAtPeriodEnd, CancellationReason) = (true, reason);
    }

    public SubscriptionStatusChange? ExpireIfDue(DateTimeOffset now)
    {
        if (Status != PlanSubscriptionStatus.Active || EndsOn is null || EndsOn > now) return null;
        return CancelAtPeriodEnd ? Cancel(CancellationReason ?? SubscriptionReasons.CancelledAtPeriodEnd, now) : MoveTo(PlanSubscriptionStatus.Expired, SubscriptionReasons.TermEnded);
    }

    private SubscriptionStatusChange MoveTo(PlanSubscriptionStatus next, string reason)
    {
        SubscriptionLifecycle.EnsureCanMove(Status, next);
        var change = new SubscriptionStatusChange(Status, next, reason);
        Status = next;
        return change;
    }
}
