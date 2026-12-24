using Matrimony.Branch.BusinessLogicServices.Mappers;
using Matrimony.Branch.DTOs.Requests;
using Matrimony.Branch.Domain.Entities;
using Matrimony.Branch.Domain.Repositories;
using Matrimony.Branch.Domain.Rules;
using Matrimony.Branch.Domain.Values;
using Matrimony.SharedKernel.Branches;
using Matrimony.SharedKernel.Matchmaking;

namespace Matrimony.Branch.BusinessLogicServices.Helpers;

public sealed class BranchWriter(BranchAccess access, IBureauBranchRepository branches, IBranchCalendarRepository calendars, BranchStatusChanger statuses, BranchRecorder recorder)
{
    public async Task<BureauBranch> PrepareNewAsync(Guid staffUserId, CreateBranchRequest request, CancellationToken cancellationToken)
    {
        var tenantId = await access.RequireTenantAsync(staffUserId, request.TenantId, cancellationToken);
        await statuses.EnsureBureauIsActiveAsync(tenantId, cancellationToken);
        var branch = BureauBranch.Draft(tenantId, BranchDetailsRules.RequireCode(request.Code), request.MapToDetails());
        if (await branches.IsCodeTakenAsync(tenantId, branch.Code, cancellationToken)) throw BranchErrors.CodeTaken();
        return Add(branch, recorder.For(staffUserId));
    }

    public async Task PrepareDetailsAsync(Guid staffUserId, Guid branchId, UpdateBranchRequest request, CancellationToken cancellationToken)
    {
        var branch = await access.RequireAsync(staffUserId, branchId, BranchPermissions.Update, cancellationToken);
        branch.EnsureRevision(request.ExpectedRevision);
        branch.ChangeDetails(request.MapToDetails());
        await statuses.EnsureOneHeadOfficeAsync(branch, cancellationToken);
        recorder.Record(branch, BranchHistoryActions.DetailsChanged, recorder.For(staffUserId));
    }

    public async Task PrepareHoursAsync(Guid staffUserId, Guid branchId, SaveHoursRequest request, CancellationToken cancellationToken)
    {
        var branch = await access.RequireAsync(staffUserId, branchId, BranchPermissions.Update, cancellationToken);
        branch.EnsureRevision(request.ExpectedRevision);
        branch.MarkHoursChanged();
        await calendars.ReplaceAsync(branch.Id, OpeningCalendarRules.Require(request.MapToCalendar()), cancellationToken);
        recorder.Record(branch, BranchHistoryActions.HoursChanged, recorder.For(staffUserId));
    }

    private BureauBranch Add(BureauBranch branch, BranchChange change)
    {
        branches.Add(branch);
        recorder.Record(branch, BranchHistoryActions.Created, change);
        recorder.Raise(BranchEventTypes.BranchCreated, branch, change);
        return branch;
    }
}
