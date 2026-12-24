namespace Matrimony.Matchmaker.Domain.Values;

public sealed record MatchmakerCaseload(Guid MatchmakerId, int ActiveCount, int ChangeRequestCount)
{
    public static MatchmakerCaseload Empty(Guid matchmakerId) => new(matchmakerId, 0, 0);
}
