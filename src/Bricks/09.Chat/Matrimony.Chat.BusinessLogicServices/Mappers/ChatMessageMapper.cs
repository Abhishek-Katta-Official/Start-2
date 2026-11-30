using Matrimony.Chat.Domain.Entities;
using Matrimony.Chat.DTOs.Responses;
using Matrimony.Chat.Models.ValueObjects;

namespace Matrimony.Chat.BusinessLogicServices.Mappers;

public static class ChatMessageMapper
{
    public static ChatMessageResponse MapToResponse(this ChatMessage entity) =>
        new(entity.Id, entity.Status.ToString(), entity.CreatedOn);

    public static ChatMessageStatisticsResponse MapToResponse(this ChatMessageStatistics statistics) =>
        new(statistics.TotalCount, statistics.ActiveCount, statistics.ArchivedCount);
}
