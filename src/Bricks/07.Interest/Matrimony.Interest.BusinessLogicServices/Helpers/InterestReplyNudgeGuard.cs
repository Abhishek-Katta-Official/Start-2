using Matrimony.Interest.Domain.Enums;
using Matrimony.Interest.Domain.Repositories;
using Matrimony.Interest.Domain.Rules;
using Matrimony.Interest.Domain.Values;

namespace Matrimony.Interest.BusinessLogicServices.Helpers;

public sealed class InterestReplyNudgeGuard(IInterestRequestRepository interests, InterestAuditWriter audits)
{
    public async Task EnsureCanSendAsync(InterestPolicySettings settings, InterestChange change, CancellationToken cancellationToken)
    {
        if (settings.ReplyNudgeThreshold == 0 || change.Actor is not { } actor) return;
        var backlog = await interests.CountReplyBacklogAsync(actor.MemberUserId, InterestReplyNudgeRules.OverdueBefore(settings, change.Now), change.Now, cancellationToken);
        if (InterestReplyNudgeRules.Decide(backlog.OverdueReply, settings, actor.Source) != InterestReplyNudgeDecision.Bypassed) return;
        audits.Write(InterestReplyNudgeRules.DescribeBypass(backlog.OverdueReply, settings, actor.Source), change);
    }
}
