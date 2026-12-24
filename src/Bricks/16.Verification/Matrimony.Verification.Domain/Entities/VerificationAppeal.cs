using Matrimony.SharedKernel;
using Matrimony.Verification.Domain.Enums;

namespace Matrimony.Verification.Domain.Entities;

public sealed class VerificationAppeal : AuditableEntity
{
    public const int MaximumLength = 1000;

    private VerificationAppeal()
    {
    }

    public Guid VerificationCaseId { get; private set; }

    public Guid RequestedByUserId { get; private set; }

    public string Description { get; private set; } = string.Empty;

    public VerificationAppealStatus Status { get; private set; }

    public DateTimeOffset RequestedOn { get; private set; }

    public Guid? DecidedByUserId { get; private set; }

    public DateTimeOffset? DecidedOn { get; private set; }

    public static VerificationAppeal Open(Guid verificationCaseId, Guid requestedByUserId, string description, DateTimeOffset now) => new()
    {
        VerificationCaseId = verificationCaseId,
        RequestedByUserId = requestedByUserId,
        Description = description,
        Status = VerificationAppealStatus.Open,
        RequestedOn = now
    };

    public void Close(VerificationAppealStatus status, Guid decidedByUserId, DateTimeOffset now) =>
        (Status, DecidedByUserId, DecidedOn) = (status, decidedByUserId, now);
}
