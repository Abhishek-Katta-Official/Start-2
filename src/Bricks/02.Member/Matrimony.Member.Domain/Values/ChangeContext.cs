namespace Matrimony.Member.Domain.Values;

public sealed record ChangeContext(Guid? ActorUserId, DateTimeOffset Now, Guid? CorrelationId = null);
