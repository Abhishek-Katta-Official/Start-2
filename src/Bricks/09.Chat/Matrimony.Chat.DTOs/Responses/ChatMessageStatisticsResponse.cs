namespace Matrimony.Chat.DTOs.Responses;

public sealed record ChatMessageStatisticsResponse(int TotalCount, int ActiveCount, int ArchivedCount);
