using Matrimony.Member.Domain.Enums;
using Matrimony.SharedKernel.Authorization;

namespace Matrimony.Member.Domain.Queries;

public sealed record MemberSearchCriteria(
    StaffScope Scope,
    string? Text,
    MemberType? MemberType,
    MemberAccountStatus? Status,
    DateTimeOffset? RegisteredFrom,
    DateTimeOffset? RegisteredTo,
    RegistrationChannel? Channel,
    string? SourceCode,
    Guid? TenantId,
    Guid? BranchId,
    Guid? PrimaryManagerUserId,
    string? TagCode,
    bool IncludeTestRecords,
    string SortBy,
    bool Descending,
    int Page,
    int PageSize);
