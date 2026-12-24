namespace Matrimony.SharedKernel.Matchmaking;

public sealed record MatchmakerEventEnvelope(
    Guid EventId,
    string EventType,
    Guid MemberUserId,
    Guid MatchmakerUserId,
    Guid MatchmakerId,
    Guid ActorUserId,
    Guid SubjectId,
    DateTimeOffset OccurredOn);
