using Matrimony.Interest.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Interest.Domain.Entities;

public sealed class InterestRequest : AuditableEntity
{
    private InterestRequest()
    {
    }

    public InterestRequestStatus Status { get; private set; }

    public static InterestRequest Create() => new()
    {
        Status = InterestRequestStatus.Pending
    };

    public void Activate() => Status = InterestRequestStatus.Active;

    public void Archive() => Status = InterestRequestStatus.Archived;
}
