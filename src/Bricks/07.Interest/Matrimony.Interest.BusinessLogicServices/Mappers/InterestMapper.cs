using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Enums;
using Matrimony.Interest.Domain.Rules;
using Matrimony.Interest.DTOs.Responses;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Interest.BusinessLogicServices.Mappers;

public static class InterestMapper
{
    public const string ProfileNotAvailable = "Profile not available";

    public static InterestResponse MapToResponse(this InterestRequest entity, Guid viewerUserId, IReadOnlyDictionary<Guid, MatchProfileSnapshot> people, IReadOnlyList<string> actions)
    {
        var other = people.GetValueOrDefault(entity.OtherMember(viewerUserId));
        return new(
            entity.Id,
            entity.InterestNumber,
            (entity.SenderUserId == viewerUserId ? InterestDirection.Sent : InterestDirection.Received).ToString(),
            entity.OtherMember(viewerUserId),
            other?.DisplayName ?? ProfileNotAvailable,
            other?.Initials ?? "?",
            other?.Age,
            other?.City,
            other?.Religion,
            other?.Occupation,
            entity.Message,
            entity.Status.ToString(),
            entity.Source.ToString(),
            entity.SentOn,
            entity.ExpiresOn,
            entity.RespondedOn,
            entity.ClosedOn,
            entity.IsSentOnBehalf,
            entity.ConnectionId,
            actions);
    }

    public static InterestCaseResponse MapToCase(this InterestRequest entity) =>
        new(entity.Id, entity.InterestNumber, entity.SenderUserId, entity.ReceiverUserId, entity.Status.ToString(), entity.Source.ToString(), entity.SentOn, entity.ExpiresOn, entity.ClosureReason, entity.PolicyVersion);

    public static string? DescribeVisibleReply(this InterestRequest entity, Guid viewerUserId) =>
        entity.Replies.FirstOrDefault(reply => reply.IsCurrent) switch
        {
            null => null,
            var reply when viewerUserId == entity.ReceiverUserId || reply.ReplyType == InterestReplyType.Accept => reply.Message,
            { ReplyType: InterestReplyType.Decline } => InterestDeclineReasons.KindMessage,
            _ => null,
        };

    public static string? DescribeDeclineReason(this InterestRequest entity, Guid viewerUserId) =>
        viewerUserId == entity.ReceiverUserId ? entity.Replies.FirstOrDefault(reply => reply.IsCurrent && reply.ReplyType == InterestReplyType.Decline)?.ReasonCode : null;
}
