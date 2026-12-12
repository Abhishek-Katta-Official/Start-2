using Matrimony.Endpoints.Authorization;
using Matrimony.Endpoints;
using Matrimony.Profile.Api.Helpers;
using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.Profile.DTOs.Requests;
using Matrimony.Profile.DTOs.Sections;
using Matrimony.Profile.Domain.Rules;
using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Profile.Api.Controllers;

[ApiController]
[Route("api/profiles/members/{memberUserId:guid}")]
[RequirePermissionOrMemberAccess(ProfilePermissions.Update, MemberAccessArea.Profile)]
[Tags("Profile")]
public sealed class ProfileWorkspaceMemberController(IProfileEditingService profileEditingService, IProfileLifecycleService profileLifecycleService, IProfileVersionService profileVersionService, IProfileViewService profileViewService, IProfileConfigurationService profileConfigurationService, IProfileMediaService profileMediaService, IProfileDocumentService profileDocumentService) : ProfileWorkspaceControllerBase(profileEditingService, profileLifecycleService, profileVersionService, profileViewService, profileConfigurationService, profileMediaService, profileDocumentService)
{
    protected override ProfileTarget Target => ProfileTargets.Member;
}
