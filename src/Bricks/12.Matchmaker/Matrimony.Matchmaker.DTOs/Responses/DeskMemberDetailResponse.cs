namespace Matrimony.Matchmaker.DTOs.Responses;

public sealed record DeskMemberDetailResponse(
    DeskMemberResponse Member,
    bool IsMine,
    bool CanRecordPermission,
    MatchmakerPermissionResponse? Permission,
    IReadOnlyList<MatchmakerActionOptionResponse> Actions,
    IReadOnlyList<int> DayOptions,
    IReadOnlyList<MatchmakerProposalResponse> Proposals,
    IReadOnlyList<MatchmakerActivityResponse> Activity,
    IReadOnlyList<MatchmakerAssignmentResponse> PastAssignments);
