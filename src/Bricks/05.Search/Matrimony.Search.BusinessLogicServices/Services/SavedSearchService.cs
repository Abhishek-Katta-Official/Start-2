using Matrimony.Search.BusinessLogicServices.Helpers;
using Matrimony.Search.BusinessLogicServices.Interfaces;
using Matrimony.Search.BusinessLogicServices.Mappers;
using Matrimony.Search.Domain.Entities;
using Matrimony.Search.Domain.Repositories;
using Matrimony.Search.Domain.Rules;
using Matrimony.Search.Domain.Values;
using Matrimony.Search.DTOs.Requests;
using Matrimony.Search.DTOs.Responses;

namespace Matrimony.Search.BusinessLogicServices.Services;

public sealed class SavedSearchService(
    ISavedSearchRepository savedSearches,
    ISearchUnitOfWork unitOfWork,
    SearchContextResolver contexts,
    SearchPermissionGuard permissions,
    SavedSearchLoader loader,
    SavedSearchDefinitionReader definitions,
    SearchRunner runner,
    SearchClock clock) : ISavedSearchService
{
    public async Task<IReadOnlyList<SavedSearchResponse>> ListAsync(SearchTarget target, CancellationToken cancellationToken)
    {
        var context = await ResolveAsync(target, SearchPermissions.SavedView, cancellationToken);
        var owned = await savedSearches.ListByOwnerAsync(context.RequireMember(), cancellationToken);
        return owned.Select(savedSearch => savedSearch.MapToResponse(true)).ToList();
    }

    public async Task<SavedSearchResponse> FindAsync(SearchTarget target, Guid savedSearchId, CancellationToken cancellationToken)
    {
        var context = await ResolveAsync(target, SearchPermissions.SavedView, cancellationToken);
        return (await loader.RequireOwnedAsync(context.RequireMember(), savedSearchId, cancellationToken)).MapToResponse(true);
    }

    public async Task<SavedSearchResponse> CreateAsync(SearchTarget target, SavedSearchRequest request, CancellationToken cancellationToken)
    {
        var context = await ResolveAsync(target, SearchPermissions.SavedCreate, cancellationToken);
        if (await savedSearches.CountOpenByOwnerAsync(context.RequireMember(), cancellationToken) >= SavedSearchRules.MaximumPerMember) throw SearchErrors.SavedSearchLimit(SavedSearchRules.MaximumPerMember);
        var savedSearch = SavedSearch.Create(context.RequireMember(), context.ActorUserId, await definitions.ReadAsync(context, request, cancellationToken));
        savedSearches.Add(savedSearch);
        return await SaveAsync(savedSearch, cancellationToken);
    }

    public async Task<SavedSearchResponse> UpdateAsync(SearchTarget target, Guid savedSearchId, SavedSearchRequest request, CancellationToken cancellationToken)
    {
        var context = await ResolveAsync(target, SearchPermissions.SavedUpdate, cancellationToken);
        var savedSearch = await loader.RequireOwnedAsync(context.RequireMember(), savedSearchId, cancellationToken);
        savedSearch.Change(await definitions.ReadAsync(context, request, cancellationToken));
        return await SaveAsync(savedSearch, cancellationToken);
    }

    public Task<SavedSearchResponse> PauseAsync(SearchTarget target, Guid savedSearchId, CancellationToken cancellationToken) =>
        ChangeAsync(target, savedSearchId, SearchPermissions.AlertManage, savedSearch => savedSearch.Pause(), cancellationToken);

    public Task<SavedSearchResponse> ResumeAsync(SearchTarget target, Guid savedSearchId, CancellationToken cancellationToken) =>
        ChangeAsync(target, savedSearchId, SearchPermissions.AlertManage, savedSearch => savedSearch.Resume(), cancellationToken);

    public Task<SavedSearchResponse> ArchiveAsync(SearchTarget target, Guid savedSearchId, CancellationToken cancellationToken) =>
        ChangeAsync(target, savedSearchId, SearchPermissions.SavedDelete, savedSearch => savedSearch.Archive(), cancellationToken);

    public async Task<SearchResultResponse> ExecuteAsync(SearchTarget target, Guid savedSearchId, SearchPageRequest? page, CancellationToken cancellationToken)
    {
        var context = await ResolveAsync(target, SearchPermissions.ViewResults, cancellationToken);
        var savedSearch = await loader.RequireOwnedAsync(context.RequireMember(), savedSearchId, cancellationToken);
        var result = await runner.RunAsync(savedSearch.MapToRun(context, page), cancellationToken);
        savedSearch.RecordExecution(result.TotalCount, result.PreferenceVersionNumber, clock.Now);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return result;
    }

    public async Task<SavedSearchStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        (await savedSearches.ListAsync(cancellationToken)).MapToStatistics().MapToResponse();

    private async Task<SavedSearchResponse> ChangeAsync(SearchTarget target, Guid savedSearchId, string permissionCode, Action<SavedSearch> change, CancellationToken cancellationToken)
    {
        var context = await ResolveAsync(target, permissionCode, cancellationToken);
        var savedSearch = await loader.RequireOwnedAsync(context.RequireMember(), savedSearchId, cancellationToken);
        change(savedSearch);
        return await SaveAsync(savedSearch, cancellationToken);
    }

    private async Task<SavedSearchResponse> SaveAsync(SavedSearch savedSearch, CancellationToken cancellationToken)
    {
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return savedSearch.MapToResponse(true);
    }

    private async Task<SearchContext> ResolveAsync(SearchTarget target, string permissionCode, CancellationToken cancellationToken)
    {
        var context = await contexts.ResolveAsync(target, cancellationToken);
        if (!context.IsMemberContext) throw SearchErrors.Forbidden();
        await permissions.EnsureAsync(context, permissionCode, cancellationToken);
        return context;
    }
}
