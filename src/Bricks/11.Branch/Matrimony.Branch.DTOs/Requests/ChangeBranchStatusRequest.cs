namespace Matrimony.Branch.DTOs.Requests;

public sealed record ChangeBranchStatusRequest(string? Reason, int? ExpectedRevision);
