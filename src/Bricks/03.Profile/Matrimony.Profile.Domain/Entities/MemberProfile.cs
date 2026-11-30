using Matrimony.Profile.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Profile.Domain.Entities;

public sealed class MemberProfile : Entity
{
    private MemberProfile()
    {
    }

    public MemberProfileStatus Status { get; private set; }

    public DateTimeOffset CreatedOn { get; private set; }

    public static MemberProfile Create() => new()
    {
        Status = MemberProfileStatus.Pending,
        CreatedOn = DateTimeOffset.UtcNow
    };

    public void Activate() => Status = MemberProfileStatus.Active;

    public void Archive() => Status = MemberProfileStatus.Archived;
}
