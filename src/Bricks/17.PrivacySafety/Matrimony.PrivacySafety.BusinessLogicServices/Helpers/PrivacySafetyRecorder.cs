using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Repositories;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Helpers;

public sealed class PrivacySafetyRecorder(IPrivacyAuditRepository audit, IPrivacySafetyOutboxRepository outbox, TimeProvider timeProvider)
{
    public const string Succeeded = "Succeeded";

    public void Audit(Guid actorUserId, Guid? subjectUserId, string action, string resourceType, Guid? resourceId, string result = Succeeded) =>
        audit.Add(PrivacyAuditEntry.Record(actorUserId, subjectUserId, action, resourceType, resourceId, result, timeProvider.GetUtcNow()));

    public void Raise(string eventType, Guid subjectUserId, Guid? relatedUserId, string? code) =>
        outbox.Add(PrivacySafetyOutboxMessage.Create(eventType, subjectUserId, relatedUserId, code, timeProvider.GetUtcNow()));
}
