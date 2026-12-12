using Matrimony.Search.BusinessLogicServices.Mappers;
using Matrimony.Search.Domain.Values;
using Matrimony.Search.DTOs.Responses;

namespace Matrimony.Search.BusinessLogicServices.Helpers;

public sealed class SearchRunner(SearchFieldResolver fieldResolver, SearchPlanner planner, CandidateFinder finder, CandidateEligibilityChecker eligibility, ActivityBandResolver bands, SearchExecutionRecorder recorder, SearchClock clock)
{
    public async Task<SearchResultResponse> RunAsync(SearchRun run, CancellationToken cancellationToken)
    {
        var startedAt = clock.Timestamp;
        var fields = await fieldResolver.ReadForContextAsync(run.Context, cancellationToken);
        var plan = await planner.PlanAsync(run, fields, cancellationToken);
        var found = (await FindEligibleAsync(run, plan, cancellationToken)) with { DurationMs = clock.MillisecondsSince(startedAt) };
        var execution = await recorder.RecordAsync(run, plan, found, cancellationToken);
        return found.MapToResult(execution, plan, clock.Today);
    }

    private async Task<CandidateResults> FindEligibleAsync(SearchRun run, SearchPlan plan, CancellationToken cancellationToken)
    {
        var found = await finder.FindAsync(run, plan, cancellationToken);
        var eligible = await eligibility.KeepEligibleAsync(run.Context, found.Items, cancellationToken);
        return found with { Items = eligible, ActivityBands = await bands.ResolveAsync(run.Context, eligible, clock.Today, cancellationToken) };
    }
}
