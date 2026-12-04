using Matrimony.Endpoints;
using Matrimony.Search.Api.Helpers;
using Matrimony.Search.BusinessLogicServices.Interfaces;
using Matrimony.Search.DTOs.Requests;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Search.Api.Endpoints;

public static class SearchWorkspaceEndpoints
{
    public static void MapSearchExecutionEndpoints(this RouteGroupBuilder group, SearchTargetReader target)
    {
        group.MapGet("/filters", (HttpContext http, ICandidateSearchService service, CancellationToken cancellationToken) => service.ListFiltersAsync(target.Read(http), cancellationToken).ToOkAsync());
        group.MapGet("/filters/{fieldCode}/options", (HttpContext http, string fieldCode, ICandidateSearchService service, CancellationToken cancellationToken) => service.ListOptionsAsync(target.Read(http), fieldCode, cancellationToken).ToOkAsync());
        group.MapPost("/validate", (HttpContext http, ExecuteSearchRequest request, ICandidateSearchService service, CancellationToken cancellationToken) => service.ValidateAsync(target.Read(http), request, cancellationToken).ToOkAsync());
        group.MapPost("/execute", (HttpContext http, ExecuteSearchRequest request, ICandidateSearchService service, CancellationToken cancellationToken) => service.ExecuteAsync(target.Read(http), request, cancellationToken).ToOkAsync());
    }

    public static void MapSavedSearchEndpoints(this RouteGroupBuilder group, SearchTargetReader target)
    {
        var saved = group.MapGroup("/saved");
        saved.MapGet("/", (HttpContext http, ISavedSearchService service, CancellationToken cancellationToken) => service.ListAsync(target.Read(http), cancellationToken).ToOkAsync());
        saved.MapGet("/{savedSearchId:guid}", (HttpContext http, Guid savedSearchId, ISavedSearchService service, CancellationToken cancellationToken) => service.FindAsync(target.Read(http), savedSearchId, cancellationToken).ToOkAsync());
        saved.MapPost("/", (HttpContext http, SavedSearchRequest request, ISavedSearchService service, CancellationToken cancellationToken) => service.CreateAsync(target.Read(http), request, cancellationToken).ToOkAsync());
        saved.MapSavedSearchChangeEndpoints(target);
    }

    private static void MapSavedSearchChangeEndpoints(this RouteGroupBuilder saved, SearchTargetReader target)
    {
        saved.MapPut("/{savedSearchId:guid}", (HttpContext http, Guid savedSearchId, SavedSearchRequest request, ISavedSearchService service, CancellationToken cancellationToken) => service.UpdateAsync(target.Read(http), savedSearchId, request, cancellationToken).ToOkAsync());
        saved.MapDelete("/{savedSearchId:guid}", (HttpContext http, Guid savedSearchId, ISavedSearchService service, CancellationToken cancellationToken) => service.ArchiveAsync(target.Read(http), savedSearchId, cancellationToken).ToOkAsync());
        saved.MapPost("/{savedSearchId:guid}/pause", (HttpContext http, Guid savedSearchId, ISavedSearchService service, CancellationToken cancellationToken) => service.PauseAsync(target.Read(http), savedSearchId, cancellationToken).ToOkAsync());
        saved.MapPost("/{savedSearchId:guid}/resume", (HttpContext http, Guid savedSearchId, ISavedSearchService service, CancellationToken cancellationToken) => service.ResumeAsync(target.Read(http), savedSearchId, cancellationToken).ToOkAsync());
        saved.MapPost("/{savedSearchId:guid}/execute", (HttpContext http, Guid savedSearchId, SearchPageRequest? request, ISavedSearchService service, CancellationToken cancellationToken) => service.ExecuteAsync(target.Read(http), savedSearchId, request, cancellationToken).ToOkAsync());
    }

    public static void MapHistoryEndpoints(this RouteGroupBuilder group, SearchTargetReader target)
    {
        var history = group.MapGroup("/history");
        history.MapGet("/", (HttpContext http, ISearchHistoryService service, CancellationToken cancellationToken) => service.ListAsync(target.Read(http), cancellationToken).ToOkAsync());
        history.MapGet("/{executionId:guid}", (HttpContext http, Guid executionId, ISearchHistoryService service, CancellationToken cancellationToken) => service.FindAsync(target.Read(http), executionId, cancellationToken).ToOkAsync());
        history.MapDelete("/{executionId:guid}", (HttpContext http, Guid executionId, ISearchHistoryService service, CancellationToken cancellationToken) => service.DeleteAsync(target.Read(http), executionId, cancellationToken).ToNoContentAsync());
        history.MapDelete("/", (HttpContext http, ISearchHistoryService service, CancellationToken cancellationToken) => service.ClearAsync(target.Read(http), cancellationToken).ToOkAsync());
    }
}
