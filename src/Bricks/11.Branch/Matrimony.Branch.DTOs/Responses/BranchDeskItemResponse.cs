namespace Matrimony.Branch.DTOs.Responses;

public sealed record BranchDeskItemResponse(Guid Id, Guid TenantId, string Code, string Name, string Kind, string City, string Status, BranchOpeningResponse Opening, IReadOnlyList<BranchWorkResponse> Work);
