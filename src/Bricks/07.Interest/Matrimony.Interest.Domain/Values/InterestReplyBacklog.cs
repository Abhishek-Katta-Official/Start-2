namespace Matrimony.Interest.Domain.Values;

public sealed record InterestReplyBacklog(int AwaitingReply, int OverdueReply)
{
    public static InterestReplyBacklog None => new(0, 0);
}
