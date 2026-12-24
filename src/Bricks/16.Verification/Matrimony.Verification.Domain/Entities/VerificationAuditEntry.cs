using Matrimony.SharedKernel;

namespace Matrimony.Verification.Domain.Entities;

public sealed class VerificationAuditEntry : AuditableEntity
{
    private VerificationAuditEntry()
    {
    }

    public Guid VerificationCaseId { get; private set; }

    public Guid MemberUserId { get; private set; }

    public Guid? ActorUserId { get; private set; }

    public string Action { get; private set; } = string.Empty;

    public Guid? EvidenceId { get; private set; }

    public string? Code { get; private set; }

    public DateTimeOffset OccurredOn { get; private set; }

    public static VerificationAuditEntry Record(VerificationCase item, Guid? actorUserId, string action, Guid? evidenceId, string? code, DateTimeOffset now) => new()
    {
        VerificationCaseId = item.Id,
        MemberUserId = item.MemberUserId,
        ActorUserId = actorUserId,
        Action = action,
        EvidenceId = evidenceId,
        Code = code,
        OccurredOn = now
    };
}
