using Matrimony.Endpoints.Authorization;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Members;
using Matrimony.Verification.BusinessLogicServices.Interfaces;
using Matrimony.Verification.Domain.Rules;
using Matrimony.Verification.Domain.Values;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Verification.Api.Controllers;

[ApiController]
[Route("api/verification/members/{memberUserId:guid}")]
[RequirePermissionOrMemberAccess(VerificationPermissions.CaseCreate, MemberAccessArea.Profile)]
[Tags("Verification")]
public sealed class MemberVerificationController(IVerificationCentreService service) : VerificationCentreControllerBase(service)
{
    protected override VerificationActor Actor => new(User.ReadUserId(), Guid.Parse(Convert.ToString(RouteData.Values["memberUserId"])!));
}
