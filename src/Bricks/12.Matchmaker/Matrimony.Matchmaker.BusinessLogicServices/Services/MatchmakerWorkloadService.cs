using Matrimony.Matchmaker.BusinessLogicServices.Helpers;
using Matrimony.Matchmaker.BusinessLogicServices.Interfaces;
using Matrimony.Matchmaker.BusinessLogicServices.Mappers;
using Matrimony.Matchmaker.DTOs.Requests;
using Matrimony.Matchmaker.DTOs.Responses;
using Matrimony.Matchmaker.Domain.Repositories;
using Matrimony.Matchmaker.Domain.Rules;
using Matrimony.Matchmaker.Domain.Values;

namespace Matrimony.Matchmaker.BusinessLogicServices.Services;

public sealed class MatchmakerWorkloadService(DeskAccess access, IMatchmakerStaffRepository staff, IMatchmakerAssignmentRepository assignments, MatchmakerRecorder recorder, MatchmakerCommitter committer) : IMatchmakerWorkloadService
{
    public async Task<IReadOnlyList<MatchmakerWorkloadResponse>> ListAsync(Guid staffUserId, CancellationToken cancellationToken)
    {
        await access.EnsurePermissionAsync(staffUserId, MatchmakerPermissions.AssignmentView, cancellationToken);
        return await ReadAsync(staffUserId, cancellationToken);
    }

    public async Task<IReadOnlyList<MatchmakerWorkloadResponse>> ChangeCapacityAsync(Guid staffUserId, Guid matchmakerId, ChangeCapacityRequest request, CancellationToken cancellationToken)
    {
        await access.EnsurePermissionAsync(staffUserId, MatchmakerPermissions.CapacityManage, cancellationToken);
        await committer.RunAsync(() => PrepareAsync(staffUserId, matchmakerId, request.CapacityLimit, cancellationToken), cancellationToken);
        return await ReadAsync(staffUserId, cancellationToken);
    }

    private async Task PrepareAsync(Guid staffUserId, Guid matchmakerId, int limit, CancellationToken cancellationToken)
    {
        var matchmaker = await staff.FindInAnyTenantAsync(matchmakerId, cancellationToken) ?? throw MatchmakerErrors.NotFound();
        await access.EnsureCoversAsync(staffUserId, matchmaker, cancellationToken);
        var earlierLimit = matchmaker.CapacityLimit;
        matchmaker.ChangeCapacity(limit);
        if (limit != earlierLimit) recorder.RecordCapacity(matchmaker, earlierLimit, staffUserId);
    }

    private async Task<IReadOnlyList<MatchmakerWorkloadResponse>> ReadAsync(Guid staffUserId, CancellationToken cancellationToken)
    {
        var matchmakers = await staff.ListInScopeAsync(await access.ReadScopeAsync(staffUserId, cancellationToken), cancellationToken);
        var caseloads = (await assignments.ListCaseloadsAsync(matchmakers.Select(matchmaker => matchmaker.Id).ToList(), cancellationToken)).ToDictionary(caseload => caseload.MatchmakerId);
        return matchmakers.Where(matchmaker => matchmaker.IsActive || caseloads.ContainsKey(matchmaker.Id)).Select(matchmaker => matchmaker.MapToWorkload(caseloads.GetValueOrDefault(matchmaker.Id, MatchmakerCaseload.Empty(matchmaker.Id)))).ToList();
    }
}
