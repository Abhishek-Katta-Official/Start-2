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
[Route("api/profiles/members/{memberUserId:guid}/restore")]
[RequirePermissionOrMemberAccess(ProfilePermissions.Update, MemberAccessArea.Profile)]
[RequirePermission(ProfilePermissions.Restore)]
[Tags("Profile")]
public sealed class ProfileLifecycleController(IProfileLifecycleService service) : ControllerBase
{
    [HttpPost]
    public Task<IResult> RestoreAsync(CancellationToken cancellationToken) =>
        service.RestoreAsync(ProfileTargets.Member.Read(HttpContext), cancellationToken).ToOkAsync();
}
