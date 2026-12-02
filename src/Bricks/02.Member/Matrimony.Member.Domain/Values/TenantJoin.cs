using Matrimony.Member.Domain.Enums;

namespace Matrimony.Member.Domain.Values;

public sealed record TenantJoin(Guid TenantId, Guid? BranchId, string? ExternalReference, bool IsPrimary, BranchAssignmentReason Reason);
