using Matrimony.Matchmaker.DTOs.Responses;
using Matrimony.Matchmaker.Domain.Rules;

namespace Matrimony.Matchmaker.BusinessLogicServices.Mappers;

public static class MatchmakerOptionMapper
{
    public static IReadOnlyList<MatchmakerActionOptionResponse> MapToActionOptions() =>
        DelegatedActionCatalogue.All.Select(action => new MatchmakerActionOptionResponse(action.Code, action.Title, action.Description)).ToList();

    public static IReadOnlyList<MatchmakerAnswerReasonResponse> MapToAnswerReasons() =>
        ProposalAnswerReasons.All.Select(reason => new MatchmakerAnswerReasonResponse(reason.Code, reason.Title)).ToList();
}
