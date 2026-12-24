using Matrimony.Matchmaker.BusinessLogicServices.Helpers;
using Matrimony.Matchmaker.BusinessLogicServices.Interfaces;
using Matrimony.Matchmaker.BusinessLogicServices.Mappers;
using Matrimony.Matchmaker.DTOs.Requests;
using Matrimony.Matchmaker.DTOs.Responses;
using Matrimony.Matchmaker.Domain.Entities;
using Matrimony.Matchmaker.Domain.Repositories;
using Matrimony.Matchmaker.Domain.Rules;
using Matrimony.Matchmaker.Domain.Values;

namespace Matrimony.Matchmaker.BusinessLogicServices.Services;

public sealed class MatchmakerDeskService(DeskAccess access, DeskAssigner assigner, DeskMemberLister lister, IMatchmakerAssignmentRepository assignments, DelegationWriter delegations, ProposalWriter proposals, MatchmakerMemberFileReader files) : IMatchmakerDeskService
{
    public const string MineScope = "mine";
    public const string AllScope = "all";

    public async Task<IReadOnlyList<DeskMemberResponse>> ListAsync(Guid staffUserId, string? scope, CancellationToken cancellationToken) =>
        await lister.MapAsync(scope switch
        {
            null or MineScope => await ListMineAsync(staffUserId, cancellationToken),
            AllScope => await ListAllAsync(staffUserId, cancellationToken),
            _ => throw MatchmakerErrors.Invalid("scope_unknown", "Use the scope mine or all.")
        }, staffUserId, cancellationToken);

    public async Task<DeskMemberDetailResponse> OpenAsync(MatchmakerServiceActor staff, CancellationToken cancellationToken)
    {
        var desk = await access.OpenAsync(staff, cancellationToken);
        return (await files.ReadAsync(staff.MemberUserId, desk.Assignment.TenantId, cancellationToken)).MapToDeskDetail(desk);
    }

    public async Task<DeskMemberDetailResponse> RecordPermissionAsync(MatchmakerServiceActor staff, RecordPermissionRequest request, CancellationToken cancellationToken)
    {
        await access.EnsureServingAsync(staff, MatchmakerPermissions.DelegationRecord, cancellationToken);
        await delegations.RecordAsync(staff, request.MapToGrant(staff.UserId), cancellationToken);
        return await OpenAsync(staff, cancellationToken);
    }

    public async Task<DeskMemberDetailResponse> WithdrawPermissionAsync(MatchmakerServiceActor staff, CancellationToken cancellationToken)
    {
        await access.EnsureCanWithdrawAsync(staff, cancellationToken);
        await delegations.WithdrawAsync(staff, isMemberSide: false, cancellationToken);
        return await OpenAsync(staff, cancellationToken);
    }

    public async Task<DeskMemberDetailResponse> ProposeAsync(MatchmakerServiceActor staff, ProposeCandidateRequest request, CancellationToken cancellationToken)
    {
        await access.EnsureServingAsync(staff, MatchmakerPermissions.ProposalCreate, cancellationToken);
        await proposals.PresentAsync(staff, request.MapToDraft(), cancellationToken);
        return await OpenAsync(staff, cancellationToken);
    }

    public async Task<DeskMemberDetailResponse> WithdrawProposalAsync(MatchmakerServiceActor staff, Guid proposalId, CancellationToken cancellationToken)
    {
        await access.EnsureServingAsync(staff, MatchmakerPermissions.ProposalCreate, cancellationToken);
        await proposals.WithdrawAsync(staff, proposalId, cancellationToken);
        return await OpenAsync(staff, cancellationToken);
    }

    public async Task<DeskMemberDetailResponse> AssignAsync(MatchmakerServiceActor staff, AssignMatchmakerRequest request, CancellationToken cancellationToken)
    {
        await assigner.AssignAsync(staff, request, cancellationToken);
        return await OpenAsync(staff, cancellationToken);
    }

    private async Task<IReadOnlyList<MatchmakerAssignment>> ListMineAsync(Guid staffUserId, CancellationToken cancellationToken)
    {
        await access.EnsurePermissionAsync(staffUserId, MatchmakerPermissions.WorkspaceView, cancellationToken);
        return await assignments.ListActiveByMatchmakerUserAsync(staffUserId, cancellationToken);
    }

    private async Task<IReadOnlyList<MatchmakerAssignment>> ListAllAsync(Guid staffUserId, CancellationToken cancellationToken)
    {
        await access.EnsurePermissionAsync(staffUserId, MatchmakerPermissions.AssignmentView, cancellationToken);
        return await assignments.ListActiveInScopeAsync(await access.ReadScopeAsync(staffUserId, cancellationToken), cancellationToken);
    }
}
