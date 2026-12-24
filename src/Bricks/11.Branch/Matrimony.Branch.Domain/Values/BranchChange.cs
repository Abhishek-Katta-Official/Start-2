namespace Matrimony.Branch.Domain.Values;

public sealed record BranchChange(Guid? ActorUserId, DateTimeOffset Now, string? Reason = null);
