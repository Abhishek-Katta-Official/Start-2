namespace Matrimony.Member.DTOs.Responses;

public sealed record MemberAccountResponse(
    Guid Id,
    Guid UserId,
    Guid PublicId,
    string MemberNumber,
    string MemberType,
    string ProfileFor,
    string CreationMode,
    string MatchmakingPath,
    Guid? BranchId,
    Guid? MatchmakerId,
    string Status,
    DateTimeOffset RegisteredOn,
    DateTimeOffset? ActivatedOn,
    DateTimeOffset? SuspendedOn,
    DateTimeOffset? ClosedOn,
    string? ClosureReasonCode,
    bool IsTestRecord,
    Guid? MergedIntoMemberId,
    DateTimeOffset CreatedOn);
