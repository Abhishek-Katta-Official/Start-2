using Matrimony.SharedKernel.Profiles;
using Matrimony.SharedKernel.Verification;
using Matrimony.Verification.BusinessLogicServices.Helpers;
using Matrimony.Verification.Domain.Entities;
using Matrimony.Verification.Domain.Enums;
using Matrimony.Verification.Domain.Repositories;
using Matrimony.Verification.Domain.Rules;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Verification.BusinessLogicServices.Services;

public sealed class VerificationClaimWatcher(IVerificationCaseRepository cases, IProfileClaimReader claims, VerificationCaseCloser closer, VerificationCommitter committer)
{
    public const string JobName = "verification.claim-watch";

    public static Task CheckAsync(IServiceProvider services, Guid memberUserId, CancellationToken cancellationToken) =>
        services.GetRequiredService<VerificationClaimWatcher>().EndOutdatedAsync(memberUserId, cancellationToken);

    public async Task EndOutdatedAsync(Guid memberUserId, CancellationToken cancellationToken)
    {
        var verified = (await cases.ListByMemberAsync(memberUserId, cancellationToken)).Where(item => item.Status == VerificationCaseStatus.Verified).ToList();
        if (verified.Count > 0) await EndChangedAsync(verified, await claims.FindAsync(memberUserId, cancellationToken), cancellationToken);
    }

    private async Task EndChangedAsync(IReadOnlyList<VerificationCase> verified, ProfileClaims? current, CancellationToken cancellationToken)
    {
        foreach (var item in verified.Where(item => VerificationClaims.Describe(item.TypeCode, current) != item.ClaimValue)) closer.Expire(item, VerificationReasonCodes.ClaimChanged, VerificationEventTypes.ClaimChanged);
        await committer.CommitAsync(cancellationToken);
    }
}
