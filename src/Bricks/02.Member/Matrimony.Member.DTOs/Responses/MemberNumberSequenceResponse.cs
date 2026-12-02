namespace Matrimony.Member.DTOs.Responses;

public sealed record MemberNumberSequenceResponse(Guid Id, Guid? TenantId, Guid? BranchId, string Prefix, long CurrentValue, int NumberLength, string ResetPeriod, DateTimeOffset? LastResetOn, bool IsActive, string NextNumberExample);
