using Matrimony.Verification.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Verification.Domain.Entities;

public sealed class VerificationRequest : AuditableEntity
{
    private VerificationRequest()
    {
    }

    public VerificationRequestStatus Status { get; private set; }

    public static VerificationRequest Create() => new()
    {
        Status = VerificationRequestStatus.Pending
    };

    public void Activate() => Status = VerificationRequestStatus.Active;

    public void Archive() => Status = VerificationRequestStatus.Archived;
}
