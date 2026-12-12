using Matrimony.Endpoints;
using Matrimony.Identity.BusinessLogicServices.Interfaces;
using Matrimony.Identity.DTOs.Requests;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Identity.Api.Controllers;

[ApiController]
[Route("api/identity/dependents")]
[Authorize(Policy = AuthorizationPolicies.SignedIn)]
[Tags("Identity")]
public sealed class DependentController(IUserAccountService service) : ControllerBase
{
    [HttpPost]
    public Task<IResult> RegisterDependentAsync(RegisterDependentRequest request, CancellationToken cancellationToken) =>
        service.RegisterDependentAsync(User.ReadUserId(), request, cancellationToken).ToOkAsync();
}
