namespace Matrimony.Branch.Domain.Values;

public sealed record TransferOrder(Guid MemberUserId, Guid ToBranchId, string Reason);
