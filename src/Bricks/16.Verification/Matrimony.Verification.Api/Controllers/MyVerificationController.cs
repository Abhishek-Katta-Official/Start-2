using Matrimony.SharedKernel;
using Matrimony.Verification.BusinessLogicServices.Interfaces;
using Matrimony.Verification.Domain.Values;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Verification.Api.Controllers;

[ApiController]
[Route("api/verification/me")]
[Authorize(Policy = AuthorizationPolicies.SignedIn)]
[Tags("Verification")]
public sealed class MyVerificationController(IVerificationCentreService service) : VerificationCentreControllerBase(service)
{
    protected override VerificationActor Actor => new(User.ReadUserId(), User.ReadUserId());
}
