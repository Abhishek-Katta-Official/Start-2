using Matrimony.Branch.BusinessLogicServices.Helpers;
using Matrimony.Branch.Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Branch.BusinessLogicServices.Services;

public sealed class BranchUpkeepRunner(IBranchTransferRepository transfers, TransferCompleter completer, TransferSettler settler, BranchRecorder recorder, BranchCommitter committer)
{
    public const string JobName = "branch.upkeep";
    public const int BatchSize = 200;

    public static Task RunDueAsync(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<BranchUpkeepRunner>().RunAsync(cancellationToken);

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        await committer.TryRunAsync(() => ExpireAsync(cancellationToken), cancellationToken);
        foreach (var transferId in await transfers.ListAcceptedIdsAsync(BatchSize, cancellationToken)) await completer.TryCompleteAsync(transferId, cancellationToken);
        foreach (var memberUserId in await transfers.ListMembersWithOpenMoveAsync(BatchSize, cancellationToken)) await settler.SettleAsync(memberUserId, cancellationToken);
    }

    private async Task ExpireAsync(CancellationToken cancellationToken)
    {
        foreach (var transfer in await transfers.ListDueAsync(recorder.Now, BatchSize, cancellationToken)) transfer.Expire(recorder.Now);
    }
}
