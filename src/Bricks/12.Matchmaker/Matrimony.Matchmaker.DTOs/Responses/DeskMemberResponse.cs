namespace Matrimony.Matchmaker.DTOs.Responses;

public sealed record DeskMemberResponse(
    Guid MemberUserId,
    string DisplayName,
    Guid MatchmakerId,
    string MatchmakerName,
    DateTimeOffset AssignedOn,
    IReadOnlyList<string> AllowedActions,
    DateTimeOffset? PermissionExpiresOn,
    int OpenProposalCount,
    DateTimeOffset? ChangeRequestedOn,
    string? ChangeRequestReason);
