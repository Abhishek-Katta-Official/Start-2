using Matrimony.Interest.Domain.Enums;
using Matrimony.Interest.Domain.Events;
using Matrimony.Interest.Domain.Rules;
using Matrimony.SharedKernel;

namespace Matrimony.Interest.Domain.Entities;

public sealed class InterestRequest : AuditableEntity
{
    private InterestRequest()
    {
    }

    public Guid SenderUserId { get; private set; }

    public Guid ReceiverUserId { get; private set; }

    public string? Message { get; private set; }

    public InterestRequestStatus Status { get; private set; }

    public DateTimeOffset SentOn { get; private set; }

    public DateTimeOffset ExpiresOn { get; private set; }

    public DateTimeOffset? RespondedOn { get; private set; }

    public Guid SentByUserId { get; private set; }

    public Guid? RespondedByUserId { get; private set; }

    public bool IsSentOnBehalf => SentByUserId != SenderUserId;

    public static InterestRequest Send(Guid senderUserId, Guid receiverUserId, string? message, Guid sentByUserId, DateTimeOffset now, int expiryDays)
    {
        var interest = new InterestRequest
        {
            SenderUserId = senderUserId,
            ReceiverUserId = InterestRules.EnsureDifferentMembers(senderUserId, receiverUserId),
            Message = InterestRules.NormalizeMessage(message),
            Status = InterestRequestStatus.Sent,
            SentOn = now,
            ExpiresOn = now.AddDays(expiryDays),
            SentByUserId = sentByUserId,
        };
        interest.Raise(new InterestSent(interest.Id, senderUserId, receiverUserId, now));
        return interest;
    }

    public void Accept(Guid receiverUserId, Guid actorUserId, DateTimeOffset now) =>
        Respond(receiverUserId, actorUserId, now, InterestRequestStatus.Accepted, new InterestAccepted(Id, SenderUserId, ReceiverUserId, now));

    public void Decline(Guid receiverUserId, Guid actorUserId, DateTimeOffset now) =>
        Respond(receiverUserId, actorUserId, now, InterestRequestStatus.Declined, new InterestRejected(Id, SenderUserId, ReceiverUserId, now));

    public void Withdraw(Guid senderUserId, Guid actorUserId, DateTimeOffset now)
    {
        InterestRules.EnsureParticipant(SenderUserId, senderUserId, "sender");
        InterestRules.EnsureAwaitingReply(Status, ExpiresOn, now);
        Close(InterestRequestStatus.Withdrawn, actorUserId, now, new InterestWithdrawn(Id, SenderUserId, ReceiverUserId, now));
    }

    public bool ExpireIfDue(DateTimeOffset now)
    {
        var isDue = Status == InterestRequestStatus.Sent && ExpiresOn <= now;
        if (isDue)
        {
            Close(InterestRequestStatus.Expired, null, now, new InterestExpired(Id, SenderUserId, ReceiverUserId, now));
        }
        return isDue;
    }

    private void Respond(Guid receiverUserId, Guid actorUserId, DateTimeOffset now, InterestRequestStatus status, IDomainEvent domainEvent)
    {
        InterestRules.EnsureParticipant(ReceiverUserId, receiverUserId, "receiver");
        InterestRules.EnsureAwaitingReply(Status, ExpiresOn, now);
        Close(status, actorUserId, now, domainEvent);
    }

    private void Close(InterestRequestStatus status, Guid? actorUserId, DateTimeOffset now, IDomainEvent domainEvent)
    {
        Status = status;
        RespondedOn = now;
        RespondedByUserId = actorUserId;
        Raise(domainEvent);
    }
}
