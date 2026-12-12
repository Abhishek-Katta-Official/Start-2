using Matrimony.Endpoints.Authorization;
using Matrimony.Endpoints;
using Matrimony.Interest.Api.Helpers;
using Matrimony.Interest.BusinessLogicServices.Interfaces;
using Matrimony.Interest.DTOs.Requests;
using Matrimony.Interest.Domain.Rules;
using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Interest.Api.Controllers;

[ApiController]
[Route("api/interests")]
[Tags("Interest")]
public sealed class InterestAdministrationController(IEngagementSettingsService engagementSettingsService, IInterestModerationService nterestModerationService, IInterestPolicyService nterestPolicyService) : ControllerBase
{
    [HttpGet("settings")]
    [Authorize(Policy = AuthorizationPolicies.SignedIn)]
    public Task<IResult> ReadAsync(CancellationToken cancellationToken) =>
        engagementSettingsService.ReadAsync(cancellationToken).ToOkAsync();

    [HttpPut("settings")]
    [Authorize(Policy = AuthorizationPolicies.PlatformAdmin)]
    public Task<IResult> UpdateAsync(EngagementSettingsRequest request, CancellationToken cancellationToken) =>
        engagementSettingsService.UpdateAsync(User.ReadUserId(), request, cancellationToken).ToOkAsync();

    [HttpGet("statistics")]
    [Authorize(Policy = AuthorizationPolicies.Staff)]
    public Task<IResult> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        nterestModerationService.CalculateStatisticsAsync(cancellationToken).ToOkAsync();

    [HttpGet("admin/policies")]
    [RequirePermission(InterestPermissions.ConfigView)]
    public Task<IResult> ListAsync(string? scope, Guid? scopeId, CancellationToken cancellationToken) =>
        nterestPolicyService.ListAsync(scope, scopeId, cancellationToken).ToOkAsync();

    [HttpPost("admin/policies")]
    [RequirePermission(InterestPermissions.ConfigManage)]
    public Task<IResult> CreateDraftAsync(InterestPolicyRequest request, CancellationToken cancellationToken) =>
        nterestPolicyService.CreateDraftAsync(User.ReadUserId(), request, cancellationToken).ToOkAsync();

    [HttpPut("admin/policies/{policyId:guid}")]
    [RequirePermission(InterestPermissions.ConfigManage)]
    public Task<IResult> UpdateDraftAsync(Guid policyId, InterestPolicyRequest request, CancellationToken cancellationToken) =>
        nterestPolicyService.UpdateDraftAsync(User.ReadUserId(), policyId, request, cancellationToken).ToOkAsync();

    [HttpPost("admin/policies/{policyId:guid}/publish")]
    [RequirePermission(InterestPermissions.ConfigPublish)]
    public Task<IResult> PublishAsync(Guid policyId, CancellationToken cancellationToken) =>
        nterestPolicyService.PublishAsync(User.ReadUserId(), policyId, cancellationToken).ToOkAsync();

    [HttpGet("admin/moderation")]
    [RequirePermission(InterestPermissions.ModerationView)]
    public Task<IResult> ListUnderReviewAsync(CancellationToken cancellationToken) =>
        nterestModerationService.ListUnderReviewAsync(User.ReadUserId(), cancellationToken).ToOkAsync();

    [HttpPost("admin/{interestId:guid}/hold")]
    [RequirePermission(InterestPermissions.ModerationManage)]
    public Task<IResult> HoldAsync(Guid interestId, InterestReasonRequest request, CancellationToken cancellationToken) =>
        nterestModerationService.HoldAsync(User.ReadUserId(), interestId, request, cancellationToken).ToOkAsync();

    [HttpPost("admin/{interestId:guid}/review")]
    [RequirePermission(InterestPermissions.ModerationManage)]
    public Task<IResult> ReviewAsync(Guid interestId, InterestReviewRequest request, CancellationToken cancellationToken) =>
        nterestModerationService.ReviewAsync(User.ReadUserId(), interestId, request, cancellationToken).ToOkAsync();

    [HttpPost("admin/{interestId:guid}/cancel")]
    [RequirePermission(InterestPermissions.Cancel)]
    public Task<IResult> CancelAsync(Guid interestId, InterestReasonRequest request, CancellationToken cancellationToken) =>
        nterestModerationService.CancelAsync(User.ReadUserId(), interestId, request, cancellationToken).ToOkAsync();

    [HttpGet("admin/audit")]
    [RequirePermission(InterestPermissions.AuditView)]
    public Task<IResult> ListAuditAsync(Guid? interestId, int? take, CancellationToken cancellationToken) =>
        nterestModerationService.ListAuditAsync(interestId, take, cancellationToken).ToOkAsync();
}
