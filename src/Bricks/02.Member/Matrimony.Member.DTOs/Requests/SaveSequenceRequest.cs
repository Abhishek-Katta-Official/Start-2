namespace Matrimony.Member.DTOs.Requests;

public sealed record SaveSequenceRequest(Guid? TenantId, Guid? BranchId, string Prefix, int NumberLength, string ResetPeriod, bool IsActive);
