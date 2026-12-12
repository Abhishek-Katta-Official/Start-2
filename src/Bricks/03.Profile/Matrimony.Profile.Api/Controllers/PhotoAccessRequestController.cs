using Matrimony.Endpoints;
using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.Profile.Domain.Values;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Profile.Api.Controllers;

[ApiController]
[Route("api/profiles/{profileId:guid}/photo-requests")]
[Authorize(Policy = AuthorizationPolicies.SignedIn)]
[Tags("Profile photo requests")]
public sealed class PhotoAccessRequestController(IPhotoAccessRequestService photoAccessRequestService) : ControllerBase
{
    [HttpPost]
    [EndpointSummary("Asks to see this profile's photos that are shared on request. A second request returns the open one.")]
    public Task<IResult> RequestAsync(Guid profileId, CancellationToken cancellationToken) =>
        photoAccessRequestService.RequestAsync(PhotoRequestActor.Self(User.ReadUserId()), profileId, cancellationToken).ToOkAsync();

    [HttpPost("{requestId:guid}/withdraw")]
    [EndpointSummary("Withdraws your pending photo request.")]
    public Task<IResult> WithdrawAsync(Guid requestId, CancellationToken cancellationToken) =>
        photoAccessRequestService.WithdrawAsync(PhotoRequestActor.Self(User.ReadUserId()), requestId, cancellationToken).ToOkAsync();
}
