using Matrimony.Endpoints;
using Matrimony.Profile.Api.Helpers;
using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.Profile.DTOs.Requests;
using Matrimony.Profile.Domain.Rules;
using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Profile.Api.Controllers;

[ApiController]
[Route("api/profiles/staff-search")]
[Authorize(Policy = AuthorizationPolicies.Staff)]
[Tags("Profile")]
public sealed class ProfileSearchController(IMemberProfileService service) : ControllerBase
{
    [HttpPost]
    public Task<IResult> SearchAsStaffAsync(ProfileSearchRequest request, CancellationToken cancellationToken) =>
        service.SearchAsStaffAsync(request, cancellationToken).ToOkAsync();
}
