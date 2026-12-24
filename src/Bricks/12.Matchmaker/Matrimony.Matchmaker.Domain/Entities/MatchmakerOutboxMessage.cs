using Matrimony.SharedKernel;

namespace Matrimony.Matchmaker.Domain.Entities;

public sealed class MatchmakerOutboxMessage : AuditableEntity
{
    public const int MaximumAttempts = 10;

    private MatchmakerOutboxMessage()
    {
    }

    public string EventType { get; private set; } = string.Empty;

    public Guid MemberUserId { get; private set; }

    public Guid MatchmakerUserId { get; private set; }

    public Guid MatchmakerId { get; private set; }

    public Guid ActorUserId { get; private set; }

    public Guid SubjectId { get; private set; }

    public DateTimeOffset OccurredOn { get; private set; }

    public DateTimeOffset? PublishedOn { get; private set; }

    public int AttemptCount { get; private set; }

    public string? LastError { get; private set; }

    public static MatchmakerOutboxMessage Create(string eventType, MatchmakerAssignment assignment, Guid? actorUserId, Guid subjectId, DateTimeOffset now) => new()
    {
        EventType = eventType,
        MemberUserId = assignment.MemberUserId,
        MatchmakerUserId = assignment.MatchmakerUserId,
        MatchmakerId = assignment.MatchmakerId,
        ActorUserId = actorUserId ?? Guid.Empty,
        SubjectId = subjectId,
        OccurredOn = now
    };

    public void MarkPublished(DateTimeOffset now) => (PublishedOn, AttemptCount, LastError) = (now, AttemptCount + 1, null);

    public void MarkFailed(string error) => (AttemptCount, LastError) = (AttemptCount + 1, error.Length > 500 ? error[..500] : error);
}
