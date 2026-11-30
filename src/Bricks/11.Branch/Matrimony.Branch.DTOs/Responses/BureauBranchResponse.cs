namespace Matrimony.Branch.DTOs.Responses;

public sealed record BureauBranchResponse(Guid Id, string Status, DateTimeOffset CreatedOn);
