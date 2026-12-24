using Matrimony.Branch.BusinessLogicServices.Interfaces;
using Matrimony.Branch.DTOs.Requests;
using Matrimony.Branch.DTOs.Responses;
using Matrimony.Branch.Domain.Enums;
using Matrimony.Branch.Domain.Rules;
using Matrimony.Endpoints.Authorization;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Branch.Api.Controllers;

[ApiController]
[Route("api/branches/desk")]
[Authorize(Policy = AuthorizationPolicies.Staff)]
[Tags("Branch desk")]
public sealed class BranchDeskController(IBranchDeskService service) : ControllerBase
{
    [HttpGet]
    [RequirePermission(BranchPermissions.View)]
    [EndpointSummary("Lists the branches in the caller's scope, whatever their status.")]
    public Task<IReadOnlyList<BranchDeskItemResponse>> ListAsync(CancellationToken cancellationToken) =>
        service.ListAsync(User.ReadUserId(), cancellationToken);

    [HttpGet("{branchId:guid}")]
    [RequirePermission(BranchPermissions.View)]
    [EndpointSummary("Opens a branch: record, hours, people, open work and history.")]
    public Task<BranchDeskDetailResponse> OpenAsync(Guid branchId, CancellationToken cancellationToken) =>
        service.OpenAsync(User.ReadUserId(), branchId, cancellationToken);

    [HttpPost]
    [RequirePermission(BranchPermissions.Create)]
    [EndpointSummary("Adds a branch as a draft.")]
    public Task<BranchDeskDetailResponse> CreateAsync(CreateBranchRequest request, CancellationToken cancellationToken) =>
        service.CreateAsync(User.ReadUserId(), request, cancellationToken);

    [HttpPut("{branchId:guid}")]
    [RequirePermission(BranchPermissions.Update)]
    [EndpointSummary("Changes the details of a branch.")]
    public Task<BranchDeskDetailResponse> UpdateAsync(Guid branchId, UpdateBranchRequest request, CancellationToken cancellationToken) =>
        service.UpdateAsync(User.ReadUserId(), branchId, request, cancellationToken);

    [HttpPut("{branchId:guid}/hours")]
    [RequirePermission(BranchPermissions.Update)]
    [EndpointSummary("Replaces the opening hours and closed dates of a branch.")]
    public Task<BranchDeskDetailResponse> SaveHoursAsync(Guid branchId, SaveHoursRequest request, CancellationToken cancellationToken) =>
        service.SaveHoursAsync(User.ReadUserId(), branchId, request, cancellationToken);

    [HttpPost("{branchId:guid}/activate")]
    [RequirePermission(BranchPermissions.Activate)]
    [EndpointSummary("Opens a branch for members.")]
    public Task<BranchDeskDetailResponse> ActivateAsync(Guid branchId, ChangeBranchStatusRequest request, CancellationToken cancellationToken) =>
        service.ChangeStatusAsync(User.ReadUserId(), branchId, BranchAction.Activate, request, cancellationToken);

    [HttpPost("{branchId:guid}/suspend")]
    [RequirePermission(BranchPermissions.Suspend)]
    [EndpointSummary("Suspends a branch, so no member can choose it.")]
    public Task<BranchDeskDetailResponse> SuspendAsync(Guid branchId, ChangeBranchStatusRequest request, CancellationToken cancellationToken) =>
        service.ChangeStatusAsync(User.ReadUserId(), branchId, BranchAction.Suspend, request, cancellationToken);

    [HttpPost("{branchId:guid}/close")]
    [RequirePermission(BranchPermissions.Close)]
    [EndpointSummary("Closes a branch that has no members, matchmakers, staff or open moves.")]
    public Task<BranchDeskDetailResponse> CloseAsync(Guid branchId, ChangeBranchStatusRequest request, CancellationToken cancellationToken) =>
        service.ChangeStatusAsync(User.ReadUserId(), branchId, BranchAction.Close, request, cancellationToken);
}
