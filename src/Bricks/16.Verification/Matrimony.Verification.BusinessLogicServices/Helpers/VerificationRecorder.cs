using Matrimony.Verification.Domain.Entities;
using Matrimony.Verification.Domain.Repositories;

namespace Matrimony.Verification.BusinessLogicServices.Helpers;

public sealed class VerificationRecorder(IVerificationAuditRepository audit, IVerificationOutboxRepository outbox, TimeProvider timeProvider)
{
    public DateTimeOffset Now => timeProvider.GetUtcNow();

    public void Audit(VerificationCase item, Guid? actorUserId, string action, Guid? evidenceId = null, string? code = null) =>
        audit.Add(VerificationAuditEntry.Record(item, actorUserId, action, evidenceId, code, Now));

    public void Raise(string eventType, VerificationCase item) => outbox.Add(VerificationOutboxMessage.Create(eventType, item, Now));
}
