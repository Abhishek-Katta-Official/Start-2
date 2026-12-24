namespace Matrimony.Matchmaker.DTOs.Responses;

public sealed record MatchmakerServiceResponse(
    MatchmakerAssignmentResponse? Assignment,
    MatchmakerPermissionResponse? Permission,
    IReadOnlyList<MatchmakerActionOptionResponse> Actions,
    IReadOnlyList<int> DayOptions,
    IReadOnlyList<MatchmakerAnswerReasonResponse> AnswerReasons,
    IReadOnlyList<MatchmakerProposalResponse> Proposals,
    IReadOnlyList<MatchmakerActivityResponse> Activity,
    IReadOnlyList<MatchmakerAssignmentResponse> PastAssignments);
