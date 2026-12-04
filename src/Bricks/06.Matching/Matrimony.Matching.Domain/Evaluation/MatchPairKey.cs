namespace Matrimony.Matching.Domain.Evaluation;

public sealed record MatchPairKey(Guid FirstUserId, Guid SecondUserId)
{
    public static MatchPairKey Of(Guid oneUserId, Guid otherUserId) =>
        oneUserId.CompareTo(otherUserId) <= 0 ? new(oneUserId, otherUserId) : new(otherUserId, oneUserId);
}
