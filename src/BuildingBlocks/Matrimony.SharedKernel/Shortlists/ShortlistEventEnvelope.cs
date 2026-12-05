namespace Matrimony.SharedKernel.Shortlists;

public sealed record ShortlistEventEnvelope(
    Guid EventId,
    string EventType,
    Guid OwnerUserId,
    Guid ShortlistId,
    Guid? ShortlistItemId,
    Guid? CandidateUserId,
    Guid ActorUserId,
    string Payload,
    DateTimeOffset OccurredOn);
