namespace Matrimony.Interest.DTOs.Responses;

public sealed record InterestSummaryResponse(int ReceivedAwaiting, int SentAwaiting, int Accepted, int ActiveConnections, int SentToday, int DailyLimit, bool HasPaidPlan);
