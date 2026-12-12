using Matrimony.Endpoints.Authorization;
using Matrimony.Endpoints;
using Matrimony.Search.Api.Helpers;
using Matrimony.Search.BusinessLogicServices.Interfaces;
using Matrimony.Search.DTOs.Requests;
using Matrimony.Search.Domain.Rules;
using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Search.Api.Controllers;

[ApiController]
[Route("api/search/staff")]
[RequirePermission(SearchPermissions.TenantExecute)]
[Tags("Search")]
public sealed class SearchExecutionStaffController(ICandidateSearchService service) : SearchExecutionControllerBase(service)
{
    protected override SearchTargetReader Target => SearchTargets.Staff;
}
