using Matrimony.SharedKernel;

namespace Matrimony.Shortlist.Domain.Entities;

public sealed class ShortlistOutboxMessage : AuditableEntity
{
    public const int MaximumAttempts = 10;

    private ShortlistOutboxMessage()
    {
    }

    public string EventType { get; private set; } = string.Empty;

    public Guid OwnerUserId { get; private set; }

    public Guid ShortlistId { get; private set; }

    public Guid? ShortlistEntryId { get; private set; }

    public Guid? CandidateUserId { get; private set; }

    public Guid ActorUserId { get; private set; }

    public string Payload { get; private set; } = string.Empty;

    public DateTimeOffset OccurredOn { get; private set; }

    public DateTimeOffset? PublishedOn { get; private set; }

    public int AttemptCount { get; private set; }

    public string? LastError { get; private set; }

    public static ShortlistOutboxMessage Create(string eventType, ShortlistActivity activity, Guid? candidateUserId, string payload) =>
        new()
        {
            EventType = eventType,
            OwnerUserId = activity.OwnerUserId,
            ShortlistId = activity.ShortlistId,
            ShortlistEntryId = activity.ShortlistEntryId,
            CandidateUserId = candidateUserId,
            ActorUserId = activity.ActorUserId,
            Payload = payload,
            OccurredOn = activity.OccurredOn,
        };

    public void MarkPublished(DateTimeOffset now) => (PublishedOn, AttemptCount, LastError) = (now, AttemptCount + 1, null);

    public void MarkFailed(string error) => (AttemptCount, LastError) = (AttemptCount + 1, error.Length > 500 ? error[..500] : error);
}
