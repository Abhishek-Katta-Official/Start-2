using Matrimony.Branch.BusinessLogicServices.Helpers;
using Matrimony.Branch.BusinessLogicServices.Interfaces;
using Matrimony.Branch.BusinessLogicServices.Mappers;
using Matrimony.Branch.DTOs.Requests;
using Matrimony.Branch.DTOs.Responses;
using Matrimony.Branch.Domain.Enums;
using Matrimony.Branch.Domain.Repositories;
using Matrimony.Branch.Domain.Rules;
using Matrimony.Branch.Domain.Values;
using Matrimony.SharedKernel.Matchmaking;

namespace Matrimony.Branch.BusinessLogicServices.Services;

public sealed class BranchDeskService(BranchAccess access, IBureauBranchRepository branches, BranchCalendarReader calendars, BranchWorkReader work, BranchFileReader files, BranchWriter writer, BranchStatusChanger statuses, BranchCommitter committer) : IBranchDeskService
{
    public async Task<IReadOnlyList<BranchDeskItemResponse>> ListAsync(Guid staffUserId, CancellationToken cancellationToken)
    {
        await access.EnsurePermissionAsync(staffUserId, BranchPermissions.View, cancellationToken);
        var visible = await branches.ListInScopeAsync(BranchScopeFilter.From(await access.ReadScopeAsync(staffUserId, cancellationToken)), cancellationToken);
        var openings = await calendars.ReadAsync(visible, cancellationToken);
        var counts = await work.CountAsync(visible.Select(branch => branch.Id).ToList(), cancellationToken);
        return visible.Select(branch => branch.MapToItem(openings[branch.Id], counts)).ToList();
    }

    public async Task<BranchDeskDetailResponse> OpenAsync(Guid staffUserId, Guid branchId, CancellationToken cancellationToken)
    {
        var branch = await access.RequireAsync(staffUserId, branchId, BranchPermissions.View, cancellationToken);
        return (await files.ReadAsync(branch, cancellationToken)).MapToDetail(await access.ReadRightsAsync(staffUserId, branch, cancellationToken));
    }

    public async Task<BranchDeskDetailResponse> CreateAsync(Guid staffUserId, CreateBranchRequest request, CancellationToken cancellationToken)
    {
        var branchId = Guid.Empty;
        await committer.RunAsync(async () => branchId = (await writer.PrepareNewAsync(staffUserId, request, cancellationToken)).Id, cancellationToken);
        return await OpenAsync(staffUserId, branchId, cancellationToken);
    }

    public async Task<BranchDeskDetailResponse> UpdateAsync(Guid staffUserId, Guid branchId, UpdateBranchRequest request, CancellationToken cancellationToken)
    {
        await committer.RunAsync(() => writer.PrepareDetailsAsync(staffUserId, branchId, request, cancellationToken), cancellationToken);
        return await OpenAsync(staffUserId, branchId, cancellationToken);
    }

    public async Task<BranchDeskDetailResponse> SaveHoursAsync(Guid staffUserId, Guid branchId, SaveHoursRequest request, CancellationToken cancellationToken)
    {
        await committer.RunAsync(() => writer.PrepareHoursAsync(staffUserId, branchId, request, cancellationToken), cancellationToken);
        return await OpenAsync(staffUserId, branchId, cancellationToken);
    }

    public async Task<BranchDeskDetailResponse> ChangeStatusAsync(Guid staffUserId, Guid branchId, BranchAction action, ChangeBranchStatusRequest request, CancellationToken cancellationToken)
    {
        await committer.RunAsync(() => statuses.PrepareAsync(staffUserId, branchId, action, request, cancellationToken), cancellationToken);
        return await OpenAsync(staffUserId, branchId, cancellationToken);
    }
}
