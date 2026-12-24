namespace Matrimony.Matchmaker.Domain.Values;

public sealed record ReportedAction(Guid SourceEventId, string Action, Guid ActorUserId, Guid MemberUserId, Guid? TargetUserId, DateTimeOffset OccurredOn);
