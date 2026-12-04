namespace Matrimony.Interest.Domain.Values;

public sealed record InterestCounts(int ReceivedAwaiting, int SentAwaiting, int Accepted, int ActiveConnections);
