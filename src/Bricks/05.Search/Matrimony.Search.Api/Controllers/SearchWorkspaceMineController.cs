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
[Route("api/search/me")]
[Authorize(Policy = AuthorizationPolicies.SignedIn)]
[Tags("Search")]
public sealed class SearchWorkspaceMineController(ICandidateSearchService candidateSearchService, ISavedSearchService savedSearchService, ISearchHistoryService searchHistoryService) : SearchWorkspaceControllerBase(candidateSearchService, savedSearchService, searchHistoryService)
{
    protected override SearchTargetReader Target => SearchTargets.Mine;
}
