using Matrimony.Verification.BusinessLogicServices.Helpers;
using Matrimony.Verification.Domain.Enums;
using Matrimony.Verification.Domain.Repositories;
using Matrimony.Verification.Domain.Rules;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Verification.BusinessLogicServices.Services;

public sealed class VerificationMemberForgetter(IVerificationCaseRepository cases, VerificationCaseCloser closer, VerificationCommitter committer)
{
    public const string JobName = "verification.forget-member";

    public static Task ForgetAsync(IServiceProvider services, Guid memberUserId, CancellationToken cancellationToken) =>
        services.GetRequiredService<VerificationMemberForgetter>().RunAsync(memberUserId, cancellationToken);

    public async Task RunAsync(Guid memberUserId, CancellationToken cancellationToken)
    {
        foreach (var item in await cases.ListByMemberAsync(memberUserId, cancellationToken))
        {
            if (VerificationLifecycle.CanMove(item.Status, VerificationCaseStatus.Withdrawn)) await closer.WithdrawAsync(item, null, VerificationReasonCodes.AccountClosing, cancellationToken);
            else await closer.PurgeAsync(item, cancellationToken);
        }
        await committer.CommitAsync(cancellationToken);
    }
}
