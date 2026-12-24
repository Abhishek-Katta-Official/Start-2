using Matrimony.Matchmaker.BusinessLogicServices.Helpers;
using Matrimony.Matchmaker.BusinessLogicServices.Interfaces;
using Matrimony.Matchmaker.BusinessLogicServices.Mappers;
using Matrimony.Matchmaker.DTOs.Requests;
using Matrimony.Matchmaker.DTOs.Responses;
using Matrimony.Matchmaker.Domain.Rules;
using Matrimony.Matchmaker.Domain.Values;

namespace Matrimony.Matchmaker.BusinessLogicServices.Services;

public sealed class MemberMatchmakerService(MemberServiceGuard guard, DelegationWriter delegations, ProposalWriter proposals, ChangeRequestWriter changes, MatchmakerMemberFileReader files) : IMemberMatchmakerService
{
    public async Task<MatchmakerServiceResponse> OpenAsync(MatchmakerServiceActor actor, CancellationToken cancellationToken)
    {
        await guard.EnsureAsync(actor, cancellationToken);
        return await ReadAsync(actor, cancellationToken);
    }

    public async Task<MatchmakerServiceResponse> GrantPermissionAsync(MatchmakerServiceActor actor, GrantPermissionRequest request, CancellationToken cancellationToken)
    {
        await guard.EnsureAsync(actor, cancellationToken);
        await delegations.GrantAsync(actor, request.MapToGrant(actor.UserId), cancellationToken);
        return await ReadAsync(actor, cancellationToken);
    }

    public async Task<MatchmakerServiceResponse> WithdrawPermissionAsync(MatchmakerServiceActor actor, CancellationToken cancellationToken)
    {
        await guard.EnsureAsync(actor, cancellationToken);
        await delegations.WithdrawAsync(actor, isMemberSide: true, cancellationToken);
        return await ReadAsync(actor, cancellationToken);
    }

    public async Task<MatchmakerServiceResponse> AskForChangeAsync(MatchmakerServiceActor actor, AskForChangeRequest request, CancellationToken cancellationToken)
    {
        await guard.EnsureAsync(actor, cancellationToken);
        await changes.AskAsync(actor, MatchmakerText.RequireReason(request.Reason, MatchmakerText.ShortMinimum), cancellationToken);
        return await ReadAsync(actor, cancellationToken);
    }

    public async Task<MatchmakerServiceResponse> AnswerProposalAsync(MatchmakerServiceActor actor, Guid proposalId, AnswerProposalRequest request, CancellationToken cancellationToken)
    {
        await guard.EnsureAsync(actor, cancellationToken);
        await proposals.AnswerAsync(actor, proposalId, request.MapToAnswer(actor.UserId), cancellationToken);
        return await ReadAsync(actor, cancellationToken);
    }

    private async Task<MatchmakerServiceResponse> ReadAsync(MatchmakerServiceActor actor, CancellationToken cancellationToken) =>
        (await files.ReadAsync(actor.MemberUserId, null, cancellationToken)).MapToService();
}
