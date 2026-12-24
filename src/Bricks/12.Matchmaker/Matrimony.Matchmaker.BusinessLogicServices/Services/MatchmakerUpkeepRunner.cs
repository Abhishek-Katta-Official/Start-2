using Matrimony.Matchmaker.BusinessLogicServices.Helpers;
using Matrimony.Matchmaker.Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Matchmaker.BusinessLogicServices.Services;

public sealed class MatchmakerUpkeepRunner(IMatchmakerProposalRepository proposals, IMatchmakerDelegationRepository delegations, MatchmakerRecorder recorder, MatchmakerCommitter committer)
{
    public const string JobName = "matchmaker.upkeep";
    public const int BatchSize = 200;

    public static Task RunDueAsync(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<MatchmakerUpkeepRunner>().RunAsync(cancellationToken);

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        await committer.TryRunAsync(() => ExpireProposalsAsync(cancellationToken), cancellationToken);
        await committer.TryRunAsync(() => ExpireDelegationsAsync(cancellationToken), cancellationToken);
    }

    private async Task ExpireProposalsAsync(CancellationToken cancellationToken)
    {
        foreach (var proposal in await proposals.ListDueAsync(recorder.Now, BatchSize, cancellationToken)) proposal.Close(recorder.Now);
    }

    private async Task ExpireDelegationsAsync(CancellationToken cancellationToken)
    {
        foreach (var delegation in await delegations.ListDueAsync(recorder.Now, BatchSize, cancellationToken)) delegation.Expire(recorder.Now);
    }
}
