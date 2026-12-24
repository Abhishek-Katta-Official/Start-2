using Matrimony.Interest.Domain.Rules;
using Matrimony.Interest.Domain.Values;
using Matrimony.Interest.DTOs.Responses;

namespace Matrimony.Interest.BusinessLogicServices.Helpers;

public sealed class InterestActionRunner(
    InterestAccessGuard access,
    InterestLoader loader,
    InterestPolicyReader policies,
    InterestSafetyGate safety,
    InterestEventWriter events,
    InterestAuditWriter audits,
    InterestCommitter committer,
    InterestResponseBuilder responses,
    InterestClock clock)
{
    public async Task<InterestDetailResponse> RunAsync(InterestActor actor, Guid interestId, InterestActionPlan plan, CancellationToken cancellationToken)
    {
        await access.EnsureDelegatedAsync(actor, plan.StaffPermission, InterestDelegationRules.RequiredFor(plan.Action), cancellationToken);
        var context = new InterestActionContext(await loader.RequireForMemberAsync(interestId, actor.MemberUserId, cancellationToken), await policies.ReadForMemberAsync(actor.MemberUserId, cancellationToken), clock.Change(actor));
        await safety.EnsurePairAllowedAsync(context.Interest, context.Change, cancellationToken);
        await plan.Apply(context, cancellationToken);
        return await FinishAsync(context, plan, cancellationToken);
    }

    private async Task<InterestDetailResponse> FinishAsync(InterestActionContext context, InterestActionPlan plan, CancellationToken cancellationToken)
    {
        events.Write(plan.EventType, context.Interest, context.Change);
        audits.WriteIfOnBehalf(context.Interest, plan.Action, context.Change);
        await committer.CommitAsync(cancellationToken);
        return await responses.BuildDetailAsync(context.Interest, context.Change.Actor!.MemberUserId, cancellationToken);
    }
}
