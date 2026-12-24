namespace Matrimony.Branch.DTOs.Responses;

public sealed record BranchTransferResponse(
    Guid Id,
    Guid MemberUserId,
    string MemberName,
    Guid FromBranchId,
    string FromBranchName,
    Guid ToBranchId,
    string ToBranchName,
    string Status,
    string Reason,
    string? RequestedByName,
    DateTimeOffset RequestedOn,
    DateTimeOffset ExpiresOn,
    string? DecidedByName,
    DateTimeOffset? DecidedOn,
    string? DecisionNote,
    IReadOnlyList<string> AvailableActions);
