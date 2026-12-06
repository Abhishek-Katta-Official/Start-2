using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.PrivacySafety.Domain.Rules;
using Matrimony.PrivacySafety.DTOs.Requests;
using Matrimony.SharedKernel;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Helpers;

public sealed class ModerationActionTaker(RestrictionIssuer issuer, CaseReportFollower follower, PrivacySafetyRecorder recorder, TimeProvider timeProvider)
{
    public async Task TakeAsync(Guid actorUserId, ModerationCase moderationCase, TakeModerationActionRequest request, CancellationToken cancellationToken)
    {
        var action = EnumReader.Read<ModerationActionType>(request.Action, "Action");
        ModerationActionRules.EnsureCanTake(action, moderationCase.Severity, request.DurationDays, request.ResolutionCode);
        moderationCase.RecordAction(action, TextLimits.Require(request.ResolutionCode, TextLimits.ReasonCodeLength, "ResolutionCode"), timeProvider.GetUtcNow());
        issuer.IssueFor(moderationCase, action, request.DurationDays, actorUserId);
        await follower.FollowAsync(moderationCase, cancellationToken);
        recorder.Audit(actorUserId, moderationCase.SubjectUserId, "moderation.action", nameof(ModerationCase), moderationCase.Id, action.ToString());
    }
}
