namespace Matrimony.Interest.Domain.Values;

public sealed record InterestReplyInput(string? Message, string? ReasonCode)
{
    public static InterestReplyInput None => new(null, null);
}
