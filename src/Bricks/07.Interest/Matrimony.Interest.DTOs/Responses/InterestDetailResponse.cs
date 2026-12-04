namespace Matrimony.Interest.DTOs.Responses;

public sealed record InterestDetailResponse(
    InterestResponse Interest,
    IReadOnlyList<InterestMessageResponse> Messages,
    IReadOnlyList<InterestHistoryResponse> History,
    string? ReplyMessage,
    InterestConnectionResponse? Connection,
    InterestNextActionsResponse NextActions);
