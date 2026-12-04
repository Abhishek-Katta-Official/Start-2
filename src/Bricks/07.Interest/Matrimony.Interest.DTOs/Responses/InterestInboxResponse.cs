namespace Matrimony.Interest.DTOs.Responses;

public sealed record InterestInboxResponse(
    IReadOnlyList<InterestResponse> Received,
    IReadOnlyList<InterestResponse> Sent,
    IReadOnlyList<InterestConnectionResponse> Connections,
    InterestSummaryResponse Summary,
    int SentToday,
    int DailyLimit,
    bool HasPaidPlan);
