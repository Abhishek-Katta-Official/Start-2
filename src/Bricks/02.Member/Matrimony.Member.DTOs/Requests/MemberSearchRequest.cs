namespace Matrimony.Member.DTOs.Requests;

public sealed record MemberSearchRequest(
    string? Text,
    string? MemberType,
    string? Status,
    DateTimeOffset? RegisteredFrom,
    DateTimeOffset? RegisteredTo,
    string? Channel,
    string? SourceCode,
    Guid? TenantId,
    Guid? BranchId,
    Guid? PrimaryManagerUserId,
    string? TagCode,
    bool? IncludeTestRecords,
    string? SortBy,
    bool? Descending,
    int? Page,
    int? PageSize);
