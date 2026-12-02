using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;

namespace Matrimony.Member.Domain.Queries;

public sealed record MemberSearchRow(
    MemberAccount Member,
    RegistrationChannel? Channel,
    string? SourceCode,
    Guid? TenantId,
    Guid? BranchId,
    Guid? PrimaryManagerUserId);
