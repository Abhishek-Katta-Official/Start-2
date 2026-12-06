using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.PrivacySafety.Domain.Repositories;
using Matrimony.PrivacySafety.Domain.Rules;
using Matrimony.PrivacySafety.Domain.Values;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Helpers;

public sealed class RestrictionIssuer(ISafetyRestrictionRepository restrictions, RestrictionEvents events, TimeProvider timeProvider)
{
    public SafetyRestriction? IssueFor(ModerationCase moderationCase, ModerationActionType action, int? durationDays, Guid actorUserId)
    {
        if (ModerationActionRules.RestrictionFor(action) is not { } type) return null;
        var restriction = SafetyRestriction.Issue(Describe(moderationCase, action, type, durationDays, actorUserId), timeProvider.GetUtcNow());
        restrictions.Add(restriction);
        events.RaiseAppliedIfInForce(restriction);
        return restriction;
    }

    private static RestrictionIssue Describe(ModerationCase moderationCase, ModerationActionType action, RestrictionType type, int? durationDays, Guid actorUserId) =>
        new(moderationCase.SubjectUserId, type, moderationCase.ResolutionCode ?? action.ToString(), moderationCase.Id, actorUserId, ModerationActionRules.DurationFor(action, durationDays));
}
