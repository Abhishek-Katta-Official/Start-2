namespace Matrimony.Member.DTOs.Responses;

public sealed record MemberAccountResponse(
    Guid Id,
    Guid UserId,
    string ProfileFor,
    string CreationMode,
    string MatchmakingPath,
    Guid? BranchId,
    Guid? MatchmakerId,
    string Status,
    DateTimeOffset CreatedOn);
