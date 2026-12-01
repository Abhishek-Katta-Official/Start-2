namespace Matrimony.Interest.DTOs.Responses;

public sealed record InterestInboxResponse(
    IReadOnlyList<InterestResponse> Received,
    IReadOnlyList<InterestResponse> Sent,
    int SentToday,
    int DailyLimit,
    bool HasPaidPlan);
