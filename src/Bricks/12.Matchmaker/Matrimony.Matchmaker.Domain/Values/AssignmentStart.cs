namespace Matrimony.Matchmaker.Domain.Values;

public sealed record AssignmentStart(Guid MemberUserId, Guid? ActorUserId, string Reason, DateTimeOffset Now);
