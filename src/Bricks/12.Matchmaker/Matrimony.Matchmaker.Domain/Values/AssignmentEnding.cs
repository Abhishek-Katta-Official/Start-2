namespace Matrimony.Matchmaker.Domain.Values;

public sealed record AssignmentEnding(Guid? ActorUserId, string Reason, DateTimeOffset Now);
