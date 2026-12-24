using Matrimony.Matchmaker.DTOs.Requests;
using Matrimony.Matchmaker.DTOs.Responses;
using Matrimony.Matchmaker.Domain.Values;

namespace Matrimony.Matchmaker.BusinessLogicServices.Interfaces;

public interface IMatchmakerDeskService
{
    Task<IReadOnlyList<DeskMemberResponse>> ListAsync(Guid staffUserId, string? scope, CancellationToken cancellationToken);

    Task<DeskMemberDetailResponse> OpenAsync(MatchmakerServiceActor staff, CancellationToken cancellationToken);

    Task<DeskMemberDetailResponse> RecordPermissionAsync(MatchmakerServiceActor staff, RecordPermissionRequest request, CancellationToken cancellationToken);

    Task<DeskMemberDetailResponse> WithdrawPermissionAsync(MatchmakerServiceActor staff, CancellationToken cancellationToken);

    Task<DeskMemberDetailResponse> ProposeAsync(MatchmakerServiceActor staff, ProposeCandidateRequest request, CancellationToken cancellationToken);

    Task<DeskMemberDetailResponse> WithdrawProposalAsync(MatchmakerServiceActor staff, Guid proposalId, CancellationToken cancellationToken);

    Task<DeskMemberDetailResponse> AssignAsync(MatchmakerServiceActor staff, AssignMatchmakerRequest request, CancellationToken cancellationToken);
}
