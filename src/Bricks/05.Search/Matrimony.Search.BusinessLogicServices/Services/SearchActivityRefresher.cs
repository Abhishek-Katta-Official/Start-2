using Matrimony.Search.BusinessLogicServices.Helpers;
using Matrimony.Search.Domain.Repositories;
using Matrimony.Search.Domain.Rules;
using Matrimony.SharedKernel.Activity;
using Matrimony.SharedKernel.Safety;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Search.BusinessLogicServices.Services;

public sealed class SearchActivityRefresher(IMemberActivityReader activity, IActivityVisibilityReader visibility, ICandidateSearchDocumentRepository documents, ISearchUnitOfWork unitOfWork, SearchClock clock)
{
    public const string JobName = "search.activity-refresh";

    public const string HourlyCronExpression = "5 * * * *";

    public const int BatchSize = 200;

    public static readonly TimeSpan Window = TimeSpan.FromHours(2);

    public static Task RefreshRecentlyActiveAsync(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<SearchActivityRefresher>().RefreshRecentAsync(cancellationToken);

    public async Task<int> RefreshRecentAsync(CancellationToken cancellationToken)
    {
        var (changed, since) = (0, (DateTimeOffset?)(clock.Now - Window));
        while (since is { } cursor && await activity.ListActiveSinceAsync(cursor, cancellationToken) is { Count: > 0 } page)
        {
            changed += await RefreshAsync(page, cancellationToken);
            since = ActivityCursor.Advance(cursor, (await activity.ListLastActiveAsync(page, cancellationToken)).Values);
        }
        return changed;
    }

    public async Task<int> RefreshAsync(IReadOnlyCollection<Guid> candidateUserIds, CancellationToken cancellationToken)
    {
        var changed = 0;
        foreach (var batch in candidateUserIds.Distinct().Chunk(BatchSize))
        {
            changed += await unitOfWork.RetryOnConflictAsync(() => RefreshBatchAsync(batch, cancellationToken));
        }
        return changed;
    }

    private async Task<int> RefreshBatchAsync(IReadOnlyCollection<Guid> candidateUserIds, CancellationToken cancellationToken)
    {
        var lastActive = await activity.ListLastActiveAsync(candidateUserIds, cancellationToken);
        var audiences = await visibility.ListAudiencesAsync(candidateUserIds, cancellationToken);
        var changed = CandidateActivityApplier.ApplyAll(await documents.ListForUpdateAsync(candidateUserIds, cancellationToken), lastActive, audiences);
        if (changed > 0) await unitOfWork.SaveChangesAsync(cancellationToken);
        return changed;
    }
}
