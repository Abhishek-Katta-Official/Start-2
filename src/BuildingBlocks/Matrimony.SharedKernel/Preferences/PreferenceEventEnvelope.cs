namespace Matrimony.SharedKernel.Preferences;

public sealed record PreferenceEventEnvelope(Guid EventId, string EventType, Guid PreferenceSetId, Guid OwnerUserId, string Payload, DateTimeOffset OccurredOn);
