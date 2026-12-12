using Matrimony.Endpoints.Authorization;
using Matrimony.Endpoints;
using Matrimony.Search.Api.Helpers;
using Matrimony.Search.BusinessLogicServices.Interfaces;
using Matrimony.Search.DTOs.Requests;
using Matrimony.Search.Domain.Rules;
using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Search.Api.Controllers;

[ApiController]
[Route("api/search")]
[Tags("Search")]
public sealed class SearchAdministrationController(ISearchConfigurationService searchConfigurationService, ISearchIndexService searchIndexService, ISavedSearchService savedSearchService) : ControllerBase
{
    [HttpGet("configuration/fields")]
    [RequirePermission(SearchPermissions.ConfigView)]
    public Task<IResult> ListEffectiveFieldsAsync(Guid? tenantId, Guid? branchId, CancellationToken cancellationToken) =>
        searchConfigurationService.ListEffectiveFieldsAsync(tenantId, branchId, cancellationToken).ToOkAsync();

    [HttpGet("configuration/{scope}")]
    [RequirePermission(SearchPermissions.ConfigView)]
    public Task<IResult> ReadScopeAsync(string scope, Guid? scopeId, CancellationToken cancellationToken) =>
        searchConfigurationService.ReadScopeAsync(scope, scopeId, User.ReadUserId(), cancellationToken).ToOkAsync();

    [HttpPut("configuration/{scope}")]
    [RequirePermission(SearchPermissions.ConfigPublish)]
    public Task<IResult> ReplaceScopeAsync(string scope, Guid? scopeId, ReplaceSearchFieldOverridesRequest request, CancellationToken cancellationToken) =>
        searchConfigurationService.ReplaceScopeAsync(scope, scopeId, request, User.ReadUserId(), cancellationToken).ToOkAsync();

    [HttpGet("configuration/{scope}/revisions")]
    [RequirePermission(SearchPermissions.ConfigView)]
    public Task<IResult> ListRevisionsAsync(string scope, Guid? scopeId, CancellationToken cancellationToken) =>
        searchConfigurationService.ListRevisionsAsync(scope, scopeId, User.ReadUserId(), cancellationToken).ToOkAsync();

    [HttpGet("index/health")]
    [RequirePermission(SearchPermissions.ConfigView)]
    public Task<IResult> ReadHealthAsync(CancellationToken cancellationToken) =>
        searchIndexService.ReadHealthAsync(cancellationToken).ToOkAsync();

    [HttpPost("index/rebuild")]
    [RequirePermission(SearchPermissions.IndexRebuild)]
    public Task<IResult> RebuildAsync(CancellationToken cancellationToken) =>
        searchIndexService.RebuildAsync(cancellationToken).ToOkAsync();

    [HttpGet("statistics")]
    [Authorize(Policy = AuthorizationPolicies.Staff)]
    public Task<IResult> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        savedSearchService.CalculateStatisticsAsync(cancellationToken).ToOkAsync();
}
