using Matrimony.Interest.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Interest.Domain.Entities;

public sealed class InterestMessage : AuditableEntity
{
    private InterestMessage()
    {
    }

    public Guid InterestRequestId { get; private set; }

    public InterestMessageType MessageType { get; private set; }

    public Guid SenderUserId { get; private set; }

    public Guid AuthorUserId { get; private set; }

    public string Text { get; private set; } = string.Empty;

    public string? ReasonCode { get; private set; }

    public DateTimeOffset SentOn { get; private set; }

    public InterestModerationStatus ModerationStatus { get; private set; }

    public static InterestMessage Write(Guid interestRequestId, InterestMessageType type, Guid memberUserId, Guid authorUserId, string text, string? reasonCode, DateTimeOffset now) =>
        new()
        {
            InterestRequestId = interestRequestId,
            MessageType = type,
            SenderUserId = memberUserId,
            AuthorUserId = authorUserId,
            Text = text,
            ReasonCode = reasonCode,
            SentOn = now,
            ModerationStatus = InterestModerationStatus.NotRequired,
        };
}
