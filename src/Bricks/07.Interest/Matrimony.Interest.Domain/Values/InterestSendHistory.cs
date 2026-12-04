using Matrimony.Interest.Domain.Entities;

namespace Matrimony.Interest.Domain.Values;

public sealed record InterestSendHistory(InterestRequest? LatestSameDirection, InterestConnection? OpenConnection, int PendingOutgoing, int PendingIncoming, int SentToday, bool HasPaidPlan);
