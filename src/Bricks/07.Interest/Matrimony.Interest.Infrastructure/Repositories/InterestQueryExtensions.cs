using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Enums;
using Matrimony.Interest.Domain.Rules;
using Matrimony.Interest.Domain.Values;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Interest.Infrastructure.Repositories;

public static class InterestQueryExtensions
{
    public static IQueryable<InterestRequest> WithChildren(this IQueryable<InterestRequest> source) =>
        source.Include(interest => interest.History).Include(interest => interest.Replies).Include(interest => interest.Messages).Include(interest => interest.Reminders).AsSplitQuery();

    public static IQueryable<InterestRequest> WhereOpen(this IQueryable<InterestRequest> source) =>
        source.Where(interest => InterestLifecycle.Open.Contains(interest.Status));

    public static IQueryable<InterestRequest> WhereAwaiting(this IQueryable<InterestRequest> source) =>
        source.Where(interest => InterestLifecycle.AwaitingResponse.Contains(interest.Status));

    public static IQueryable<InterestRequest> Between(this IQueryable<InterestRequest> source, Guid senderUserId, Guid receiverUserId) =>
        source.Where(interest => interest.SenderUserId == senderUserId && interest.ReceiverUserId == receiverUserId);

    public static IQueryable<InterestRequest> WhereAwaitingReceiver(this IQueryable<InterestRequest> source, Guid receiverUserId, DateTimeOffset now) =>
        source.Where(interest => interest.ReceiverUserId == receiverUserId && InterestReplyNudgeRules.AwaitingReceiverStatuses.Contains(interest.Status) && interest.ExpiresOn > now);

    public static IQueryable<InterestRequest> Involving(this IQueryable<InterestRequest> source, Guid memberUserId) =>
        source.Where(interest => interest.SenderUserId == memberUserId || interest.ReceiverUserId == memberUserId);

    public static IQueryable<InterestRequest> For(this IQueryable<InterestRequest> source, InterestListQuery query) =>
        source
            .Where(interest => (query.Direction != InterestDirection.Received && interest.SenderUserId == query.MemberUserId) || (query.Direction != InterestDirection.Sent && interest.ReceiverUserId == query.MemberUserId))
            .Where(interest => query.Statuses.Count == 0 || query.Statuses.Contains(interest.Status));
}
