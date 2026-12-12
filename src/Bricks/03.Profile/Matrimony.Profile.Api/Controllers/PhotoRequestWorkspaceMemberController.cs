using Matrimony.Endpoints.Authorization;
using Matrimony.Profile.Api.Helpers;
using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.Profile.Domain.Rules;
using Matrimony.Profile.Domain.Values;
using Matrimony.SharedKernel.Members;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Profile.Api.Controllers;

[ApiController]
[Route("api/profiles/members/{memberUserId:guid}/photo-requests")]
[RequirePermissionOrMemberAccess(ProfilePermissions.MediaModerate, MemberAccessArea.Profile)]
[Tags("Profile photo requests")]
public sealed class PhotoRequestWorkspaceMemberController(IPhotoAccessRequestService photoAccessRequestService) : PhotoRequestWorkspaceControllerBase(photoAccessRequestService)
{
    protected override Func<HttpContext, PhotoRequestActor> Target => PhotoRequestTargets.Member;
}
