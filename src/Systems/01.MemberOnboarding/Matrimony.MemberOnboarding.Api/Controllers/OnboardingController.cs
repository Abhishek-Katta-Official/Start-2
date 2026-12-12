using Matrimony.Endpoints.Authorization;
using Matrimony.Endpoints;
using Matrimony.MemberOnboarding.BusinessLogicServices.Interfaces;
using Matrimony.MemberOnboarding.DTOs.Requests;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.MemberOnboarding.Api.Controllers;

[ApiController]
[Route("api/onboarding")]
[Tags("Member Onboarding System")]
public sealed class OnboardingController(IOnboardingService service) : ControllerBase
{
    [HttpGet("me")]
    [Authorize(Policy = AuthorizationPolicies.SignedIn)]
    public Task<IResult> FindAsync(CancellationToken cancellationToken) =>
        service.FindAsync(User.ReadUserId(), cancellationToken).ToOkOrNotFoundAsync();

    [HttpPost("me/start")]
    [Authorize(Policy = AuthorizationPolicies.SignedIn)]
    public Task<IResult> StartAsync(StartOnboardingRequest request, CancellationToken cancellationToken) =>
        service.StartAsync(User.ReadUserId(), User.ReadUserId(), request, cancellationToken).ToOkAsync();

    [HttpPost("me/submit")]
    [Authorize(Policy = AuthorizationPolicies.SignedIn)]
    public Task<IResult> SubmitAsync(CancellationToken cancellationToken) =>
        service.SubmitAsync(User.ReadUserId(), User.ReadUserId(), false, cancellationToken).ToOkAsync();

    [HttpGet("cases")]
    [RequirePermission(OnboardingPermissions.View)]
    public Task<IResult> ListAsync(string? status, CancellationToken cancellationToken) =>
        service.ListAsync(User.ReadUserId(), status, cancellationToken).ToOkAsync();

    [HttpGet("members/{memberUserId:guid}")]
    [RequirePermissionOrMemberAccess(OnboardingPermissions.Manage, SharedKernel.Members.MemberAccessArea.Profile)]
    public Task<IResult> FindOnboardingMembersAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        service.FindAsync(memberUserId, cancellationToken).ToOkOrNotFoundAsync();

    [HttpPost("members/{memberUserId:guid}/start")]
    [RequirePermissionOrMemberAccess(OnboardingPermissions.Manage, SharedKernel.Members.MemberAccessArea.Profile)]
    public Task<IResult> StartMembersStartAsync(Guid memberUserId, StartOnboardingRequest request, CancellationToken cancellationToken) =>
        service.StartAsync(memberUserId, User.ReadUserId(), request, cancellationToken).ToOkAsync();

    [HttpPost("members/{memberUserId:guid}/submit")]
    [RequirePermissionOrMemberAccess(OnboardingPermissions.Manage, SharedKernel.Members.MemberAccessArea.Profile)]
    public Task<IResult> SubmitMembersSubmitAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        service.SubmitAsync(memberUserId, User.ReadUserId(), User.IsStaff(), cancellationToken).ToOkAsync();

    [HttpPost("members/{memberUserId:guid}/assign")]
    [RequirePermissionOrMemberAccess(OnboardingPermissions.Manage, SharedKernel.Members.MemberAccessArea.Profile)]
    [RequirePermission(OnboardingPermissions.Manage)]
    public Task<IResult> AssignAsync(Guid memberUserId, AssignOnboardingRequest request, CancellationToken cancellationToken) =>
        service.AssignAsync(memberUserId, User.ReadUserId(), request, cancellationToken).ToOkAsync();

    [HttpPost("members/{memberUserId:guid}/override")]
    [RequirePermissionOrMemberAccess(OnboardingPermissions.Manage, SharedKernel.Members.MemberAccessArea.Profile)]
    [RequirePermission(OnboardingPermissions.Override)]
    public Task<IResult> OverrideStepAsync(Guid memberUserId, OverrideStepRequest request, CancellationToken cancellationToken) =>
        service.OverrideStepAsync(memberUserId, User.ReadUserId(), request, cancellationToken).ToOkAsync();

    [HttpPost("members/{memberUserId:guid}/cancel")]
    [RequirePermissionOrMemberAccess(OnboardingPermissions.Manage, SharedKernel.Members.MemberAccessArea.Profile)]
    [RequirePermission(OnboardingPermissions.Manage)]
    public Task<IResult> CancelAsync(Guid memberUserId, OnboardingReasonRequest request, CancellationToken cancellationToken) =>
        service.CancelAsync(memberUserId, User.ReadUserId(), request, cancellationToken).ToOkAsync();

    [HttpPost("members/{memberUserId:guid}/approve")]
    [RequirePermissionOrMemberAccess(OnboardingPermissions.Manage, SharedKernel.Members.MemberAccessArea.Profile)]
    [RequirePermission(OnboardingPermissions.Approve)]
    public Task<IResult> ApproveAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        service.ApproveAsync(memberUserId, User.ReadUserId(), cancellationToken).ToOkAsync();

    [HttpPost("members/{memberUserId:guid}/reject")]
    [RequirePermissionOrMemberAccess(OnboardingPermissions.Manage, SharedKernel.Members.MemberAccessArea.Profile)]
    [RequirePermission(OnboardingPermissions.Approve)]
    public Task<IResult> RejectAsync(Guid memberUserId, OnboardingReasonRequest request, CancellationToken cancellationToken) =>
        service.RejectAsync(memberUserId, User.ReadUserId(), request, cancellationToken).ToOkAsync();
}
