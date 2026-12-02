namespace Matrimony.SharedKernel.Profiles;

public sealed record ProfileEventEnvelope(Guid EventId, string EventType, Guid ProfileId, Guid OwnerUserId, string Payload, DateTimeOffset OccurredOn);
