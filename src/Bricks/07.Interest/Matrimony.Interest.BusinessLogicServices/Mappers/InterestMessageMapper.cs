using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Enums;
using Matrimony.Interest.Domain.Rules;
using Matrimony.Interest.DTOs.Responses;

namespace Matrimony.Interest.BusinessLogicServices.Mappers;

public static class InterestMessageMapper
{
    public static IReadOnlyList<InterestMessageResponse> MapToMessages(this InterestRequest entity, Guid viewerUserId) =>
        entity.Messages
            .OrderBy(message => message.SentOn)
            .Select(message => InterestDeclineReasons.IsHiddenFrom(message.MessageType, entity.ReceiverUserId, viewerUserId) ? message.MapToKindResponse(viewerUserId) : message.MapToResponse(viewerUserId))
            .ToList();

    public static InterestMessageResponse MapToResponse(this InterestMessage message, Guid viewerUserId) =>
        new(
            message.Id,
            message.MessageType.ToString(),
            DescribeDirection(message, viewerUserId),
            message.Text,
            message.ReasonCode,
            message.SentOn,
            message.AuthorUserId != message.SenderUserId);

    public static InterestMessageResponse MapToKindResponse(this InterestMessage message, Guid viewerUserId) =>
        new(message.Id, message.MessageType.ToString(), DescribeDirection(message, viewerUserId), InterestDeclineReasons.KindMessage, null, message.SentOn, false);

    private static string DescribeDirection(InterestMessage message, Guid viewerUserId) =>
        (message.SenderUserId == viewerUserId ? InterestDirection.Sent : InterestDirection.Received).ToString();
}
