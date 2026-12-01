using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Enums;
using Matrimony.Interest.DTOs.Responses;
using Matrimony.Interest.Models.ValueObjects;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Interest.BusinessLogicServices.Mappers;

public static class InterestMapper
{
    public const string Received = "Received";

    public const string Sent = "Sent";

    public static InterestResponse MapToResponse(this InterestRequest entity, Guid memberUserId, IReadOnlyDictionary<Guid, MatchProfileSnapshot> people)
    {
        var otherUserId = entity.SenderUserId == memberUserId ? entity.ReceiverUserId : entity.SenderUserId;
        var other = people.GetValueOrDefault(otherUserId);
        return new(
            entity.Id,
            entity.SenderUserId == memberUserId ? Sent : Received,
            otherUserId,
            other?.DisplayName ?? "Profile not available",
            other?.Initials ?? "?",
            other?.Age,
            other?.City,
            other?.Religion,
            other?.Occupation,
            entity.Message,
            entity.Status.ToString(),
            entity.SentOn,
            entity.ExpiresOn,
            entity.RespondedOn,
            entity.IsSentOnBehalf);
    }

    public static InterestInboxResponse MapToInbox(this IReadOnlyList<InterestRequest> entities, Guid memberUserId, IReadOnlyDictionary<Guid, MatchProfileSnapshot> people, int sentToday, int dailyLimit, bool hasPaidPlan) =>
        new(
            entities.Where(entity => entity.ReceiverUserId == memberUserId && entity.Status != InterestRequestStatus.Withdrawn).Select(entity => entity.MapToResponse(memberUserId, people)).ToList(),
            entities.Where(entity => entity.SenderUserId == memberUserId).Select(entity => entity.MapToResponse(memberUserId, people)).ToList(),
            sentToday,
            dailyLimit,
            hasPaidPlan);

    public static InterestRequestStatisticsResponse MapToStatisticsResponse(this IReadOnlyList<InterestRequest> entities)
    {
        var statistics = new InterestRequestStatistics(
            entities.Count,
            entities.Count(entity => entity.Status is InterestRequestStatus.Sent or InterestRequestStatus.Accepted),
            entities.Count(entity => entity.Status is not (InterestRequestStatus.Sent or InterestRequestStatus.Accepted)));
        return new(statistics.TotalCount, statistics.ActiveCount, statistics.ArchivedCount);
    }
}
