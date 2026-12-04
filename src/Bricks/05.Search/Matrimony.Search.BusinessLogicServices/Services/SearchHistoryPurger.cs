using Matrimony.Search.BusinessLogicServices.Helpers;
using Matrimony.Search.Domain.Repositories;
using Matrimony.Search.Domain.Rules;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Search.BusinessLogicServices.Services;

public sealed class SearchHistoryPurger(ISearchExecutionRepository executions, SearchClock clock)
{
    public const string JobName = "search.history-purge";

    public static Task PurgeExpiredAsync(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<SearchHistoryPurger>().PurgeAsync(cancellationToken);

    public Task<int> PurgeAsync(CancellationToken cancellationToken) =>
        executions.DeleteExecutedBeforeAsync(SearchHistoryRules.RetainSince(clock.Now), cancellationToken);
}
