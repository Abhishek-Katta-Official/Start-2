using Matrimony.Search.BusinessLogicServices.Helpers;
using Matrimony.Search.BusinessLogicServices.Interfaces;
using Matrimony.Search.BusinessLogicServices.Mappers;
using Matrimony.Search.Domain.Entities;
using Matrimony.Search.Domain.Repositories;
using Matrimony.Search.Domain.Rules;
using Matrimony.Search.Domain.Values;
using Matrimony.Search.DTOs.Responses;

namespace Matrimony.Search.BusinessLogicServices.Services;

public sealed class SearchHistoryService(ISearchExecutionRepository executions, ISearchUnitOfWork unitOfWork, SearchContextResolver contexts, SearchPermissionGuard permissions) : ISearchHistoryService
{
    public async Task<IReadOnlyList<SearchHistoryResponse>> ListAsync(SearchTarget target, CancellationToken cancellationToken)
    {
        var context = await ResolveAsync(target, SearchPermissions.HistoryView, cancellationToken);
        var canSeeSensitive = await permissions.CanAsync(context, SearchPermissions.AuditView, cancellationToken);
        var visible = await executions.ListVisibleForMemberAsync(context.RequireMember(), SearchHistoryRules.MaximumListed, cancellationToken);
        return visible.Select(execution => execution.MapToHistory(canSeeSensitive)).ToList();
    }

    public async Task<SearchHistoryResponse> FindAsync(SearchTarget target, Guid executionId, CancellationToken cancellationToken)
    {
        var context = await ResolveAsync(target, SearchPermissions.HistoryView, cancellationToken);
        var execution = await RequireVisibleAsync(context, executionId, cancellationToken);
        return execution.MapToHistory(await permissions.CanAsync(context, SearchPermissions.AuditView, cancellationToken));
    }

    public async Task DeleteAsync(SearchTarget target, Guid executionId, CancellationToken cancellationToken)
    {
        var context = await ResolveAsync(target, SearchPermissions.HistoryDelete, cancellationToken);
        (await RequireVisibleAsync(context, executionId, cancellationToken)).HideFromHistory();
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<int> ClearAsync(SearchTarget target, CancellationToken cancellationToken)
    {
        var context = await ResolveAsync(target, SearchPermissions.HistoryDelete, cancellationToken);
        return await executions.HideAllForMemberAsync(context.RequireMember(), cancellationToken);
    }

    private async Task<SearchExecution> RequireVisibleAsync(SearchContext context, Guid executionId, CancellationToken cancellationToken) =>
        await executions.FindAsync(executionId, cancellationToken) is { } execution && execution.MemberUserId == context.MemberUserId && !execution.IsHiddenFromHistory
            ? execution
            : throw SearchErrors.HistoryNotFound();

    private async Task<SearchContext> ResolveAsync(SearchTarget target, string permissionCode, CancellationToken cancellationToken)
    {
        var context = await contexts.ResolveAsync(target, cancellationToken);
        if (!context.IsMemberContext) throw SearchErrors.Forbidden();
        await permissions.EnsureAsync(context, permissionCode, cancellationToken);
        return context;
    }
}
