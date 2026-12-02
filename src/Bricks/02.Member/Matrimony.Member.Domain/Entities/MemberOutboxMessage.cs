using Matrimony.SharedKernel;

namespace Matrimony.Member.Domain.Entities;

public sealed class MemberOutboxMessage : AuditableEntity
{
    public const int MaximumAttempts = 10;

    private MemberOutboxMessage()
    {
    }

    public string EventType { get; private set; } = string.Empty;

    public Guid MemberId { get; private set; }

    public Guid MemberUserId { get; private set; }

    public Guid? TargetUserId { get; private set; }

    public string Payload { get; private set; } = string.Empty;

    public DateTimeOffset OccurredOn { get; private set; }

    public DateTimeOffset? PublishedOn { get; private set; }

    public int AttemptCount { get; private set; }

    public string? LastError { get; private set; }

    public static MemberOutboxMessage Create(string eventType, Guid memberId, Guid memberUserId, Guid? targetUserId, string payload, DateTimeOffset occurredOn) => new()
    {
        EventType = eventType,
        MemberId = memberId,
        MemberUserId = memberUserId,
        TargetUserId = targetUserId,
        Payload = payload,
        OccurredOn = occurredOn
    };

    public void MarkPublished(DateTimeOffset now) => (PublishedOn, AttemptCount, LastError) = (now, AttemptCount + 1, null);

    public void MarkFailed(string error) => (AttemptCount, LastError) = (AttemptCount + 1, error.Length > 500 ? error[..500] : error);
}
