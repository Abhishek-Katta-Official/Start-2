using Matrimony.Interest.Domain.Enums;

namespace Matrimony.Interest.Domain.Rules;

public static class InterestHistoryRules
{
    public static readonly IReadOnlyList<InterestRequestStatus> ContactedStatuses = [.. InterestLifecycle.Open, InterestRequestStatus.Accepted, InterestRequestStatus.Declined];

    public static bool IsContacted(InterestRequestStatus status) => ContactedStatuses.Contains(status);

    public static IReadOnlyList<Guid> ListCounterparts(Guid memberUserId, IEnumerable<(Guid SenderUserId, Guid ReceiverUserId, InterestRequestStatus Status)> interests) =>
        interests
            .Where(interest => IsContacted(interest.Status) && (interest.SenderUserId == memberUserId || interest.ReceiverUserId == memberUserId))
            .Select(interest => interest.SenderUserId == memberUserId ? interest.ReceiverUserId : interest.SenderUserId)
            .Distinct()
            .ToList();
}
