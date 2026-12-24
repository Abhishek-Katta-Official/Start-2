namespace Matrimony.SharedKernel.Branches;

public sealed record MemberBranchMove(Guid MemberUserId, Guid FromBranchId, Guid ToBranchId, Guid ActorUserId, string Reason);
