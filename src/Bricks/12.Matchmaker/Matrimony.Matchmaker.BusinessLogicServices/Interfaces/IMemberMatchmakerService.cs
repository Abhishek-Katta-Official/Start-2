using Matrimony.Matchmaker.DTOs.Requests;
using Matrimony.Matchmaker.DTOs.Responses;
using Matrimony.Matchmaker.Domain.Values;

namespace Matrimony.Matchmaker.BusinessLogicServices.Interfaces;

public interface IMemberMatchmakerService
{
    Task<MatchmakerServiceResponse> OpenAsync(MatchmakerServiceActor actor, CancellationToken cancellationToken);

    Task<MatchmakerServiceResponse> GrantPermissionAsync(MatchmakerServiceActor actor, GrantPermissionRequest request, CancellationToken cancellationToken);

    Task<MatchmakerServiceResponse> WithdrawPermissionAsync(MatchmakerServiceActor actor, CancellationToken cancellationToken);

    Task<MatchmakerServiceResponse> AskForChangeAsync(MatchmakerServiceActor actor, AskForChangeRequest request, CancellationToken cancellationToken);

    Task<MatchmakerServiceResponse> AnswerProposalAsync(MatchmakerServiceActor actor, Guid proposalId, AnswerProposalRequest request, CancellationToken cancellationToken);
}
