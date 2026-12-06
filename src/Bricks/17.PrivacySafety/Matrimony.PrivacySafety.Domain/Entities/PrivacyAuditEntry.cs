using Matrimony.SharedKernel;

namespace Matrimony.PrivacySafety.Domain.Entities;

public sealed class PrivacyAuditEntry : AuditableEntity
{
    private PrivacyAuditEntry()
    {
    }

    public Guid ActorUserId { get; private set; }

    public Guid? SubjectUserId { get; private set; }

    public string Action { get; private set; } = string.Empty;

    public string ResourceType { get; private set; } = string.Empty;

    public Guid? ResourceId { get; private set; }

    public string Result { get; private set; } = string.Empty;

    public DateTimeOffset OccurredOn { get; private set; }

    public static PrivacyAuditEntry Record(Guid actorUserId, Guid? subjectUserId, string action, string resourceType, Guid? resourceId, string result, DateTimeOffset now) =>
        new() { ActorUserId = actorUserId, SubjectUserId = subjectUserId, Action = action, ResourceType = resourceType, ResourceId = resourceId, Result = result, OccurredOn = now };
}
