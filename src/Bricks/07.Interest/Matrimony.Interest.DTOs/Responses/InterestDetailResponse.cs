namespace Matrimony.Interest.DTOs.Responses;

public sealed record InterestDetailResponse(
    InterestResponse Interest,
    IReadOnlyList<InterestMessageResponse> Messages,
    IReadOnlyList<InterestHistoryResponse> History,
    string? ReplyMessage,
    string? DeclineReasonCode,
    InterestConnectionResponse? Connection,
    InterestNextActionsResponse NextActions);
