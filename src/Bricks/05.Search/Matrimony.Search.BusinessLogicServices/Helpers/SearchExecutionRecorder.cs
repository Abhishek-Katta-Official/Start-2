using Matrimony.Search.Domain.Entities;
using Matrimony.Search.Domain.Repositories;
using Matrimony.Search.Domain.Values;

namespace Matrimony.Search.BusinessLogicServices.Helpers;

public sealed class SearchExecutionRecorder(ISearchExecutionRepository executions, ISearchUnitOfWork unitOfWork, SearchFieldResolver fields, SearchClock clock)
{
    public async Task<SearchExecution> RecordAsync(SearchRun run, SearchPlan plan, CandidateResults results, CancellationToken cancellationToken)
    {
        var version = await fields.ReadVersionAsync(run.Context, cancellationToken);
        var execution = SearchExecution.Record(new SearchExecutionEntry(run.Context, run.Mode, run.Source, run.SavedSearchId, plan, run.Sort, run.Paging, version, results.TotalCount, results.DurationMs, clock.Now));
        executions.Add(execution);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return execution;
    }
}
