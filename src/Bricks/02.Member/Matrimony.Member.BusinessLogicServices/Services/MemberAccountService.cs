using Matrimony.Member.BusinessLogicServices.Helpers;
using Matrimony.Member.BusinessLogicServices.Interfaces;
using Matrimony.Member.BusinessLogicServices.Mappers;
using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Domain.Rules;
using Matrimony.Member.Domain.Values;
using Matrimony.Member.DTOs.Requests;
using Matrimony.Member.DTOs.Responses;
using Matrimony.SharedKernel;

namespace Matrimony.Member.BusinessLogicServices.Services;

public sealed class MemberAccountService(
    IMemberAccountRepository repository,
    MemberLookup lookup,
    MemberAccessGuard guard,
    MemberDetailsReader details,
    MemberScopeResolver scopes,
    MemberCoverageFilter coverage,
    MyMembershipReader memberships,
    MemberStartFlow startFlow,
    MemberMatchmakerLink matchmakers,
    MemberChangeCommitter committer) : IMemberAccountService
{
    public async Task<MemberAccountResponse?> FindMineAsync(Guid userId, CancellationToken cancellationToken) =>
        (await repository.FindByUserAsync(userId, cancellationToken))?.MapToResponse();

    public async Task<MemberAccountResponse?> FindForStaffAsync(Guid actorUserId, Guid userId, CancellationToken cancellationToken) =>
        await repository.FindByUserAsync(userId, cancellationToken) is { } member
            ? (await guard.EnsureAsync(actorUserId, member, MemberOperation.View, cancellationToken)).Member.MapToResponse()
            : null;

    public async Task<MemberAccountResponse> StartAsync(Guid actorUserId, Guid userId, StartMemberRequest request, CancellationToken cancellationToken)
    {
        var member = await startFlow.StartAsync(actorUserId, userId, EnumReader.Read<ProfileFor>(request.ProfileFor, "Profile for"), cancellationToken);
        return await committer.CommitAsync(member.MapToResponse(), cancellationToken);
    }

    public async Task<MemberAccountResponse> ChoosePathAsync(Guid userId, ChoosePathRequest request, CancellationToken cancellationToken)
    {
        var member = await lookup.RequireByUserAsync(userId, cancellationToken);
        member.ChoosePath(EnumReader.Read<MatchmakingPath>(request.Path, "Path"));
        var response = await committer.CommitAsync(member.MapToResponse(), cancellationToken);
        await matchmakers.ReleaseWhenLeftAsync(member, cancellationToken);
        return response;
    }

    public async Task<MemberAccountResponse> AssignBureauAsync(Guid actorUserId, Guid userId, AssignBureauRequest request, CancellationToken cancellationToken)
    {
        var previous = BureauPlacement.Of(await lookup.RequireByUserAsync(userId, cancellationToken));
        var member = await startFlow.AssignBureauAsync(actorUserId, userId, request, cancellationToken);
        var response = await committer.CommitAsync(member.MapToResponse(), cancellationToken);
        await matchmakers.AssignOrRestoreAsync(actorUserId, member, previous, request);
        return response;
    }

    public async Task<MemberAccountResponse> ChangeStatusAsync(Guid actorUserId, Guid userId, ChangeMemberStatusRequest request, CancellationToken cancellationToken)
    {
        var member = await lookup.RequireByUserAsync(userId, cancellationToken);
        var target = EnumReader.Read<MemberAccountStatus>(request.Status, "Status");
        return member.Status == target ? member.MapToResponse() : await committer.CommitAsync((await startFlow.ChangeStatusAsync(actorUserId, member, target, cancellationToken)).MapToResponse(), cancellationToken);
    }

    public async Task<IReadOnlyList<MemberAccountResponse>> ListAssignedAsync(Guid actorUserId, Guid matchmakerId, CancellationToken cancellationToken)
    {
        await matchmakers.EnsureCanListAsync(actorUserId, matchmakerId, cancellationToken);
        return (await coverage.KeepCoveredAsync(actorUserId, await repository.ListByMatchmakerAsync(matchmakerId, cancellationToken), cancellationToken)).MapToResponses();
    }

    public async Task<IReadOnlyList<MemberAccountResponse>> ListAsync(Guid actorUserId, CancellationToken cancellationToken) =>
        (await repository.SearchAsync(MemberSearchMapper.MapToListAllCriteria(await scopes.ReadAsync(actorUserId, cancellationToken)), cancellationToken)).Rows.Select(row => row.Member).MapToResponses();

    public async Task<MemberAccountStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        (await repository.ListAsync(cancellationToken)).MapToStatistics().MapToResponse();

    public async Task<MemberDetailsResponse> FindDetailsAsync(Guid actorUserId, Guid memberId, CancellationToken cancellationToken) =>
        await details.ReadAsync(await guard.RequireAsync(actorUserId, memberId, MemberOperation.View, cancellationToken), cancellationToken);

    public async Task<MemberDetailsResponse> FindByNumberAsync(Guid actorUserId, string memberNumber, CancellationToken cancellationToken) =>
        await FindDetailsAsync(actorUserId, (await lookup.RequireByNumberAsync(memberNumber, cancellationToken)).Id, cancellationToken);

    public Task<IReadOnlyList<MyMembershipResponse>> ListMyMembershipsAsync(Guid actorUserId, CancellationToken cancellationToken) =>
        memberships.ListAsync(actorUserId, cancellationToken);

    public async Task<MemberDetailsResponse> UpdateAsync(Guid actorUserId, Guid memberId, UpdateMemberRequest request, CancellationToken cancellationToken)
    {
        var guarded = await guard.RequireAsync(actorUserId, memberId, MemberOperation.Update, cancellationToken);
        ApplyUpdate(guarded, request);
        await committer.CommitAsync(cancellationToken);
        return await details.ReadAsync(guarded, cancellationToken);
    }

    public async Task<MemberSearchResponse> SearchAsync(Guid actorUserId, MemberSearchRequest request, CancellationToken cancellationToken)
    {
        var criteria = request.MapToCriteria(await scopes.ReadAsync(actorUserId, cancellationToken));
        return (await repository.SearchAsync(criteria, cancellationToken)).MapToResponse(criteria);
    }

    public MemberOptionsResponse ReadOptions() => MemberOptionsMapper.MapToOptions();

    private static void ApplyUpdate(GuardedMember guarded, UpdateMemberRequest request)
    {
        guarded.Member.EnsureOpen();
        if (EnumReader.ReadOptional<MemberType>(request.MemberType, "Member type") is { } memberType) guarded.Member.ChangeMemberType(memberType);
        if (request.IsTestRecord is { } isTestRecord) MarkTestRecord(guarded, isTestRecord);
    }

    private static void MarkTestRecord(GuardedMember guarded, bool isTestRecord)
    {
        if (!guarded.Access.PermissionCodes.Contains(MemberPermissions.ConfigManage)) throw MemberErrors.Forbidden();
        guarded.Member.MarkTestRecord(isTestRecord);
    }
}
