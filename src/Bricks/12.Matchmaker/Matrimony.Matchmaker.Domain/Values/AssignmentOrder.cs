namespace Matrimony.Matchmaker.Domain.Values;

public sealed record AssignmentOrder(Guid MemberUserId, Guid BranchId, Guid MatchmakerId, Guid? ActorUserId, string Reason, string EndReason);
