using Matrimony.SharedKernel.Verification;
using Matrimony.Verification.BusinessLogicServices.Helpers;
using Matrimony.Verification.Domain.Repositories;
using Matrimony.Verification.Domain.Rules;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Verification.BusinessLogicServices.Services;

public sealed class VerificationUpkeepRunner(IVerificationCaseRepository cases, VerificationCaseCloser closer, VerificationRecorder recorder, VerificationCommitter committer)
{
    public const string JobName = "verification.upkeep";

    public const int BatchSize = 200;

    public static Task RunDueAsync(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<VerificationUpkeepRunner>().RunAsync(cancellationToken);

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        await ExpireAsync(cancellationToken);
        await RemindAsync(cancellationToken);
        await PurgeAsync(cancellationToken);
    }

    private async Task ExpireAsync(CancellationToken cancellationToken)
    {
        foreach (var item in await cases.ListDueToExpireAsync(recorder.Now, BatchSize, cancellationToken)) closer.Expire(item, VerificationReasonCodes.ValidityEnded, VerificationEventTypes.Expired);
        await committer.CommitAsync(cancellationToken);
    }

    private async Task RemindAsync(CancellationToken cancellationToken)
    {
        foreach (var item in await cases.ListDueForReminderAsync(recorder.Now, BatchSize, cancellationToken))
        {
            item.MarkReminded(recorder.Now);
            recorder.Raise(VerificationEventTypes.ExpiringSoon, item);
        }
        await committer.CommitAsync(cancellationToken);
    }

    private async Task PurgeAsync(CancellationToken cancellationToken)
    {
        foreach (var item in await cases.ListDueForPurgeAsync(recorder.Now, BatchSize, cancellationToken))
        {
            await closer.PurgeAsync(item, cancellationToken);
            await committer.CommitAsync(cancellationToken);
        }
    }
}
