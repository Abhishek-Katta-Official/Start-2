using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;

namespace Matrimony.Member.Domain.Values;

public sealed record RegistrationPlan(
    Guid MemberUserId,
    RegistrationKind Kind,
    RegistrationChannel Channel,
    MemberSource Source,
    ProfileFor ProfileFor,
    Guid? ManagerUserId,
    ManagerRelationship ManagerRelationship,
    ManagerFlags ManagerFlags,
    Guid? TenantId,
    Guid? BranchId,
    string? ExternalReference,
    string? RegistrationReference,
    Guid? ReferralMemberId,
    IReadOnlyList<ConsentDecision> Consents,
    IReadOnlyDictionary<string, string>? Metadata,
    string? IdempotencyKey,
    bool IsTestRecord);
