using Matrimony.Matchmaker.DTOs.Requests;
using Matrimony.Matchmaker.Domain.Entities;
using Matrimony.Matchmaker.Domain.Enums;
using Matrimony.Matchmaker.Domain.Repositories;
using Matrimony.Matchmaker.Domain.Rules;
using Matrimony.Matchmaker.Domain.Values;

namespace Matrimony.Matchmaker.BusinessLogicServices.Helpers;

public sealed class MatchmakerRecordWriter(DeskAccess access, IMatchmakerStaffRepository staff, IMatchmakerAssignmentRepository assignments, MatchmakerCandidateGuard candidates, MatchmakerRecorder recorder)
{
    public async Task PrepareNewAsync(Guid staffUserId, CreateMatchmakerRequest request, CancellationToken cancellationToken)
    {
        await access.EnsurePermissionAsync(staffUserId, MatchmakerPermissions.RecordManage, cancellationToken);
        var details = MatchmakerRecordRules.Require(request.DisplayName, request.Languages, request.YearsOfExperience);
        var tenantId = await candidates.RequireTenantAsync(request.BranchId, request.UserId, cancellationToken);
        var matchmaker = Hire(tenantId, request, details);
        await access.EnsureCoversAsync(staffUserId, matchmaker, cancellationToken);
        recorder.RecordAbout(staff.Add(matchmaker), MatchmakerActivityActions.RecordAdded, null, staffUserId);
    }

    public async Task PrepareDetailsAsync(Guid staffUserId, Guid matchmakerId, UpdateMatchmakerRequest request, CancellationToken cancellationToken)
    {
        await access.EnsurePermissionAsync(staffUserId, MatchmakerPermissions.RecordManage, cancellationToken);
        var matchmaker = await RequireCoveredAsync(staffUserId, matchmakerId, cancellationToken);
        matchmaker.EnsureRevision(request.ExpectedRevision);
        matchmaker.Describe(MatchmakerRecordRules.Require(request.DisplayName, request.Languages, request.YearsOfExperience));
        recorder.RecordAbout(matchmaker, MatchmakerActivityActions.RecordChanged, null, staffUserId);
    }

    public async Task PrepareStatusAsync(Guid staffUserId, Guid matchmakerId, MatchmakerAction action, ChangeMatchmakerStatusRequest request, CancellationToken cancellationToken)
    {
        await access.EnsurePermissionAsync(staffUserId, MatchmakerPermissions.RecordManage, cancellationToken);
        var matchmaker = await RequireCoveredAsync(staffUserId, matchmakerId, cancellationToken);
        matchmaker.EnsureRevision(request.ExpectedRevision);
        await ApplyAsync(matchmaker, action, cancellationToken);
        recorder.RecordAbout(matchmaker, MatchmakerRecordRules.DescribeActivity(action), ReadReason(action, request.Reason), staffUserId);
    }

    public async Task<MatchmakerStaff> RequireCoveredAsync(Guid staffUserId, Guid matchmakerId, CancellationToken cancellationToken)
    {
        var matchmaker = await staff.FindInAnyTenantAsync(matchmakerId, cancellationToken) ?? throw MatchmakerErrors.RecordNotFound();
        await access.EnsureCoversAsync(staffUserId, matchmaker, cancellationToken);
        return matchmaker;
    }

    private static MatchmakerStaff Hire(Guid tenantId, CreateMatchmakerRequest request, MatchmakerDetails details)
    {
        var matchmaker = MatchmakerStaff.Hire(tenantId, request.BranchId, request.UserId, details.DisplayName);
        matchmaker.Describe(details);
        matchmaker.ChangeCapacity(request.CapacityLimit);
        return matchmaker;
    }

    private static string? ReadReason(MatchmakerAction action, string? reason) =>
        action == MatchmakerAction.Resume ? MatchmakerText.ReadNote(reason) : MatchmakerText.RequireReason(reason, MatchmakerText.ShortMinimum);

    private async Task ApplyAsync(MatchmakerStaff matchmaker, MatchmakerAction action, CancellationToken cancellationToken)
    {
        if (action == MatchmakerAction.Archive) await EnsureNoMembersAsync(matchmaker.Id, cancellationToken);
        matchmaker.Apply(action);
    }

    private async Task EnsureNoMembersAsync(Guid matchmakerId, CancellationToken cancellationToken)
    {
        var count = await assignments.CountActiveAsync(matchmakerId, cancellationToken);
        if (count > 0) throw MatchmakerErrors.MembersOpen(count);
    }
}
