using Matrimony.Matchmaker.BusinessLogicServices.Interfaces;
using Matrimony.Matchmaker.Domain.Values;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Matchmaker.Api.Controllers;

[ApiController]
[Route("api/matchmakers/my-service")]
[Authorize(Policy = AuthorizationPolicies.SignedIn)]
[Tags("Matchmaker service")]
public sealed class MyMatchmakerServiceController(IMemberMatchmakerService service) : MatchmakerServiceControllerBase(service)
{
    protected override MatchmakerServiceActor Actor => new(User.ReadUserId(), User.ReadUserId());
}
