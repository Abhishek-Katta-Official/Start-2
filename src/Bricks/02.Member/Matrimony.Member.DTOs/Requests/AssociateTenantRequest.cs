namespace Matrimony.Member.DTOs.Requests;

public sealed record AssociateTenantRequest(Guid TenantId, bool IsPrimary, string? ExternalMemberReference, Guid? BranchId);
