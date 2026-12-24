using Matrimony.Matchmaker.BusinessLogicServices.Mappers;
using Matrimony.Matchmaker.BusinessLogicServices.Helpers;
using Matrimony.Matchmaker.BusinessLogicServices.Interfaces;
using Matrimony.Matchmaker.DTOs.Requests;
using Matrimony.Matchmaker.DTOs.Responses;
using Matrimony.Matchmaker.Domain.Enums;
using Matrimony.Matchmaker.Domain.Repositories;
using Matrimony.Matchmaker.Domain.Rules;
using Matrimony.Matchmaker.Domain.Values;
using Matrimony.SharedKernel.Directory;

namespace Matrimony.Matchmaker.BusinessLogicServices.Services;

public sealed class MatchmakerRecordService(DeskAccess access, IMatchmakerStaffRepository staff, IMatchmakerAssignmentRepository assignments, IMatchmakerActivityRepository activities, IUserDisplayNameReader names, MatchmakerRecordWriter writer, MatchmakerCommitter committer) : IMatchmakerRecordService
{
    public const int HistorySize = 50;

    public async Task<IReadOnlyList<MatchmakerRecordResponse>> ListAsync(Guid staffUserId, Guid? branchId, CancellationToken cancellationToken)
    {
        await access.EnsurePermissionAsync(staffUserId, MatchmakerPermissions.AssignmentView, cancellationToken);
        var matchmakers = await staff.ListInScopeAsync(await access.ReadScopeAsync(staffUserId, cancellationToken), cancellationToken);
        var chosen = matchmakers.Where(matchmaker => branchId is null || matchmaker.BranchId == branchId).ToList();
        var caseloads = (await assignments.ListCaseloadsAsync(chosen.Select(matchmaker => matchmaker.Id).ToList(), cancellationToken)).ToDictionary(caseload => caseload.MatchmakerId);
        return chosen.Select(matchmaker => matchmaker.MapToRecord(caseloads.GetValueOrDefault(matchmaker.Id, MatchmakerCaseload.Empty(matchmaker.Id)))).ToList();
    }

    public async Task<IReadOnlyList<MatchmakerRecordHistoryResponse>> ListHistoryAsync(Guid staffUserId, Guid matchmakerId, CancellationToken cancellationToken)
    {
        await access.EnsurePermissionAsync(staffUserId, MatchmakerPermissions.AssignmentView, cancellationToken);
        await writer.RequireCoveredAsync(staffUserId, matchmakerId, cancellationToken);
        var entries = await activities.ListAboutRecordAsync(matchmakerId, HistorySize, cancellationToken);
        var actors = await names.ListDisplayNamesAsync(entries.Select(entry => entry.ActorUserId).OfType<Guid>().Distinct().ToList(), cancellationToken);
        return entries.Select(entry => entry.MapToHistory(actors)).ToList();
    }

    public async Task<IReadOnlyList<MatchmakerRecordResponse>> CreateAsync(Guid staffUserId, CreateMatchmakerRequest request, CancellationToken cancellationToken)
    {
        await committer.RunAsync(() => writer.PrepareNewAsync(staffUserId, request, cancellationToken), cancellationToken);
        return await ListAsync(staffUserId, request.BranchId, cancellationToken);
    }

    public async Task<IReadOnlyList<MatchmakerRecordResponse>> UpdateAsync(Guid staffUserId, Guid matchmakerId, UpdateMatchmakerRequest request, CancellationToken cancellationToken)
    {
        await committer.RunAsync(() => writer.PrepareDetailsAsync(staffUserId, matchmakerId, request, cancellationToken), cancellationToken);
        return await ListBesideAsync(staffUserId, matchmakerId, cancellationToken);
    }

    public async Task<IReadOnlyList<MatchmakerRecordResponse>> ChangeStatusAsync(Guid staffUserId, Guid matchmakerId, MatchmakerAction action, ChangeMatchmakerStatusRequest request, CancellationToken cancellationToken)
    {
        await committer.RunAsync(() => writer.PrepareStatusAsync(staffUserId, matchmakerId, action, request.Reason, cancellationToken), cancellationToken);
        return await ListBesideAsync(staffUserId, matchmakerId, cancellationToken);
    }

    private async Task<IReadOnlyList<MatchmakerRecordResponse>> ListBesideAsync(Guid staffUserId, Guid matchmakerId, CancellationToken cancellationToken) =>
        await ListAsync(staffUserId, (await staff.FindInAnyTenantAsync(matchmakerId, cancellationToken))?.BranchId, cancellationToken);
}
