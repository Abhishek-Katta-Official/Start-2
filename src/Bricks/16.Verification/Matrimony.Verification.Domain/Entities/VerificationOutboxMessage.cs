using Matrimony.SharedKernel;

namespace Matrimony.Verification.Domain.Entities;

public sealed class VerificationOutboxMessage : AuditableEntity
{
    public const int MaximumAttempts = 10;

    public const int CurrentEventVersion = 1;

    private VerificationOutboxMessage()
    {
    }

    public string EventType { get; private set; } = string.Empty;

    public int EventVersion { get; private set; }

    public Guid VerificationCaseId { get; private set; }

    public Guid MemberUserId { get; private set; }

    public string TypeCode { get; private set; } = string.Empty;

    public DateTimeOffset OccurredOn { get; private set; }

    public DateTimeOffset? PublishedOn { get; private set; }

    public int AttemptCount { get; private set; }

    public string? LastError { get; private set; }

    public static VerificationOutboxMessage Create(string eventType, VerificationCase item, DateTimeOffset now) => new()
    {
        EventType = eventType,
        EventVersion = CurrentEventVersion,
        VerificationCaseId = item.Id,
        MemberUserId = item.MemberUserId,
        TypeCode = item.TypeCode,
        OccurredOn = now
    };

    public void MarkPublished(DateTimeOffset now) => (PublishedOn, AttemptCount, LastError) = (now, AttemptCount + 1, null);

    public void MarkFailed(string error) => (AttemptCount, LastError) = (AttemptCount + 1, error.Length > 500 ? error[..500] : error);
}
