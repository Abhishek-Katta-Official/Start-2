namespace Matrimony.SharedKernel.Matchmaking;

public sealed record MatchmakerAssignmentCommand(Guid ActorUserId, Guid MemberUserId, Guid BranchId, Guid MatchmakerId);
