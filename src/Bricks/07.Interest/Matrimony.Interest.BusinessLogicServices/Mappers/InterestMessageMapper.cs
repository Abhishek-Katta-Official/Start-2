using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Enums;
using Matrimony.Interest.DTOs.Responses;

namespace Matrimony.Interest.BusinessLogicServices.Mappers;

public static class InterestMessageMapper
{
    public static IReadOnlyList<InterestMessageResponse> MapToMessages(this InterestRequest entity, Guid viewerUserId) =>
        entity.Messages.OrderBy(message => message.SentOn).Select(message => message.MapToResponse(viewerUserId)).ToList();

    public static InterestMessageResponse MapToResponse(this InterestMessage message, Guid viewerUserId) =>
        new(
            message.Id,
            message.MessageType.ToString(),
            (message.SenderUserId == viewerUserId ? InterestDirection.Sent : InterestDirection.Received).ToString(),
            message.Text,
            message.ReasonCode,
            message.SentOn,
            message.AuthorUserId != message.SenderUserId);
}
