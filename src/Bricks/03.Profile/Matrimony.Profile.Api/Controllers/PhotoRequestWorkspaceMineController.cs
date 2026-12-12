using Matrimony.Profile.Api.Helpers;
using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.Profile.Domain.Values;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Profile.Api.Controllers;

[ApiController]
[Route("api/profiles/me/photo-requests")]
[Authorize(Policy = AuthorizationPolicies.SignedIn)]
[Tags("Profile photo requests")]
public sealed class PhotoRequestWorkspaceMineController(IPhotoAccessRequestService photoAccessRequestService) : PhotoRequestWorkspaceControllerBase(photoAccessRequestService)
{
    protected override Func<HttpContext, PhotoRequestActor> Target => PhotoRequestTargets.Mine;
}
