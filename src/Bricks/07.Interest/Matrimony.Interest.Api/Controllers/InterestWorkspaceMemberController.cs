using Matrimony.Endpoints.Authorization;
using Matrimony.Endpoints;
using Matrimony.Interest.Api.Helpers;
using Matrimony.Interest.BusinessLogicServices.Interfaces;
using Matrimony.Interest.DTOs.Requests;
using Matrimony.Interest.Domain.Enums;
using Matrimony.Interest.Domain.Rules;
using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Interest.Api.Controllers;

[ApiController]
[Route("api/interests/members/{memberUserId:guid}")]
[RequirePermissionOrMemberAccess(InterestPermissions.MatchmakerManage, MemberAccessArea.Communication)]
[Tags("Interest")]
public sealed class InterestWorkspaceMemberController(IInterestService nterestService, IInterestPolicyService nterestPolicyService, IInterestActionService nterestActionService, IInterestConnectionService nterestConnectionService) : InterestWorkspaceControllerBase(nterestService, nterestPolicyService, nterestActionService, nterestConnectionService)
{
    protected override InterestTarget Target => InterestTargets.Member;
}
