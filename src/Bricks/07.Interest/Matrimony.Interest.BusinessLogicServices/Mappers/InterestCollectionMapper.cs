using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Rules;
using Matrimony.Interest.Domain.Values;
using Matrimony.Interest.DTOs.Responses;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Interest.BusinessLogicServices.Mappers;

public static class InterestCollectionMapper
{
    public static IReadOnlyList<InterestResponse> MapToResponses(this IEnumerable<InterestRequest> items, Guid viewerUserId, IReadOnlyDictionary<Guid, MatchProfileSnapshot> people, InterestPolicySettings settings, DateTimeOffset now) =>
        items.Select(item => item.MapToResponse(viewerUserId, people, InterestAvailableActions.For(item, viewerUserId, settings, now))).ToList();

    public static InterestInboxResponse MapToInbox(this IReadOnlyList<InterestResponse> items, IReadOnlyList<InterestConnectionResponse> connections, InterestSummaryResponse summary) =>
        new(
            items.Where(item => item.Direction == nameof(Domain.Enums.InterestDirection.Received)).ToList(),
            items.Where(item => item.Direction == nameof(Domain.Enums.InterestDirection.Sent)).ToList(),
            connections,
            summary,
            summary.SentToday,
            summary.DailyLimit,
            summary.HasPaidPlan);

    public static InterestSummaryResponse MapToSummary(this InterestCounts counts, int sentToday, int dailyLimit, bool hasPaidPlan, InterestReplyBacklog backlog, InterestPolicySettings settings) =>
        new(
            counts.ReceivedAwaiting,
            counts.SentAwaiting,
            counts.Accepted,
            counts.ActiveConnections,
            sentToday,
            dailyLimit,
            hasPaidPlan,
            backlog.AwaitingReply,
            backlog.OverdueReply,
            InterestReplyNudgeRules.IsSendingPaused(backlog.OverdueReply, settings),
            settings.ReplyNudgeThreshold,
            settings.ReplyNudgeAfterDays);

    public static InterestPageResponse MapToPage(this IReadOnlyList<InterestResponse> items, int totalCount, int page, int pageSize) => new(items, totalCount, page, pageSize);
}
