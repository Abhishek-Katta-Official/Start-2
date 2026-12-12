using Matrimony.Endpoints;
using Matrimony.Profile.Api.Helpers;
using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.Profile.Domain.Rules;
using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Profile.Api.Controllers;

[ApiController]
[Route("api/profiles")]
[Tags("Profile")]
public sealed class ProfileCatalogueController(IMemberProfileService memberProfileService, IProfileViewService profileViewService) : ControllerBase
{
    [HttpGet("{id:guid}")]
    [Authorize(Policy = AuthorizationPolicies.SignedIn)]
    public Task<IResult> FindCardAsync(Guid id, CancellationToken cancellationToken) =>
        memberProfileService.FindCardAsync(id, User.IsStaff(), cancellationToken).ToOkOrNotFoundAsync();

    [HttpGet("{id:guid}/view")]
    [Authorize(Policy = AuthorizationPolicies.SignedIn)]
    public Task<IResult> ViewAsync(Guid id, CancellationToken cancellationToken) =>
        profileViewService.ViewAsync(id, User.ReadUserId(), cancellationToken).ToOkOrNotFoundAsync();

    [HttpGet]
    [Authorize(Policy = AuthorizationPolicies.Staff)]
    public Task<IResult> ListAsync(CancellationToken cancellationToken) =>
        memberProfileService.ListAsync(cancellationToken).ToOkAsync();

    [HttpGet("statistics")]
    [AllowAnonymous]
    public Task<IResult> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        memberProfileService.CalculateStatisticsAsync(cancellationToken).ToOkAsync();
}
