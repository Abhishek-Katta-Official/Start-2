using Matrimony.Endpoints.Authorization;
using Matrimony.Endpoints;
using Matrimony.Preferences.Api.Helpers;
using Matrimony.Preferences.BusinessLogicServices.Interfaces;
using Matrimony.Preferences.DTOs.Requests;
using Matrimony.Preferences.Domain.Rules;
using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Preferences.Api.Controllers;

[ApiController]
[Route("api/preferences/members/{memberUserId:guid}")]
[RequirePermissionOrMemberAccess(PreferencePermissions.View, MemberAccessArea.Profile)]
[Tags("Preferences")]
public sealed class PreferenceWorkspaceMemberController(IPartnerPreferenceService partnerPreferenceService, IPreferenceCriteriaService preferenceCriteriaService, IPreferenceConfigurationService preferenceConfigurationService, IPreferenceLifecycleService preferenceLifecycleService, IPreferenceVersionService preferenceVersionService) : PreferenceWorkspaceControllerBase(partnerPreferenceService, preferenceCriteriaService, preferenceConfigurationService, preferenceLifecycleService, preferenceVersionService)
{
    protected override PreferenceTarget Target => PreferenceTargets.Member;
}
