using Matrimony.Endpoints.Authorization;
using Matrimony.Endpoints;
using Matrimony.Profile.Api.Helpers;
using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.Profile.DTOs.Requests;
using Matrimony.Profile.Domain.Rules;
using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Profile.Api.Controllers;

[ApiController]
[Route("api/profiles")]
[RequirePermission(ProfilePermissions.Review)]
[Tags("Profile")]
public sealed class ProfileReviewController(IProfileLifecycleService service) : ControllerBase
{
    [HttpGet("review-queue")]
    public Task<IResult> ListReviewQueueAsync(CancellationToken cancellationToken) =>
        service.ListReviewQueueAsync(cancellationToken).ToOkAsync();

    [HttpPost("{id:guid}/approve")]
    public Task<IResult> ApproveAsync(Guid id, CancellationToken cancellationToken) =>
        service.ApproveAsync(id, User.ReadUserId(), cancellationToken).ToOkAsync();

    [HttpPost("{id:guid}/reject")]
    public Task<IResult> RejectAsync(Guid id, RejectProfileRequest request, CancellationToken cancellationToken) =>
        service.RejectAsync(id, User.ReadUserId(), request, cancellationToken).ToOkAsync();
}
