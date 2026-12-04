namespace Matrimony.SharedKernel.Interests;

public sealed record InterestEventEnvelope(Guid EventId, string EventType, Guid? InterestId, Guid? ConnectionId, Guid? SenderUserId, Guid? ReceiverUserId, string Payload, DateTimeOffset OccurredOn);
