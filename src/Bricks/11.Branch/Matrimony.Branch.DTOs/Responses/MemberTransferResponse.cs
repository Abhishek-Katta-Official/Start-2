namespace Matrimony.Branch.DTOs.Responses;

public sealed record MemberTransferResponse(Guid Id, string FromBranchName, string ToBranchName, string Status, string Reason, DateTimeOffset RequestedOn, DateTimeOffset ExpiresOn, bool CanRefuse);
