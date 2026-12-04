using Matrimony.Interest.BusinessLogicServices.Helpers;
using Matrimony.Interest.BusinessLogicServices.Interfaces;
using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Repositories;
using Matrimony.Interest.Domain.Values;
using Matrimony.SharedKernel.Interests;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Interest.BusinessLogicServices.Services;

public sealed class InterestMaintenanceService(
    IInterestRequestRepository interests,
    IInterestConnectionRepository connections,
    InterestPolicyReader policies,
    InterestEligibilityGuard eligibility,
    InterestSafetyEnforcer safety,
    InterestConnector connector,
    InterestEventWriter events,
    InterestCommitter committer,
    InterestClock clock) : IInterestMaintenanceService
{
    public const int BatchSize = 500;

    public const int ReminderHorizonDays = 30;

    public async Task<int> ExpireDueAsync(CancellationToken cancellationToken)
    {
        var change = clock.Change(null, "The response period ended.");
        var expired = (await interests.ListDueForExpiryAsync(change.Now, BatchSize, cancellationToken)).Where(interest => interest.ExpireIfDue(change.Now)).ToList();
        expired.ForEach(interest => events.Write(InterestEventTypes.InterestExpired, interest, change));
        await committer.CommitAsync(cancellationToken);
        return expired.Count;
    }

    public async Task<int> RemindDueAsync(CancellationToken cancellationToken)
    {
        var change = clock.Change(null, "The response period ends soon.");
        var reminded = 0;
        foreach (var interest in await interests.ListDueForExpiryReminderAsync(change.Now.AddDays(ReminderHorizonDays), BatchSize, cancellationToken))
        {
            reminded += await RemindIfDueAsync(interest, change, cancellationToken) ? 1 : 0;
        }
        await committer.CommitAsync(cancellationToken);
        return reminded;
    }

    public async Task<int> SweepBlockedAsync(CancellationToken cancellationToken)
    {
        var change = clock.Change(null, InterestSafetyEnforcer.BlockReason);
        var blocked = 0;
        foreach (var connection in await connections.ListOpenAsync(0, BatchSize, cancellationToken))
        {
            blocked += await eligibility.IsBlockedAsync(connection.MemberAUserId, connection.MemberBUserId, cancellationToken) && safety.BlockConnection(connection, change) ? 1 : 0;
        }
        return blocked + await SweepRequestsAsync(change, cancellationToken);
    }

    public async Task<int> BackfillConnectionsAsync(CancellationToken cancellationToken)
    {
        var change = clock.Change(null, "Connection created for an interest accepted before connections existed.");
        var accepted = await interests.ListAcceptedWithoutConnectionAsync(BatchSize, cancellationToken);
        foreach (var interest in accepted)
        {
            await connector.EstablishAsync(interest, change, cancellationToken);
        }
        await committer.CommitAsync(cancellationToken);
        return accepted.Count;
    }

    private async Task<int> SweepRequestsAsync(InterestChange change, CancellationToken cancellationToken)
    {
        var blocked = 0;
        foreach (var interest in await interests.ListOpenAsync(0, BatchSize, cancellationToken))
        {
            blocked += await eligibility.IsBlockedAsync(interest.SenderUserId, interest.ReceiverUserId, cancellationToken) && safety.BlockRequest(interest, change) ? 1 : 0;
        }
        await committer.CommitAsync(cancellationToken);
        return blocked;
    }

    private async Task<bool> RemindIfDueAsync(InterestRequest interest, InterestChange change, CancellationToken cancellationToken)
    {
        var settings = (await policies.ReadForPlacementAsync(new MemberPlacement(interest.SenderTenantId, interest.SenderBranchId), cancellationToken)).Settings;
        var isDue = settings.AllowReminders && interest.RemindBeforeExpiryIfDue(settings.ReminderDaysBeforeExpiry, change.Now);
        if (isDue) events.Write(InterestEventTypes.InterestReminderDue, interest, change);
        return isDue;
    }
}
