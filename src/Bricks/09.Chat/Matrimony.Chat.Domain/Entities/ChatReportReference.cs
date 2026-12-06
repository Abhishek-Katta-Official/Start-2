using Matrimony.SharedKernel;

namespace Matrimony.Chat.Domain.Entities;

public sealed class ChatReportReference : AuditableEntity
{
    private ChatReportReference()
    {
    }

    public Guid ConversationId { get; private set; }

    public Guid? MessageId { get; private set; }

    public Guid SafetyReportId { get; private set; }

    public Guid ReportedByUserId { get; private set; }

    public DateTimeOffset ReportedOn { get; private set; }

    public static ChatReportReference Record(Guid conversationId, Guid? messageId, Guid safetyReportId, Guid reportedByUserId, DateTimeOffset now) =>
        new() { ConversationId = conversationId, MessageId = messageId, SafetyReportId = safetyReportId, ReportedByUserId = reportedByUserId, ReportedOn = now };
}
