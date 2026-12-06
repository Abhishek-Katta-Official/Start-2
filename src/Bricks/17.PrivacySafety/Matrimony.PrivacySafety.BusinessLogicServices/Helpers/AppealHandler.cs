using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.PrivacySafety.Domain.Repositories;
using Matrimony.PrivacySafety.DTOs.Requests;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Helpers;

public sealed class AppealHandler(IModerationCaseRepository cases, CaseReportFollower follower, RestrictionEvents events, PrivacySafetyRecorder recorder, TimeProvider timeProvider)
{
    public async Task SubmitAsync(Guid userId, SafetyRestriction restriction, SubmitAppealRequest request, CancellationToken cancellationToken)
    {
        restriction.SubmitAppeal(request.Statement?.Trim() ?? string.Empty, timeProvider.GetUtcNow());
        await UpdateCaseAsync(restriction, moderationCase => moderationCase.Status == ModerationCaseStatus.Actioned, moderationCase => moderationCase.OpenAppeal(), cancellationToken);
        recorder.Audit(userId, userId, "restriction.appeal.submit", nameof(SafetyRestriction), restriction.Id);
    }

    public async Task DecideAsync(Guid actorUserId, SafetyRestriction restriction, DecideAppealRequest request, CancellationToken cancellationToken)
    {
        restriction.DecideAppeal(actorUserId, request.IsOverturned, request.Reason?.Trim() ?? string.Empty, timeProvider.GetUtcNow());
        if (request.IsOverturned) events.RaiseRemoved(restriction);
        await UpdateCaseAsync(restriction, moderationCase => moderationCase.Status == ModerationCaseStatus.UnderAppeal, moderationCase => moderationCase.CloseAppeal($"appeal_{restriction.AppealStatus}".ToLowerInvariant(), timeProvider.GetUtcNow()), cancellationToken);
        recorder.Audit(actorUserId, restriction.SubjectUserId, "restriction.appeal.decide", nameof(SafetyRestriction), restriction.Id, restriction.AppealStatus.ToString());
    }

    private async Task UpdateCaseAsync(SafetyRestriction restriction, Func<ModerationCase, bool> canChange, Action<ModerationCase> change, CancellationToken cancellationToken)
    {
        var moderationCase = restriction.ModerationCaseId is { } caseId ? await cases.FindAsync(caseId, cancellationToken) : null;
        if (moderationCase is null || !canChange(moderationCase)) return;
        change(moderationCase);
        await follower.FollowAsync(moderationCase, cancellationToken);
    }
}
