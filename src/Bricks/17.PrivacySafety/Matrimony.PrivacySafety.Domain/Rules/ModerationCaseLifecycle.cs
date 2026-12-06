using Matrimony.PrivacySafety.Domain.Enums;

namespace Matrimony.PrivacySafety.Domain.Rules;

public static class ModerationCaseLifecycle
{
    private static readonly IReadOnlySet<(ModerationCaseStatus From, ModerationCaseStatus To)> Allowed = new HashSet<(ModerationCaseStatus, ModerationCaseStatus)>
    {
        (ModerationCaseStatus.Investigating, ModerationCaseStatus.Actioned),
        (ModerationCaseStatus.Investigating, ModerationCaseStatus.Dismissed),
        (ModerationCaseStatus.Actioned, ModerationCaseStatus.Actioned),
        (ModerationCaseStatus.Actioned, ModerationCaseStatus.UnderAppeal),
        (ModerationCaseStatus.UnderAppeal, ModerationCaseStatus.Closed),
    };

    public static bool CanMove(ModerationCaseStatus from, ModerationCaseStatus to) => Allowed.Contains((from, to));

    public static void EnsureCanMove(ModerationCaseStatus from, ModerationCaseStatus to)
    {
        if (!CanMove(from, to)) throw PrivacySafetyErrors.InvalidTransition(from.ToString(), to.ToString());
    }

    public static void EnsureCanAssign(ModerationCaseStatus status)
    {
        if (status is not (ModerationCaseStatus.Open or ModerationCaseStatus.Investigating or ModerationCaseStatus.UnderAppeal)) throw PrivacySafetyErrors.InvalidTransition(status.ToString(), "assigned");
    }
}
