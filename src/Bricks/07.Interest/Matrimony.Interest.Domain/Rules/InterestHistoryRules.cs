using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Enums;
using Matrimony.SharedKernel.Interests;

namespace Matrimony.Interest.Domain.Rules;

public static class InterestHistoryRules
{
    public static readonly IReadOnlyList<InterestRequestStatus> ContactedStatuses = [.. InterestLifecycle.Open, InterestRequestStatus.Accepted, InterestRequestStatus.Declined];

    public static bool IsContacted(InterestRequestStatus status) => ContactedStatuses.Contains(status);

    public static IReadOnlyList<InterestContact> Summarize(Guid memberUserId, IEnumerable<InterestRequest> newestFirst) =>
        newestFirst
            .Where(interest => IsContacted(interest.Status) && !IsHiddenFrom(memberUserId, interest))
            .DistinctBy(interest => FindCounterpart(memberUserId, interest))
            .Select(interest => new InterestContact(FindCounterpart(memberUserId, interest), DescribeStanding(memberUserId, interest)))
            .ToList();

    private static bool IsHiddenFrom(Guid memberUserId, InterestRequest interest) =>
        interest.Status == InterestRequestStatus.UnderReview && interest.ReceiverUserId == memberUserId;

    private static Guid FindCounterpart(Guid memberUserId, InterestRequest interest) =>
        interest.SenderUserId == memberUserId ? interest.ReceiverUserId : interest.SenderUserId;

    private static string DescribeStanding(Guid memberUserId, InterestRequest interest) => interest.Status switch
    {
        InterestRequestStatus.Accepted => InterestStandings.Accepted,
        InterestRequestStatus.Declined => InterestStandings.Declined,
        _ => interest.SenderUserId == memberUserId ? InterestStandings.Sent : InterestStandings.Received,
    };
}
