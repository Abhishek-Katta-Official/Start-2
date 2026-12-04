using Matrimony.Interest.Domain.Enums;
using Matrimony.Interest.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Interest.Domain.Entities;

public sealed class InterestReply : AuditableEntity
{
    private InterestReply()
    {
    }

    public Guid InterestRequestId { get; private set; }

    public InterestReplyType ReplyType { get; private set; }

    public string? Message { get; private set; }

    public string? ReasonCode { get; private set; }

    public Guid RespondedByUserId { get; private set; }

    public Guid RespondedForUserId { get; private set; }

    public DateTimeOffset RespondedOn { get; private set; }

    public bool IsCurrent { get; private set; }

    public static InterestReply Write(Guid interestRequestId, InterestReplyType type, InterestReplyInput reply, Guid recipientUserId, InterestChange change) =>
        new()
        {
            InterestRequestId = interestRequestId,
            ReplyType = type,
            Message = reply.Message,
            ReasonCode = reply.ReasonCode,
            RespondedByUserId = change.Actor?.UserId ?? recipientUserId,
            RespondedForUserId = recipientUserId,
            RespondedOn = change.Now,
            IsCurrent = true,
        };

    public void Supersede() => IsCurrent = false;
}
