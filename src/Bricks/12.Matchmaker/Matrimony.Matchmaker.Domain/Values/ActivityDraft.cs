namespace Matrimony.Matchmaker.Domain.Values;

public sealed record ActivityDraft(string Action, Guid? ActorUserId, DateTimeOffset OccurredOn, Guid? TargetUserId = null, Guid? SourceEventId = null);
