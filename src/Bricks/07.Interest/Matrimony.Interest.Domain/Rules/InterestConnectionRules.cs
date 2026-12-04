namespace Matrimony.Interest.Domain.Rules;

public static class InterestConnectionRules
{
    public static (Guid First, Guid Second) Order(Guid oneUserId, Guid otherUserId) =>
        oneUserId.CompareTo(otherUserId) <= 0 ? (oneUserId, otherUserId) : (otherUserId, oneUserId);
}
