using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Enums;
using Matrimony.Interest.Domain.Repositories;
using Matrimony.Interest.Domain.Rules;
using Matrimony.Interest.Domain.Values;
using Matrimony.Interest.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Interest.Infrastructure.Repositories;

public sealed class InterestRequestRepository(InterestDbContext context) : IInterestRequestRepository
{
    public InterestRequest Add(InterestRequest entity) => context.InterestRequests.Add(entity).Entity;

    public Task<InterestRequest?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.InterestRequests.WithChildren().FirstOrDefaultAsync(interest => interest.Id == id, cancellationToken);

    public Task<InterestRequest?> FindByIdempotencyKeyAsync(Guid senderUserId, string idempotencyKey, CancellationToken cancellationToken) =>
        context.InterestRequests.WithChildren().FirstOrDefaultAsync(interest => interest.SenderUserId == senderUserId && interest.IdempotencyKey == idempotencyKey, cancellationToken);

    public Task<InterestRequest?> FindOpenAsync(Guid senderUserId, Guid receiverUserId, CancellationToken cancellationToken) =>
        context.InterestRequests.WithChildren().Between(senderUserId, receiverUserId).WhereOpen().FirstOrDefaultAsync(cancellationToken);

    public Task<InterestRequest?> FindLatestAsync(Guid senderUserId, Guid receiverUserId, CancellationToken cancellationToken) =>
        context.InterestRequests.Between(senderUserId, receiverUserId).OrderByDescending(interest => interest.SentOn).FirstOrDefaultAsync(cancellationToken);

    public Task<int> CountOpenSentAsync(Guid senderUserId, CancellationToken cancellationToken) =>
        context.InterestRequests.WhereOpen().CountAsync(interest => interest.SenderUserId == senderUserId, cancellationToken);

    public Task<int> CountOpenReceivedAsync(Guid receiverUserId, CancellationToken cancellationToken) =>
        context.InterestRequests.WhereOpen().CountAsync(interest => interest.ReceiverUserId == receiverUserId, cancellationToken);

    public Task<int> CountSentSinceAsync(Guid senderUserId, DateTimeOffset since, CancellationToken cancellationToken) =>
        context.InterestRequests.CountAsync(interest => interest.SenderUserId == senderUserId && interest.SentOn >= since, cancellationToken);

    public async Task<InterestPage> ListForMemberAsync(InterestListQuery query, CancellationToken cancellationToken)
    {
        var source = context.InterestRequests.AsNoTracking().For(query);
        var items = await source.OrderByDescending(interest => interest.SentOn).Skip(query.Skip).Take(query.Take).ToListAsync(cancellationToken);
        return new(items, await source.CountAsync(cancellationToken));
    }

    public async Task<IReadOnlyList<InterestRequest>> ListOpenInvolvingAsync(Guid memberUserId, IReadOnlyCollection<Guid> otherUserIds, CancellationToken cancellationToken) =>
        await context.InterestRequests.WhereOpen()
            .Where(interest => (interest.SenderUserId == memberUserId && otherUserIds.Contains(interest.ReceiverUserId)) || (interest.ReceiverUserId == memberUserId && otherUserIds.Contains(interest.SenderUserId)))
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<InterestRequest>> ListDueForExpiryAsync(DateTimeOffset now, int take, CancellationToken cancellationToken) =>
        await context.InterestRequests.WhereAwaiting().Where(interest => interest.ExpiresOn <= now).OrderBy(interest => interest.ExpiresOn).Take(take).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<InterestRequest>> ListDueForExpiryReminderAsync(DateTimeOffset horizon, int take, CancellationToken cancellationToken) =>
        await context.InterestRequests.WhereAwaiting()
            .Where(interest => interest.ExpiryReminderSentOn == null && interest.ExpiresOn <= horizon)
            .Include(interest => interest.Reminders)
            .OrderBy(interest => interest.ExpiresOn).Take(take).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<InterestRequest>> ListOpenAsync(int skip, int take, CancellationToken cancellationToken) =>
        await context.InterestRequests.WhereOpen().OrderBy(interest => interest.SentOn).ThenBy(interest => interest.Id).Skip(skip).Take(take).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<InterestRequest>> ListUnderReviewAsync(CancellationToken cancellationToken) =>
        await context.InterestRequests.AsNoTracking().Where(interest => interest.Status == InterestRequestStatus.UnderReview).OrderBy(interest => interest.SentOn).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<InterestRequest>> ListAcceptedWithoutConnectionAsync(int take, CancellationToken cancellationToken) =>
        await context.InterestRequests.Where(interest => interest.Status == InterestRequestStatus.Accepted && interest.ConnectionId == null).OrderBy(interest => interest.SentOn).Take(take).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Guid>> ListContactedCounterpartsAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        await context.InterestRequests.AsNoTracking().Involving(memberUserId)
            .Where(interest => InterestHistoryRules.ContactedStatuses.Contains(interest.Status))
            .Select(interest => interest.SenderUserId == memberUserId ? interest.ReceiverUserId : interest.SenderUserId)
            .Distinct()
            .ToListAsync(cancellationToken);

    public async Task<InterestReplyBacklog> CountReplyBacklogAsync(Guid receiverUserId, DateTimeOffset overdueBefore, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var awaiting = context.InterestRequests.WhereAwaitingReceiver(receiverUserId, now);
        return new(await awaiting.CountAsync(cancellationToken), await awaiting.CountAsync(interest => interest.SentOn < overdueBefore, cancellationToken));
    }

    public async Task<InterestCounts> CountForMemberAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        new(
            await context.InterestRequests.WhereAwaiting().CountAsync(interest => interest.ReceiverUserId == memberUserId, cancellationToken),
            await context.InterestRequests.WhereAwaiting().CountAsync(interest => interest.SenderUserId == memberUserId, cancellationToken),
            await context.InterestRequests.CountAsync(interest => interest.Status == InterestRequestStatus.Accepted && (interest.SenderUserId == memberUserId || interest.ReceiverUserId == memberUserId), cancellationToken),
            await context.InterestConnections.CountAsync(connection => connection.Status == InterestConnectionStatus.Active && (connection.MemberAUserId == memberUserId || connection.MemberBUserId == memberUserId), cancellationToken));

    public async Task<IReadOnlyDictionary<string, int>> CountByStatusAsync(CancellationToken cancellationToken) =>
        (await context.InterestRequests.GroupBy(interest => interest.Status).Select(group => new { Status = group.Key, Count = group.Count() }).ToListAsync(cancellationToken))
            .ToDictionary(row => row.Status.ToString(), row => row.Count);
}
