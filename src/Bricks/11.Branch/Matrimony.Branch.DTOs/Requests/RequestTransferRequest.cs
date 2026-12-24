namespace Matrimony.Branch.DTOs.Requests;

public sealed record RequestTransferRequest(Guid MemberUserId, Guid ToBranchId, string? Reason);
