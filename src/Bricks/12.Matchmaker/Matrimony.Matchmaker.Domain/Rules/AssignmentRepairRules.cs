using Matrimony.Matchmaker.Domain.Entities;

namespace Matrimony.Matchmaker.Domain.Rules;

public static class AssignmentRepairRules
{
    public static readonly TimeSpan SettlingTime = TimeSpan.FromMinutes(10);

    public static bool IsSettled(DateTimeOffset changedOn, DateTimeOffset now) => changedOn <= now - SettlingTime;

    public static bool IsUnfinished(Guid wantedMatchmakerId, DateTimeOffset wantedOn, MatchmakerAssignment? assignment, DateTimeOffset now) =>
        assignment?.MatchmakerId != wantedMatchmakerId && IsSettled(wantedOn, now) && IsSettled(assignment?.AssignedOn ?? wantedOn, now);
}
