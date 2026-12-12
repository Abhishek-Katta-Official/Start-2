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

public abstract class SearchWorkspaceControllerBase(ICandidateSearchService candidateSearchService, ISavedSearchService savedSearchService, ISearchHistoryService searchHistoryService) : ControllerBase
{
    protected abstract SearchTargetReader Target { get; }

    [HttpGet("filters")]
    public Task<IResult> ListFiltersAsync(CancellationToken cancellationToken) =>
        candidateSearchService.ListFiltersAsync(Target.Read(HttpContext), cancellationToken).ToOkAsync();

    [HttpGet("filters/{fieldCode}/options")]
    public Task<IResult> ListOptionsAsync(string fieldCode, CancellationToken cancellationToken) =>
        candidateSearchService.ListOptionsAsync(Target.Read(HttpContext), fieldCode, cancellationToken).ToOkAsync();

    [HttpPost("validate")]
    public Task<IResult> ValidateAsync(ExecuteSearchRequest request, CancellationToken cancellationToken) =>
        candidateSearchService.ValidateAsync(Target.Read(HttpContext), request, cancellationToken).ToOkAsync();

    [HttpPost("execute")]
    public Task<IResult> ExecuteAsync(ExecuteSearchRequest request, CancellationToken cancellationToken) =>
        candidateSearchService.ExecuteAsync(Target.Read(HttpContext), request, cancellationToken).ToOkAsync();

    [HttpGet("saved")]
    public Task<IResult> ListAsync(CancellationToken cancellationToken) =>
        savedSearchService.ListAsync(Target.Read(HttpContext), cancellationToken).ToOkAsync();

    [HttpGet("saved/{savedSearchId:guid}")]
    public Task<IResult> FindAsync(Guid savedSearchId, CancellationToken cancellationToken) =>
        savedSearchService.FindAsync(Target.Read(HttpContext), savedSearchId, cancellationToken).ToOkAsync();

    [HttpPost("saved")]
    public Task<IResult> CreateAsync(SavedSearchRequest request, CancellationToken cancellationToken) =>
        savedSearchService.CreateAsync(Target.Read(HttpContext), request, cancellationToken).ToOkAsync();

    [HttpPut("saved/{savedSearchId:guid}")]
    public Task<IResult> UpdateAsync(Guid savedSearchId, SavedSearchRequest request, CancellationToken cancellationToken) =>
        savedSearchService.UpdateAsync(Target.Read(HttpContext), savedSearchId, request, cancellationToken).ToOkAsync();

    [HttpDelete("saved/{savedSearchId:guid}")]
    public Task<IResult> ArchiveAsync(Guid savedSearchId, CancellationToken cancellationToken) =>
        savedSearchService.ArchiveAsync(Target.Read(HttpContext), savedSearchId, cancellationToken).ToOkAsync();

    [HttpPost("saved/{savedSearchId:guid}/pause")]
    public Task<IResult> PauseAsync(Guid savedSearchId, CancellationToken cancellationToken) =>
        savedSearchService.PauseAsync(Target.Read(HttpContext), savedSearchId, cancellationToken).ToOkAsync();

    [HttpPost("saved/{savedSearchId:guid}/resume")]
    public Task<IResult> ResumeAsync(Guid savedSearchId, CancellationToken cancellationToken) =>
        savedSearchService.ResumeAsync(Target.Read(HttpContext), savedSearchId, cancellationToken).ToOkAsync();

    [HttpPost("saved/{savedSearchId:guid}/execute")]
    public Task<IResult> ExecuteSavedExecuteAsync(Guid savedSearchId, SearchPageRequest? request, CancellationToken cancellationToken) =>
        savedSearchService.ExecuteAsync(Target.Read(HttpContext), savedSearchId, request, cancellationToken).ToOkAsync();

    [HttpGet("history")]
    public Task<IResult> ListHistoryAsync(CancellationToken cancellationToken) =>
        searchHistoryService.ListAsync(Target.Read(HttpContext), cancellationToken).ToOkAsync();

    [HttpGet("history/{executionId:guid}")]
    public Task<IResult> FindHistoryAsync(Guid executionId, CancellationToken cancellationToken) =>
        searchHistoryService.FindAsync(Target.Read(HttpContext), executionId, cancellationToken).ToOkAsync();

    [HttpDelete("history/{executionId:guid}")]
    public Task<IResult> DeleteAsync(Guid executionId, CancellationToken cancellationToken) =>
        searchHistoryService.DeleteAsync(Target.Read(HttpContext), executionId, cancellationToken).ToNoContentAsync();

    [HttpDelete("history")]
    public Task<IResult> ClearAsync(CancellationToken cancellationToken) =>
        searchHistoryService.ClearAsync(Target.Read(HttpContext), cancellationToken).ToOkAsync();
}
