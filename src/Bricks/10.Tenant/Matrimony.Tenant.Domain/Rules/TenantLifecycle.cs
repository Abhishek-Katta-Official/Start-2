using Matrimony.SharedKernel.Tenancy;
using Matrimony.Tenant.Domain.Enums;
using Matrimony.Tenant.Domain.Values;
using static Matrimony.Tenant.Domain.Enums.BureauTenantStatus;

namespace Matrimony.Tenant.Domain.Rules;

public static class TenantLifecycle
{
    public static readonly IReadOnlyDictionary<TenantLifecycleAction, TenantTransition> Transitions = new Dictionary<TenantLifecycleAction, TenantTransition>
    {
        [TenantLifecycleAction.Activate] = new(new HashSet<BureauTenantStatus> { Provisioning }, Active, TenantEventTypes.TenantActivated, false),
        [TenantLifecycleAction.Suspend] = new(new HashSet<BureauTenantStatus> { Active }, Suspended, TenantEventTypes.TenantSuspended, true),
        [TenantLifecycleAction.Reactivate] = new(new HashSet<BureauTenantStatus> { Suspended }, Active, TenantEventTypes.TenantReactivated, true),
        [TenantLifecycleAction.RequestClosure] = new(new HashSet<BureauTenantStatus> { Provisioning, Active, Suspended }, ClosurePending, TenantEventTypes.TenantClosureRequested, true),
        [TenantLifecycleAction.CompleteClosure] = new(new HashSet<BureauTenantStatus> { ClosurePending }, Closed, TenantEventTypes.TenantClosed, true),
    };

    public static bool IsOperational(BureauTenantStatus status) => status is Provisioning or Active;

    public static bool CanTransition(BureauTenantStatus from, TenantLifecycleAction action) => Transitions[action].From.Contains(from);

    public static TenantTransition Resolve(BureauTenantStatus from, TenantLifecycleAction action, string? reason) =>
        !CanTransition(from, action) ? throw TenantErrors.InvalidTransition(from, action)
        : Transitions[action].RequiresReason && string.IsNullOrWhiteSpace(reason) ? throw TenantErrors.ReasonRequired()
        : Transitions[action];

    public static IReadOnlyList<TenantLifecycleAction> AvailableActions(BureauTenantStatus from) =>
        Transitions.Where(pair => pair.Value.From.Contains(from)).Select(pair => pair.Key).ToList();
}
