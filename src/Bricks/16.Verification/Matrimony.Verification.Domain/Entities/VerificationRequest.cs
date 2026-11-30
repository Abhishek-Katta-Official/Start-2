using Matrimony.Verification.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Verification.Domain.Entities;

public sealed class VerificationRequest : Entity
{
    private VerificationRequest()
    {
    }

    public VerificationRequestStatus Status { get; private set; }

    public DateTimeOffset CreatedOn { get; private set; }

    public static VerificationRequest Create() => new()
    {
        Status = VerificationRequestStatus.Pending,
        CreatedOn = DateTimeOffset.UtcNow
    };

    public void Activate() => Status = VerificationRequestStatus.Active;

    public void Archive() => Status = VerificationRequestStatus.Archived;
}
