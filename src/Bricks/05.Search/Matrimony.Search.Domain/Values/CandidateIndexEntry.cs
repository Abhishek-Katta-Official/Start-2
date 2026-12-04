namespace Matrimony.Search.Domain.Values;

public sealed record CandidateIndexEntry(
    Guid ProfileId,
    string ProfileNumber,
    string ProfileStatus,
    string? MemberStatus,
    Guid? TenantId,
    Guid? BranchId,
    string DisplayName,
    string Initials,
    CandidateFacts Facts,
    int SourceVersion,
    DateTimeOffset JoinedOn,
    DateTimeOffset ProfileUpdatedOn);
