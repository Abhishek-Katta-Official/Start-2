using Matrimony.Interest.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Interest.Domain.Entities;

public sealed class InterestRequest : Entity
{
    private InterestRequest()
    {
    }

    public InterestRequestStatus Status { get; private set; }

    public DateTimeOffset CreatedOn { get; private set; }

    public static InterestRequest Create() => new()
    {
        Status = InterestRequestStatus.Pending,
        CreatedOn = DateTimeOffset.UtcNow
    };

    public void Activate() => Status = InterestRequestStatus.Active;

    public void Archive() => Status = InterestRequestStatus.Archived;
}
